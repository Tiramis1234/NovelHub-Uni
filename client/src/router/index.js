import { createRouter, createWebHistory } from 'vue-router';
import { useAuthStore } from '@/stores/auth';

const routes = [
  { path: '/', name: 'home', component: () => import('@/views/HomeView.vue'), meta: { title: null } },
  { path: '/series', name: 'catalog', component: () => import('@/views/CatalogView.vue'), meta: { title: 'Katalog' } },
  { path: '/novel/:slug', name: 'novel', component: () => import('@/views/NovelView.vue') },
  {
    path: '/novel/:slug/chapter/:number(\\d+)',
    name: 'chapter',
    component: () => import('@/views/ChapterView.vue'),
    meta: { focusMode: true },
  },
  { path: '/login', name: 'login', component: () => import('@/views/LoginView.vue'), meta: { title: 'Logowanie', guestOnly: true } },
  { path: '/register', name: 'register', component: () => import('@/views/RegisterView.vue'), meta: { title: 'Rejestracja', guestOnly: true } },
  { path: '/library', name: 'library', component: () => import('@/views/LibraryView.vue'), meta: { title: 'Biblioteka', requiresAuth: true } },
  { path: '/profile', name: 'profile', component: () => import('@/views/ProfileView.vue'), meta: { title: 'Profil', requiresAuth: true } },
  { path: '/privacy', name: 'privacy', component: () => import('@/views/PrivacyView.vue'), meta: { title: 'Polityka prywatności' } },
  { path: '/:pathMatch(.*)*', name: 'not-found', component: () => import('@/views/NotFoundView.vue'), meta: { title: 'Nie znaleziono' } },
];

const router = createRouter({
  history: createWebHistory(),
  routes,
  scrollBehavior(to, from, saved) {
    if (saved) return saved;
    // Changing only the query (catalog filters) or hash (novel tabs) keeps the scroll position.
    if (to.path === from.path) return false;
    return { top: 0 };
  },
});

router.beforeEach((to) => {
  const auth = useAuthStore();
  if (to.meta.requiresAuth && !auth.isAuthenticated) {
    return { name: 'login', query: { redirect: to.fullPath } };
  }
  if (to.meta.guestOnly && auth.isAuthenticated) {
    return { path: typeof to.query.redirect === 'string' ? to.query.redirect : '/' };
  }
  return true;
});

router.afterEach((to) => {
  // Views with dynamic titles (novel, chapter) set document.title themselves.
  if (to.meta.title !== undefined) {
    document.title = to.meta.title ? `${to.meta.title} · NovelHub` : 'NovelHub – czytaj powieści online';
  }
});

export default router;
