const plural = (n, one, few, many) => {
  if (n === 1) return one;
  const lastTwo = n % 100;
  const last = n % 10;
  return last >= 2 && last <= 4 && (lastTwo < 12 || lastTwo > 14) ? few : many;
};

export const pluralize = (n, one, few, many) => `${n} ${plural(n, one, few, many)}`;

const numberFormat = new Intl.NumberFormat('pl-PL');
export const formatNumber = (n) => numberFormat.format(n ?? 0);

export const formatCompact = (n) =>
  new Intl.NumberFormat('pl-PL', { notation: 'compact', maximumFractionDigits: 1 }).format(n ?? 0);

const dateFormat = new Intl.DateTimeFormat('pl-PL', { day: 'numeric', month: 'long', year: 'numeric' });

/** API dates are UTC without a zone suffix; treat them as UTC. */
export const parseDate = (value) => new Date(/[zZ]|[+-]\d\d:\d\d$/.test(value) ? value : `${value}Z`);

export const formatDate = (value) => dateFormat.format(parseDate(value));

export function relativeTime(value, now = new Date()) {
  const seconds = Math.round((now - parseDate(value)) / 1000);
  if (seconds < 60) return 'przed chwilą';
  const minutes = Math.floor(seconds / 60);
  if (minutes < 60) return `${pluralize(minutes, 'minutę', 'minuty', 'minut')} temu`;
  const hours = Math.floor(minutes / 60);
  if (hours < 24) return `${pluralize(hours, 'godzinę', 'godziny', 'godzin')} temu`;
  const days = Math.floor(hours / 24);
  if (days === 1) return 'wczoraj';
  if (days < 30) return `${days} dni temu`;
  return formatDate(value);
}

export const STATUS_LABELS = {
  ongoing: 'Trwająca',
  completed: 'Zakończona',
  hiatus: 'Wstrzymana',
};

export const SORT_OPTIONS = [
  { value: 'updated', label: 'Ostatnio aktualizowane' },
  { value: 'popular', label: 'Najpopularniejsze' },
  { value: 'rating', label: 'Najwyżej oceniane' },
  { value: 'newest', label: 'Najnowsze' },
  { value: 'title', label: 'Alfabetycznie' },
];

export const formatRating = (value) => (value == null ? null : value.toLocaleString('pl-PL', { minimumFractionDigits: 1, maximumFractionDigits: 1 }));
