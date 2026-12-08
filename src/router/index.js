import { createRouter, createWebHistory } from 'vue-router'
import MainLayout from '@/pages/MainLayout.vue'
import BulkWeightView from '@/pages/BulkWeightView.vue'

const router = createRouter({
  history: createWebHistory(),
  routes: [
    {
      path: '/',
      component: MainLayout,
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

export default router
