import { request } from './client';
import { viewerId } from './viewer';

const qs = (params) => {
  const search = new URLSearchParams();
  Object.entries(params).forEach(([key, value]) => {
    if (value !== undefined && value !== null && value !== '') search.set(key, value);
  });
  const text = search.toString();
  return text ? `?${text}` : '';
};

const enc = encodeURIComponent;

export const novelsApi = {
  search: (params, signal) => request(`/api/novels${qs(params)}`, { signal }),
  featured: (limit = 5) => request(`/api/novels/featured${qs({ limit })}`),
  recentlyUpdated: (limit = 8) => request(`/api/novels/recently-updated${qs({ limit })}`),
  topRated: (limit = 12) => request(`/api/novels/top-rated${qs({ limit })}`),
  suggest: (q, signal) => request(`/api/novels/suggest${qs({ q })}`, { signal }),
  get: (slug) => request(`/api/novels/${enc(slug)}`),
  chapter: (slug, number) => request(`/api/novels/${enc(slug)}/chapters/${number}`),
  recordView: (slug) => request(`/api/novels/${enc(slug)}/views`, { method: 'POST', headers: { 'X-Viewer-Id': viewerId() } }),
  rate: (slug, value) => request(`/api/novels/${enc(slug)}/rating`, { method: 'PUT', body: { value } }),
  removeRating: (slug) => request(`/api/novels/${enc(slug)}/rating`, { method: 'DELETE' }),
  genres: () => request('/api/genres'),
};

export const commentsApi = {
  list: (slug, { chapter, page } = {}) => request(`/api/novels/${enc(slug)}/comments${qs({ chapter, page })}`),
  create: (slug, body) => request(`/api/novels/${enc(slug)}/comments`, { method: 'POST', body }),
  edit: (id, content) => request(`/api/comments/${id}`, { method: 'PUT', body: { content } }),
  remove: (id) => request(`/api/comments/${id}`, { method: 'DELETE' }),
};

export const authApi = {
  register: (body) => request('/api/auth/register', { method: 'POST', body }),
  login: (body) => request('/api/auth/login', { method: 'POST', body }),
  me: () => request('/api/auth/me'),
};

export const meApi = {
  library: () => request('/api/me/library'),
  addToLibrary: (slug) => request(`/api/me/library/${enc(slug)}`, { method: 'PUT' }),
  removeFromLibrary: (slug) => request(`/api/me/library/${enc(slug)}`, { method: 'DELETE' }),
  progress: (slug, chapterNumber) => request(`/api/me/progress/${enc(slug)}`, { method: 'PUT', body: { chapterNumber } }),
  profile: () => request('/api/me/profile'),
};
