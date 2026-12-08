<script setup>
import { ref, onMounted } from 'vue'
import { farmApi } from '@/api/farmApi'
import { useAppContextStore } from '@/stores/appContextStore'
import Card from 'primevue/card'
import Button from 'primevue/button'
import DataTable from 'primevue/datatable'
import Column from 'primevue/column'
import Tag from 'primevue/tag'

const store = useAppContextStore()
const stats = ref({
  activeGoats: 64,
  pregnantDoes: 18,
  avgAdgGrams: 92,
  dueVaccinesCount: 3,
  upcomingAlerts: [
    { id: 1, type: 'Deworming', target: 'Whole Herd (64 Goats)', dueDate: '2026-12-12', status: 'Due Soon' },
    { id: 2, type: 'Delivery Due', target: 'Doe SKL-009', dueDate: '2026-12-15', status: 'Pregnant (Day 143)' },
    { id: 3, type: 'Low ADG Alert', target: 'Kid SKL-041 (48 g/day)', dueDate: '2026-12-08', status: 'Check Feed/Worms' },
  ],
})

onMounted(async () => {
  try {
    const data = await farmApi.getDashboard()
    if (data) stats.value = data
  } catch {}
})
</script>

<template>
  <div style="max-width: 1100px; margin: 0 auto; display: flex; flex-direction: column; gap: 20px;">
    <!-- 4 Top KPI Cards -->
    <div style="display: grid; grid-template-columns: repeat(auto-fit, minmax(220px, 1fr)); gap: 16px;">
      <Card>
        <template #title><small style="color: #64748b"><i class="pi pi-list"></i> {{ store.t.activeGoats }}</small></template>
        <template #content><h2 style="font-size: 1.8rem;">{{ stats.activeGoats }}</h2></template>
      </Card>
      <Card>
        <template #title><small style="color: #64748b"><i class="pi pi-heart"></i> {{ store.t.pregnantDoes }}</small></template>
        <template #content><h2 style="font-size: 1.8rem; color: #047857;">{{ stats.pregnantDoes }}</h2></template>
      </Card>
      <Card>
        <template #title><small style="color: #64748b"><i class="pi pi-chart-line"></i> {{ store.t.avgAdg }}</small></template>
        <template #content><h2 style="font-size: 1.8rem; color: #047857;">{{ stats.avgAdgGrams }} g/day</h2></template>
      </Card>
      <Card>
        <template #title><small style="color: #64748b"><i class="pi pi-bell"></i> {{ store.t.dueVaccines }}</small></template>
        <template #content><h2 style="font-size: 1.8rem; color: #d97706;">{{ stats.dueVaccinesCount }}</h2></template>
      </Card>
    </div>

    <!-- Quick Action Shortcuts -->
    <div style="display: flex; flex-wrap: wrap; gap: 12px;">
      <RouterLink to="/weights" style="text-decoration: none;">
        <Button label="Log Monthly Weights" icon="pi pi-sliders-h" />
      </RouterLink>
      <RouterLink to="/health" style="text-decoration: none;">
        <Button label="Record Vaccine / Deworming" icon="pi pi-heart-fill" severity="secondary" outlined />
      </RouterLink>
      <RouterLink to="/ledger" style="text-decoration: none;">
        <Button label="Add Feed Expense or Sale" icon="pi pi-wallet" severity="secondary" outlined />
      </RouterLink>
    </div>

    <!-- Urgent Action Alerts -->
    <Card>
      <template #title><i class="pi pi-exclamation-circle"></i> Action Alerts & Upcoming Schedule</template>
      <template #content>
        <DataTable :value="stats.upcomingAlerts" stripedRows responsiveLayout="scroll">
          <Column field="type" header="Alert Type" />
          <Column field="target" header="Goat / Batch" />
          <Column field="dueDate" header="Due Date" />
          <Column header="Status">
            <template #body="{ data }">
              <Tag :value="data.status" severity="warn" />
            </template>
          </Column>
        </DataTable>
      </template>
    </Card>
  </div>
</template>
