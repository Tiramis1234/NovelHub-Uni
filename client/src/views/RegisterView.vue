<template>
  <AuthCard title="Załóż konto" subtitle="Zapisuj postęp, buduj bibliotekę i komentuj.">
    <p v-if="formError" class="alert" role="alert">{{ formError }}</p>

    <form class="form" novalidate @submit.prevent="submit">
      <BaseInput
        v-model="form.username"
        label="Nazwa użytkownika"
        :icon="UserRound"
        autocomplete="username"
        :error="errorFor('username')"
        :hint="`${USERNAME_MIN}–${USERNAME_MAX} znaków: litery, cyfry, podkreślnik`"
        @blur="touch('username')"
      />
      <BaseInput v-model="form.email" label="E-mail" type="email" :icon="Mail" autocomplete="email" :error="errorFor('email')" @blur="touch('email')" />
      <BaseInput
        v-model="form.password"
        label="Hasło"
        type="password"
        :icon="Lock"
        autocomplete="new-password"
        :error="errorFor('password')"
        :hint="`Min. ${PASSWORD_MIN} znaków, w tym litera i cyfra`"
        @blur="touch('password')"
      />
      <ul class="checks" aria-label="Wymagania hasła">
        <li :class="{ ok: form.password.length >= PASSWORD_MIN }"><CircleCheck :size="15" aria-hidden="true" /> Co najmniej {{ PASSWORD_MIN }} znaków</li>
        <li :class="{ ok: /\p{L}/u.test(form.password) }"><CircleCheck :size="15" aria-hidden="true" /> Litera</li>
        <li :class="{ ok: /\d/.test(form.password) }"><CircleCheck :size="15" aria-hidden="true" /> Cyfra</li>
      </ul>
      <BaseButton type="submit" block size="lg" :loading="busy">Utwórz konto</BaseButton>
    </form>

    <p class="switch">Masz już konto? <RouterLink :to="{ name: 'login', query: route.query.redirect ? { redirect: route.query.redirect } : {} }">Zaloguj się</RouterLink></p>
  </AuthCard>
</template>

<script setup>
import { reactive, ref } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import { CircleCheck, Lock, Mail, UserRound } from 'lucide-vue-next';
import { useAuthStore } from '@/stores/auth';
import { useToastStore } from '@/stores/toast';
import { PASSWORD_MIN, USERNAME_MAX, USERNAME_MIN, validateEmail, validatePassword, validateUsername } from '@/utils/validation';
import AuthCard from '@/components/layout/AuthCard.vue';
import BaseButton from '@/components/ui/BaseButton.vue';
import BaseInput from '@/components/ui/BaseInput.vue';

const route = useRoute();
const router = useRouter();
const auth = useAuthStore();
const toast = useToastStore();

const form = reactive({ username: '', email: '', password: '' });
const touched = reactive({ username: false, email: false, password: false });
const serverErrors = reactive({});
const busy = ref(false);
const formError = ref(null);

const validators = { username: validateUsername, email: validateEmail, password: validatePassword };

// Live validation after the field was left once; server errors (e.g. "taken") until the value changes.
function errorFor(field) {
  if (serverErrors[field]?.value === form[field]) return serverErrors[field].message;
  return touched[field] ? validators[field](form[field]) : null;
}

function touch(field) {
  touched[field] = true;
}

async function submit() {
  Object.keys(touched).forEach(touch);
  formError.value = null;
  if (Object.keys(validators).some((f) => validators[f](form[f]))) return;

  busy.value = true;
  try {
    await auth.register({ username: form.username, email: form.email.trim(), password: form.password });
    toast.success('Konto utworzone. Miłej lektury!');
    const redirect = route.query.redirect;
    router.replace(typeof redirect === 'string' && redirect.startsWith('/') && !redirect.startsWith('//') ? redirect : '/');
  } catch (e) {
    let mapped = false;
    for (const field of Object.keys(validators)) {
      const message = e.fieldError?.(field);
      if (message) {
        serverErrors[field] = { value: form[field], message };
        mapped = true;
      }
    }
    if (!mapped) formError.value = e.message;
  } finally {
    busy.value = false;
  }
}
</script>

<style scoped lang="scss">
.form { display: flex; flex-direction: column; gap: var(--space-4); }
.switch { text-align: center; a { color: var(--accent-text); font-weight: 600; } }
.alert { padding: var(--space-3) var(--space-4); border-radius: var(--radius-md); background: var(--danger-bg); color: var(--danger); font-weight: 500; }
.checks {
  list-style: none;
  margin: calc(-1 * var(--space-2)) 0 0;
  padding: 0;
  display: flex;
  flex-wrap: wrap;
  gap: var(--space-2) var(--space-4);
  font-size: 0.82rem;
  color: var(--text-subtle);
  li { display: inline-flex; align-items: center; gap: 4px; }
  li.ok { color: var(--success); }
}
</style>
