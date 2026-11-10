// Mirrors the server-side account policies so forms can validate as you type.
export const USERNAME_MIN = 3;
export const USERNAME_MAX = 20;
export const PASSWORD_MIN = 8;
export const PASSWORD_MAX = 128;

export function validateUsername(value) {
  if (!value) return 'Nazwa użytkownika jest wymagana.';
  if (value.length < USERNAME_MIN || value.length > USERNAME_MAX)
    return `Nazwa użytkownika musi mieć od ${USERNAME_MIN} do ${USERNAME_MAX} znaków.`;
  if (!/^[A-Za-z0-9_]+$/.test(value))
    return 'Nazwa użytkownika może zawierać tylko litery (bez polskich znaków), cyfry i podkreślnik.';
  return null;
}

export function validateEmail(value) {
  const email = (value || '').trim();
  if (!email) return 'Adres e-mail jest wymagany.';
  if (email.length > 254 || !/^[^@\s]+@[^@\s]+\.[^@\s]+$/.test(email)) return 'Podaj poprawny adres e-mail.';
  return null;
}

export function validatePassword(value) {
  if (!value) return 'Hasło jest wymagane.';
  if (value.length < PASSWORD_MIN) return `Hasło musi mieć co najmniej ${PASSWORD_MIN} znaków.`;
  if (value.length > PASSWORD_MAX) return `Hasło może mieć najwyżej ${PASSWORD_MAX} znaków.`;
  if (!/\p{L}/u.test(value) || !/\d/.test(value)) return 'Hasło musi zawierać co najmniej jedną literę i jedną cyfrę.';
  return null;
}
