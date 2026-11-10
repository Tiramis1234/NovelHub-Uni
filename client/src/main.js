import { createApp } from 'vue';
import { createPinia } from 'pinia';
import App from './App.vue';
import router from './router';
import { useAuthStore } from './stores/auth';
import './styles/main.scss';

const app = createApp(App);
app.use(createPinia());
app.use(router);

useAuthStore().refreshUser();

app.mount('#app');
