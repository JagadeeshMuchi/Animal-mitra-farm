<script setup>
import { ref, onMounted } from 'vue'
import { farmApi } from '@/api/farmApi'
import { useAppContextStore } from '@/stores/appContextStore'
import DataTable from 'primevue/datatable'
import Column from 'primevue/column'
import InputNumber from 'primevue/inputnumber'
import InputText from 'primevue/inputtext'
import Button from 'primevue/button'
import Tag from 'primevue/tag'
import Message from 'primevue/message'

const store = useAppContextStore()
const weighedDate = ref(new Date().toISOString().slice(0, 10))
const goats = ref([])
const saving = ref(false)
const statusMsg = ref('')

onMounted(async () => {
  try {
    const data = await farmApi.getGoats()
    goats.value = data.map((g) => ({ ...g, newWeightKg: null, notes: '', latestAdg: g.latestAdgGrams ?? null }))
  } catch {
    goats.value = [
      { id: 1, tagNumber: 'SKL-001', breed: 'Osmanabadi', latestWeightKg: 21.5, latestAdg: 95, newWeightKg: null, notes: '' },
       { id: 1, tagNumber: 'SKL-003', breed: 'bengal tiger', latestWeightKg: 21.5, latestAdg: 75, newWeightKg: null, notes: '' },
      { id: 2, tagNumber: 'SKL-002', breed: 'Local Coastal', latestWeightKg: 18.0, latestAdg: 55, newWeightKg: null, notes: '' },
    ]
  }
})

function getAdgSeverity(adg) {
  if (adg === null || adg === undefined) return 'secondary'
  if (adg >= 90) return 'success'
  if (adg >= 60) return 'warn'
  return 'danger'
}

async function submitWeights() {
  const entries = goats.value
    .filter((g) => g.newWeightKg && g.newWeightKg > 0)
    .map((g) => ({ goatId: g.id, weightKg: g.newWeightKg, notes: g.notes }))

  if (!entries.length) {
    statusMsg.value = 'Enter at least one weight first.'
    return
  }

  saving.value = true
  try {
    const updated = await farmApi.saveBulkWeights({
      weighedDate: weighedDate.value,
      recordedBy: store.activeUser,
      entries,
    })
    updated.forEach((res) => {
      const row = goats.value.find((g) => g.id === res.goatId)
      if (row) {
        row.latestWeightKg = res.weightKg
        row.latestAdg = res.adgGrams
        row.newWeightKg = null
      }
    })
    statusMsg.value = `Saved ${entries.length} weights successfully!`
  } catch (err) {
    statusMsg.value = err.message
  } finally {
    saving.value = false
  }
}
</script>

<template>
  <div style="max-width: 1100px; margin: 0 auto; display: flex; flex-direction: column; gap: 16px;">
    <div style="background: #fff; padding: 16px; border-radius: 10px; border: 1px solid #e2e8f0; display: flex; justify-content: space-between; align-items: center; flex-wrap: wrap; gap: 12px;">
      <div>
        <h3><i class="pi pi-sliders-h"></i> {{ store.t.weights }}</h3>
        <small style="color: #64748b">Green: &gt;90g/day | Yellow: 60–90g/day | Red: &lt;60g/day</small>
      </div>

      <div style="display: flex; gap: 10px; align-items: center;">
        <input type="date" v-model="weighedDate" style="padding: 8px; border: 1px solid #cbd5e1; border-radius: 6px;" />
        <Button :label="store.t.saveAll" icon="pi pi-check" :loading="saving" @click="submitWeights" />
      </div>
    </div>

    <Message v-if="statusMsg" severity="success">{{ statusMsg }}</Message>

    <DataTable :value="goats" stripedRows showGridlines responsiveLayout="scroll">
      <Column field="tagNumber" header="Tag #" sortable />
      <Column field="breed" header="Breed" />
      <Column header="Last Weight">
        <template #body="{ data }">{{ data.latestWeightKg ?? '-' }} kg</template>
      </Column>
      <Column header="Current ADG">
        <template #body="{ data }">
          <Tag
            :value="data.latestAdg !== null ? `${data.latestAdg} g/day` : 'New'"
            :severity="getAdgSeverity(data.latestAdg)"
          />
        </template>
      </Column>
      <Column header="New Weight (kg)">
        <template #body="{ data }">
          <InputNumber v-model="data.newWeightKg" :minFractionDigits="1" :maxFractionDigits="2" placeholder="0.0" inputStyle="width: 90px" />
        </template>
      </Column>
      <Column header="Notes">
        <template #body="{ data }">
          <InputText v-model="data.notes" placeholder="Optional" size="small" />
        </template>
      </Column>
    </DataTable>
  </div>
</template>
