<script setup>
import { ref, onMounted } from 'vue'
import { farmApi } from '@/api/farmApi'
import { useAppContextStore } from '@/stores/appContextStore'
import Card from 'primevue/card'
import Select from 'primevue/select'
import InputText from 'primevue/inputtext'
import InputNumber from 'primevue/inputnumber'
import Button from 'primevue/button'
import DataTable from 'primevue/datatable'
import Column from 'primevue/column'
import Tag from 'primevue/tag'

const store = useAppContextStore()
const targetOptions = [
  { label: 'Whole Herd (Batch)', value: true },
  { label: 'Single Goat', value: false },
]
const vaccineTypes = [
  { label: 'Deworming (+90 Days)', value: 'Deworming' },
  { label: 'ET Vaccine (+180 Days)', value: 'ET' },
  { label: 'FMD Vaccine (+180 Days)', value: 'FMD' },
  { label: 'PPR Vaccine (+3 Years)', value: 'PPR' },
  { label: 'Sick Treatment', value: 'Treatment' },
]

const records = ref([
  { id: 1, target: 'Whole Herd (64 Goats)', recordType: 'Deworming', medicineName: 'Albendazole', doneDate: '2026-09-12', nextDueDate: '2026-12-11', cost: 850, recordedBy: 'Mama' },
  { id: 2, target: 'Whole Herd (64 Goats)', recordType: 'ET', medicineName: 'Raksha ET', doneDate: '2026-07-01', nextDueDate: '2026-12-28', cost: 1200, recordedBy: 'You' },
])

const form = ref({
  isWholeHerd: true,
  goatTagNumber: '',
  recordType: 'Deworming',
  medicineName: '',
  doneDate: new Date().toISOString().slice(0, 10),
  cost: 0,
})

onMounted(async () => {
  try {
    const data = await farmApi.getHealthRecords()
    if (data?.length) records.value = data
  } catch {}
})

async function saveHealthRecord() {
  if (!form.value.medicineName) return
  const payload = { ...form.value, recordedBy: store.activeUser }
  try {
    const created = await farmApi.addHealthRecord(payload)
    records.value.unshift(created)
  } catch {
    const days = form.value.recordType === 'Deworming' ? 90 : form.value.recordType === 'PPR' ? 1095 : 180
    const next = new Date(form.value.doneDate)
    next.setDate(next.getDate() + days)
    records.value.unshift({
      id: Date.now(),
      target: form.value.isWholeHerd ? 'Whole Herd' : form.value.goatTagNumber,
      ...payload,
      nextDueDate: next.toISOString().slice(0, 10),
    })
  }
  form.value.medicineName = ''
  form.value.cost = 0
}
</script>

<template>
  <div style="max-width: 1100px; margin: 0 auto; display: flex; flex-direction: column; gap: 20px;">
    <Card>
      <template #title><i class="pi pi-heart-fill"></i> {{ store.t.health }}</template>
      <template #content>
        <div style="display: flex; flex-wrap: wrap; gap: 12px; align-items: center;">
          <Select v-model="form.isWholeHerd" :options="targetOptions" optionLabel="label" optionValue="value" />
          <InputText v-if="!form.isWholeHerd" v-model="form.goatTagNumber" placeholder="Goat Tag # (SKL-012)" />
          <Select v-model="form.recordType" :options="vaccineTypes" optionLabel="label" optionValue="value" />
          <InputText v-model="form.medicineName" placeholder="Medicine Name" />
          <input type="date" v-model="form.doneDate" style="padding: 8px; border: 1px solid #cbd5e1; border-radius: 6px;" />
          <InputNumber v-model="form.cost" prefix="₹ " placeholder="Cost" />
          <Button label="Save & Auto-Schedule" icon="pi pi-calendar-plus" @click="saveHealthRecord" />
        </div>
      </template>
    </Card>

    <DataTable :value="records" stripedRows showGridlines responsiveLayout="scroll">
      <Column field="target" header="Target" />
      <Column field="recordType" header="Type" />
      <Column field="medicineName" header="Medicine" />
      <Column field="doneDate" header="Done Date" />
      <Column header="Next Due Date">
        <template #body="{ data }">
          <Tag :value="data.nextDueDate" severity="warn" />
        </template>
      </Column>
      <Column header="Cost">
        <template #body="{ data }">₹{{ data.cost }}</template>
      </Column>
      <Column field="recordedBy" header="By" />
    </DataTable>
  </div>
</template>
