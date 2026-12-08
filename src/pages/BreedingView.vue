<script setup>
import { ref, onMounted } from 'vue'
import { farmApi } from '@/api/farmApi'
import { useAppContextStore } from '@/stores/appContextStore'
import Card from 'primevue/card'
import InputText from 'primevue/inputtext'
import Button from 'primevue/button'
import DataTable from 'primevue/datatable'
import Column from 'primevue/column'
import Tag from 'primevue/tag'

const store = useAppContextStore()
const breedings = ref([
  { id: 1, doeTag: 'SKL-001', buckTag: 'SKL-002', matingDate: '2026-07-18', expectedDeliveryDate: '2026-12-15', actualDeliveryDate: null, kidsBorn: 0, kidsAlive: 0 },
  { id: 2, doeTag: 'SKL-008', buckTag: 'SKL-002', matingDate: '2026-01-10', expectedDeliveryDate: '2026-06-09', actualDeliveryDate: '2026-06-11', kidsBorn: 2, kidsAlive: 2 },
])

const form = ref({
  doeTag: '',
  buckTag: '',
  matingDate: new Date().toISOString().slice(0, 10),
})

onMounted(async () => {
  try {
    const data = await farmApi.getBreedings()
    if (data?.length) breedings.value = data
  } catch {}
})

async function addBreeding() {
  if (!form.value.doeTag) return
  try {
    const created = await farmApi.addBreeding(form.value)
    breedings.value.unshift(created)
  } catch {
    const due = new Date(form.value.matingDate)
    due.setDate(due.getDate() + 150)
    breedings.value.unshift({
      id: Date.now(),
      ...form.value,
      expectedDeliveryDate: due.toISOString().slice(0, 10),
      actualDeliveryDate: null,
      kidsBorn: 0,
      kidsAlive: 0,
    })
  }
  form.value.doeTag = ''
}
</script>

<template>
  <div style="max-width: 1100px; margin: 0 auto; display: flex; flex-direction: column; gap: 20px;">
    <Card>
      <template #title><i class="pi pi-calendar-plus"></i> {{ store.t.breeding }} (+150 Days Auto)</template>
      <template #content>
        <div style="display: flex; flex-wrap: wrap; gap: 12px; align-items: center;">
          <InputText v-model="form.doeTag" placeholder="Mother Doe Tag #" />
          <InputText v-model="form.buckTag" placeholder="Father Buck Tag #" />
          <input type="date" v-model="form.matingDate" style="padding: 8px; border: 1px solid #cbd5e1; border-radius: 6px;" />
          <Button label="Log Mating Date" icon="pi pi-check" @click="addBreeding" />
        </div>
      </template>
    </Card>

    <DataTable :value="breedings" stripedRows showGridlines responsiveLayout="scroll">
      <Column field="doeTag" header="Mother (Doe)" />
      <Column field="buckTag" header="Sire (Buck)" />
      <Column field="matingDate" header="Mating Date" />
      <Column header="Expected Kidding (+150d)">
        <template #body="{ data }">
          <Tag :value="data.expectedDeliveryDate" severity="warn" />
        </template>
      </Column>
      <Column header="Kids Result">
        <template #body="{ data }">
          <span v-if="data.actualDeliveryDate">{{ data.kidsBorn }} Born / {{ data.kidsAlive }} Alive</span>
          <Tag v-else value="Pregnant" severity="info" />
        </template>
      </Column>
    </DataTable>
  </div>
</template>
