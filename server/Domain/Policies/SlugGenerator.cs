using System.Globalization;
using System.Text;

namespace server.Domain.Policies
{
    /// <summary>
    /// Builds URL slugs: lowercase ASCII letters and digits separated by single hyphens.
    /// Polish diacritics are transliterated (ą→a, ł→l, ...), apostrophes are dropped
    /// ("Baskerville'ów" → "baskervillow"), any other character acts as a separator.
    /// </summary>
    public static class SlugGenerator
    {
        public const int MaxLength = 100;
        public const string Fallback = "novel";

        public static string Generate(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return Fallback;
            }

            // 'ł' does not decompose into 'l' + diacritic, so it is mapped explicitly.
            var normalized = text.Replace('ł', 'l').Replace('Ł', 'L').Normalize(NormalizationForm.FormD);
            var builder = new StringBuilder(normalized.Length);
            var pendingHyphen = false;

            foreach (var ch in normalized)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(ch) == UnicodeCategory.NonSpacingMark || ch is '\'' or '’')
                {
                    continue;
                }

                var lower = char.ToLowerInvariant(ch);
                if (lower is >= 'a' and <= 'z' or >= '0' and <= '9')
                {
                    if (pendingHyphen && builder.Length > 0)
                    {
                        builder.Append('-');
                    }
                    builder.Append(lower);
                    pendingHyphen = false;
                }
                else
                {
                    pendingHyphen = true;
                }
            }

            var slug = builder.ToString();
            if (slug.Length > MaxLength)
            {
                slug = slug[..MaxLength].TrimEnd('-');
            }

            return slug.Length == 0 ? Fallback : slug;
        }

        /// <summary>Returns <paramref name="baseSlug"/> or the first free "-2", "-3", ... variant.</summary>
        public static string MakeUnique(string baseSlug, ISet<string> taken)
        {
            if (!taken.Contains(baseSlug))
            {
                return baseSlug;
            }

            for (var i = 2; ; i++)
            {
                var candidate = $"{baseSlug}-{i}";
                if (!taken.Contains(candidate))
                {
                    return candidate;
                }
            }
        }
    }
}
