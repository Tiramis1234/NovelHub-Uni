using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace WlImporter;

public sealed record ParsedChapter(string Title, string Content);

public sealed record ParsedBook(
    string Description,
    string? License,
    string? CoverAttribution,
    IReadOnlyList<ParsedChapter> Chapters);

/// <summary>
/// Converts Wolne Lektury XML (librarian markup) into plain-text chapters.
/// Paragraphs are separated by a blank line, verses inside a stanza by a single newline.
/// </summary>
public static partial class WlXmlParser
{
    private const string Dc = "http://purl.org/dc/elements/1.1/";

    /// <summary>Elements whose content is never part of the reading text.</summary>
    private static readonly HashSet<string> Skipped = new()
    {
        "abstrakt", "RDF", "nota_red", "pe", "pa", "pr", "pt", "motyw", "begin", "end", "uwaga", "extra",
        "nazwa_utworu", "autor_utworu", "dzielo_nadrzedne", "podtytul", "naglowek_osoba", "ref"
    };

    private static readonly HashSet<string> Paragraphs = new()
    {
        "akap", "akap_dialog", "akap_cd", "srodtytul", "dedykacja", "motto_podpis", "naglowek_podrozdzial",
        "naglowek_scena", "naglowek_akt", "didaskalia", "miejsce_czas", "podpis"
    };

    private static readonly HashSet<string> Breaks = new() { "sekcja_swiatlo", "sekcja_asterysk" };

    public const string SectionBreak = "* * *";
    /// <summary>Internal marker for a line separator; oversized chapters are split here.</summary>
    private const string HardBreak = "\u0000HARD-BREAK\u0000";
    /// <summary>Chapters longer than this (in characters) are split at line separators.</summary>
    public const int SplitThreshold = 60_000;

    public static ParsedBook Parse(XDocument doc, string fallbackTitle)
    {
        var root = doc.Root ?? throw new InvalidDataException("Empty XML document.");

        var description = string.Join("\n\n", root.Descendants("abstrakt").Elements()
            .Select(InlineText).Where(t => t.Length > 0));

        var license = root.Descendants(XName.Get("rights", Dc)).Select(e => Clean(e.Value)).FirstOrDefault();
        var coverAttribution = root.Descendants(XName.Get("relation.coverImage.attribution", Dc))
            .Select(e => Clean(HtmlTag().Replace(e.Value, string.Empty))).FirstOrDefault();

        var chapters = new List<(string Title, List<string> Blocks)>();
        var preface = new List<string>();

        void Add(string block)
        {
            if (block.Length == 0) return;
            (chapters.Count == 0 ? preface : chapters[^1].Blocks).Add(block);
        }

        // Books without chapter headings use part headings ("Część pierwsza") as chapter boundaries.
        var chapterHeading = root.Descendants("naglowek_rozdzial").Any() ? "naglowek_rozdzial" : "naglowek_czesc";

        void Walk(XElement element)
        {
            foreach (var child in element.Elements())
            {
                var name = child.Name.LocalName;
                if (Skipped.Contains(name)) continue;

                if (name == chapterHeading)
                {
                    chapters.Add((TitleCase(InlineText(child)), new List<string>()));
                }
                else if (name is "naglowek_rozdzial" or "naglowek_czesc")
                {
                    // Part headings ("Tom I") are not chapters; keep them out of the text.
                }
                else if (name == "separator_linia")
                {
                    Add(HardBreak);
                }
                else if (Paragraphs.Contains(name))
                {
                    Add(InlineText(child));
                }
                else if (name == "strofa")
                {
                    Add(Stanza(child));
                }
                else if (Breaks.Contains(name))
                {
                    Add(SectionBreak);
                }
                else
                {
                    Walk(child);
                }
            }
        }

        Walk(root);

        var result = new List<ParsedChapter>();
        if (chapters.Count == 0)
        {
            result.Add(new ParsedChapter(fallbackTitle, Join(preface)));
        }
        else
        {
            chapters[0].Blocks.InsertRange(0, preface);
            foreach (var (title, blocks) in chapters)
            {
                var name = title.Length == 0 ? $"Rozdział {result.Count + 1}" : title;
                var parts = Join(blocks).Length > SplitThreshold ? SplitAtHardBreaks(blocks) : new List<List<string>> { blocks };
                for (var i = 0; i < parts.Count; i++)
                {
                    var content = Join(parts[i]);
                    if (content.Length == 0) continue;
                    result.Add(new ParsedChapter(parts.Count > 1 ? $"{name} ({i + 1})" : name, content));
                }
            }
        }

        if (description.Length == 0)
        {
            description = FirstParagraphs(result[0].Content.Replace(SectionBreak, string.Empty).Trim(), 600);
        }

        return new ParsedBook(description, license, coverAttribution, result);
    }

    private static List<List<string>> SplitAtHardBreaks(List<string> blocks)
    {
        var parts = new List<List<string>> { new() };
        foreach (var block in blocks)
        {
            if (block == HardBreak) parts.Add(new List<string>());
            else parts[^1].Add(block);
        }
        return parts.Where(p => p.Count > 0).ToList();
    }

    private static string Join(IEnumerable<string> blocks)
    {
        var list = blocks.Select(b => b == HardBreak ? SectionBreak : b).ToList();
        // Drop leading/trailing section breaks.
        while (list.Count > 0 && list[0] == SectionBreak) list.RemoveAt(0);
        while (list.Count > 0 && list[^1] == SectionBreak) list.RemoveAt(list.Count - 1);
        return string.Join("\n\n", list);
    }

    private static string FirstParagraphs(string content, int maxLength)
    {
        var builder = new StringBuilder();
        foreach (var paragraph in content.Split("\n\n"))
        {
            if (builder.Length > 0 && builder.Length + paragraph.Length > maxLength) break;
            if (builder.Length > 0) builder.Append("\n\n");
            builder.Append(paragraph);
        }
        return builder.Length > maxLength ? builder.ToString(0, maxLength).TrimEnd() + "…" : builder.ToString();
    }

    /// <summary>Text of an element with footnotes and editorial markers removed, whitespace collapsed.</summary>
    private static string InlineText(XElement element)
    {
        var builder = new StringBuilder();
        AppendInline(element, builder);
        return Clean(builder.ToString());
    }

    private static void AppendInline(XElement element, StringBuilder builder)
    {
        foreach (var node in element.Nodes())
        {
            switch (node)
            {
                case XText text:
                    builder.Append(text.Value);
                    break;
                case XElement child when !Skipped.Contains(child.Name.LocalName):
                    AppendInline(child, builder);
                    break;
            }
        }
    }

    /// <summary>Stanza: verses are separated by "/" at line end or by verse elements.</summary>
    private static string Stanza(XElement stanza)
    {
        var builder = new StringBuilder();
        foreach (var node in stanza.Nodes())
        {
            switch (node)
            {
                case XText text:
                    builder.Append(text.Value);
                    break;
                case XElement child when child.Name.LocalName.StartsWith("wers") || child.Name.LocalName == "zastepnik_wersu":
                    builder.Append('\n').Append(InlineText(child)).Append('\n');
                    break;
                case XElement child when !Skipped.Contains(child.Name.LocalName):
                    AppendInline(child, builder);
                    break;
            }
        }

        var lines = VerseSeparator().Split(builder.ToString())
            .Select(Clean)
            .Where(l => l.Length > 0);
        return string.Join("\n", lines);
    }

    /// <summary>Normalizes whitespace, dashes and Polish quotation marks (WL writes „…” as ,,…").</summary>
    public static string Clean(string text)
    {
        var collapsed = Whitespace().Replace(text, " ").Trim();
        return collapsed
            .Replace("---", "—").Replace("--", "–").Replace(" - ", " – ")
            .Replace(",,", "„").Replace("''", "”").Replace("\"", "”");
    }

    /// <summary>"ROZDZIAŁ IV" → "Rozdział IV"; titles that are not fully upper-case are left alone.</summary>
    private static string TitleCase(string title)
    {
        if (title.Length <= 4 || title.Any(char.IsLower))
        {
            return title;
        }

        var words = title.Split(' ').Select((word, index) =>
            RomanNumeral().IsMatch(word) ? word
            : index == 0 ? word[..1] + word[1..].ToLowerInvariant()
            : word.ToLowerInvariant());
        return string.Join(' ', words);
    }

    [GeneratedRegex(@"^[IVXLC]+[.,:]?$")]
    private static partial Regex RomanNumeral();

    [GeneratedRegex(@"<[^>]+>")]
    private static partial Regex HtmlTag();

    [GeneratedRegex(@"\s+")]
    private static partial Regex Whitespace();

    [GeneratedRegex(@"/\s*\n|\n")]
    private static partial Regex VerseSeparator();
}
