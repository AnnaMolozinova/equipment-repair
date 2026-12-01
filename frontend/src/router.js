import { createRouter, createWebHistory } from 'vue-router'
import TicketList from './pages/TicketList.vue'
import TicketNew from './pages/TicketNew.vue'
import Login from './pages/Login.vue'
import { useAuthStore } from './authStore.js'

export const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', component: TicketList, meta: { requiresAuth: true } },
    { path: '/new', component: TicketNew, meta: { requiresAuth: true, roles: ['Dispatcher'] } },
    { path: '/login', component: Login }
  ]
})

router.beforeEach((to) => {
  const auth = useAuthStore()
  
  // Если требуется авторизация, а пользователя нет
  if (to.meta.requiresAuth && !auth.user.value) {
    return '/login'
  }
  
  // Если есть ограничения по ролям и роль не подходит
  if (to.meta.roles && !to.meta.roles.includes(auth.user.value?.role)) {
    return '/'
  }
})