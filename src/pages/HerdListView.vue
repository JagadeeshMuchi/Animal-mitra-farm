<script setup>
import { ref, computed, onMounted } from 'vue'
import { farmApi } from '@/api/farmApi'
import { useAppContextStore } from '@/stores/appContextStore'
import DataTable from 'primevue/datatable'
import Column from 'primevue/column'
import Button from 'primevue/button'
import InputText from 'primevue/inputtext'
import Select from 'primevue/select'
import Tag from 'primevue/tag'
import Dialog from 'primevue/dialog'

const store = useAppContextStore()
const search = ref('')
const statusFilter = ref('All')
const showAddDialog = ref(false)

const statusOptions = ['All', 'Active', 'Pregnant', 'Sold']
const genderOptions = ['Female', 'Male']

const goats = ref([
  { id: 1, tagNumber: 'SKL-001', gender: 'Female', breed: 'Osmanabadi', dateOfBirth: '2025-03-10', motherTagId: '-', status: 'Pregnant', latestWeightKg: 28.5 },
  { id: 2, tagNumber: 'SKL-002', gender: 'Male', breed: 'Osmanabadi', dateOfBirth: '2025-01-15', motherTagId: '-', status: 'Active', latestWeightKg: 36.0 },
  { id: 3, tagNumber: 'SKL-003', gender: 'Female', breed: 'Local Coastal', dateOfBirth: '2026-06-20', motherTagId: 'SKL-001', status: 'Active', latestWeightKg: 14.2 },
])

const newGoat = ref({
  tagNumber: '',
  gender: 'Female',
  breed: 'Osmanabadi',
  dateOfBirth: new Date().toISOString().slice(0, 10),
  motherTagId: '',
  status: 'Active',
})

onMounted(async () => {
  try {
    const data = await farmApi.getGoats()
    if (data?.length) goats.value = data
  } catch {}
})

const filteredGoats = computed(() => {
  return goats.value.filter((g) => {
    const matchesTag = g.tagNumber.toLowerCase().includes(search.value.toLowerCase()) ||
                       g.breed.toLowerCase().includes(search.value.toLowerCase())
    const matchesStatus = statusFilter.value === 'All' || g.status === statusFilter.value
    return matchesTag && matchesStatus
  })
})

async function handleAddGoat() {
  if (!newGoat.value.tagNumber) return
  try {
    const created = await farmApi.addGoat(newGoat.value)
    goats.value.unshift(created)
  } catch {
    goats.value.unshift({ id: Date.now(), ...newGoat.value, latestWeightKg: 0 })
  }
  newGoat.value.tagNumber = ''
  showAddDialog.value = false
}
</script>

<template>
  <div style="max-width: 1100px; margin: 0 auto; display: flex; flex-direction: column; gap: 16px;">
    <div style="background: #fff; padding: 16px; border-radius: 10px; border: 1px solid #e2e8f0; display: flex; justify-content: space-between; align-items: center; flex-wrap: wrap; gap: 12px;">
      <h3><i class="pi pi-list"></i> {{ store.t.herd }}</h3>
      <Button label="Add New Goat" icon="pi pi-plus" @click="showAddDialog = true" />
    </div>

    <!-- Filter Bar -->
    <div style="display: flex; gap: 12px; flex-wrap: wrap;">
      <InputText v-model="search" placeholder="Search Tag # or Breed..." />
      <Select v-model="statusFilter" :options="statusOptions" placeholder="Filter Status" />
    </div>

    <!-- Herd Table -->
    <DataTable :value="filteredGoats" paginator :rows="15" stripedRows showGridlines responsiveLayout="scroll">
      <Column field="tagNumber" header="Tag #" sortable />
      <Column field="gender" header="Gender" sortable />
      <Column field="breed" header="Breed" sortable />
      <Column field="dateOfBirth" header="DOB / Age" sortable />
      <Column field="motherTagId" header="Mother Tag" />
      <Column header="Latest Weight" sortable field="latestWeightKg">
        <template #body="{ data }">{{ data.latestWeightKg }} kg</template>
      </Column>
      <Column header="Status">
        <template #body="{ data }">
          <Tag :value="data.status" :severity="data.status === 'Pregnant' ? 'warn' : 'success'" />
        </template>
      </Column>
    </DataTable>

    <!-- Add Goat Dialog -->
    <Dialog v-model:visible="showAddDialog" header="Register New Goat" modal style="width: 400px;">
      <div style="display: flex; flex-direction: column; gap: 12px; padding-top: 8px;">
        <InputText v-model="newGoat.tagNumber" placeholder="Tag # (e.g. SKL-065)" />
        <Select v-model="newGoat.gender" :options="genderOptions" />
        <InputText v-model="newGoat.breed" placeholder="Breed (Osmanabadi / Local)" />
        <input type="date" v-model="newGoat.dateOfBirth" style="padding: 8px; border: 1px solid #cbd5e1; border-radius: 6px;" />
        <InputText v-model="newGoat.motherTagId" placeholder="Mother Tag # (Optional)" />
        <Button label="Save Goat" icon="pi pi-check" @click="handleAddGoat" />
      </div>
    </Dialog>
  </div>
</template>
