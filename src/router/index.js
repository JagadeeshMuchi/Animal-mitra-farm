import { createRouter, createWebHistory } from 'vue-router'
import MainLayout from '@/pages/MainLayout.vue'
import Login from '@/pages/Login.vue'
import BulkWeightView from '@/pages/BulkWeightView.vue'

const router = createRouter({
  history: createWebHistory(),
  routes: [
    {
      path: '/login',
      name: 'login',
      component: Login,
    },
    {
      path: '/',
      component: MainLayout,
      meta: { requiresAuth: true },
      children: [
        { path: '', name: 'dashboard', component: () => import('@/pages/DashboardView.vue') },
        { path: 'herd', name: 'herd', component: () => import('@/pages/HerdListView.vue') },
        { path: 'weights', name: 'weights', component: BulkWeightView },
        { path: 'health', name: 'health', component: () => import('@/pages/HealthCalendarView.vue') },
        { path: 'breeding', name: 'breeding', component: () => import('@/pages/BreedingView.vue') },
        { path: 'ledger', name: 'ledger', component: () => import('@/pages/PartnerLedgerView.vue') },
      ],
    },
  ],
})

router.beforeEach((to, from, next) => {
  const isAuthenticated = !!localStorage.getItem('mm_token')

  if (to.meta.requiresAuth && !isAuthenticated) {
    next('/login')
  } else if (to.path === '/login' && isAuthenticated) {
    next('/')
  } else {
    next()
  }
})

export default router
