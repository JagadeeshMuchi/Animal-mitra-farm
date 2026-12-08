<script setup>
import { useRouter } from 'vue-router'
import { useAppContextStore } from '@/stores/appContextStore'
import Button from 'primevue/button'
import SelectButton from 'primevue/selectbutton'

const router = useRouter()
const store = useAppContextStore()
const userOptions = ['You', 'Mama']

const navItems = [
  { to: '/', key: 'dashboard', icon: 'pi pi-chart-bar' },
  { to: '/herd', key: 'herd', icon: 'pi pi-list' },
  { to: '/weights', key: 'weights', icon: 'pi pi-sliders-h' },
  { to: '/health', key: 'health', icon: 'pi pi-heart-fill' },
  { to: '/breeding', key: 'breeding', icon: 'pi pi-calendar-plus' },
  { to: '/ledger', key: 'ledger', icon: 'pi pi-wallet' },
]

function handleLogout() {
  localStorage.removeItem('mm_token')
  router.push('/login')
}
</script>

<template>
  <div class="app-shell">
    <!-- Left Sidebar -->
    <aside class="sidebar">
      <div class="brand">
        <i class="pi pi-shield" style="font-size: 1.4rem"></i>
        <div>
          <h2>{{ store.t.appTitle }}</h2>
          <small>Srikakulam Goat Farm</small>
        </div>
      </div>

      <nav class="nav-links">
        <RouterLink
          v-for="item in navItems"
          :key="item.to"
          :to="item.to"
          class="nav-item"
          active-class="active"
        >
          <i :class="item.icon"></i>
          <span>{{ store.t[item.key] }}</span>
        </RouterLink>
      </nav>
    </aside>

    <!-- Main Area -->
    <div class="main-area">
      <header class="topbar">
        <div class="user-label">
          <i class="pi pi-user"></i>
          <span>Recording as: <strong>{{ store.activeUser }}</strong></span>
        </div>

        <div class="topbar-actions">
          <SelectButton
            :modelValue="store.activeUser"
            @update:modelValue="store.setUser"
            :options="userOptions"
            :allowEmpty="false"
            size="small"
          />
          <Button
            :label="store.lang === 'EN' ? 'తెలుగు' : 'English'"
            icon="pi pi-globe"
            severity="secondary"
            outlined
            size="small"
            @click="store.toggleLang"
          />
          <Button
            :label="store.lang === 'TE' ? 'లాగౌట్' : 'Logout'"
            icon="pi pi-sign-out"
            severity="danger"
            outlined
            size="small"
            @click="handleLogout"
          />
        </div>
      </header>

      <main class="content">
        <RouterView />
      </main>
    </div>
  </div>
</template>

<style>
* { box-sizing: border-box; margin: 0; padding: 0; font-family: system-ui, -apple-system, sans-serif; }
body { background: #f8fafc; color: #1e293b; }
.app-shell { display: flex; min-height: 100vh; }
.sidebar { width: 250px; background: #064e3b; color: #fff; flex-shrink: 0; }
.brand { display: flex; align-items: center; gap: 10px; padding: 18px; border-bottom: 1px solid #065f46; }
.brand h2 { font-size: 1.15rem; }
.brand small { color: #a7f3d0; font-size: 0.75rem; }
.nav-links { display: flex; flex-direction: column; padding: 10px; gap: 4px; }
.nav-item { display: flex; align-items: center; gap: 10px; padding: 11px 14px; color: #ecfdf5; text-decoration: none; border-radius: 8px; font-size: 0.92rem; }
.nav-item:hover { background: #065f46; }
.nav-item.active { background: #047857; font-weight: 600; }
.main-area { flex: 1; display: flex; flex-direction: column; }
.topbar { background: #fff; border-bottom: 1px solid #e2e8f0; padding: 12px 20px; display: flex; justify-content: space-between; align-items: center; flex-wrap: wrap; gap: 10px; }
.user-label { display: flex; align-items: center; gap: 8px; font-size: 0.9rem; }
.topbar-actions { display: flex; align-items: center; gap: 10px; }
.content { padding: 20px; flex: 1; }
@media (max-width: 768px) {
  .app-shell { flex-direction: column; }
  .sidebar { width: 100%; }
  .nav-links { flex-direction: row; overflow-x: auto; }
}
</style>
