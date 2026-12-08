<script setup>
import { ref, computed, onMounted } from 'vue'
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
const entryTypes = ['Expense', 'Sale']

const entries = ref([
  { id: 1, entryDate: '2026-11-20', entryType: 'Expense', category: 'Chaff Cutter & Troughs', amount: 22000, partnerName: 'You' },
  { id: 2, entryDate: '2026-11-25', entryType: 'Expense', category: 'Green Fodder & Concentrate', amount: 6500, partnerName: 'Mama' },
  { id: 3, entryDate: '2026-12-02', entryType: 'Sale', category: 'Sold 3 Grower Bucks', amount: 36000, partnerName: 'Mama' },
])

const form = ref({
  entryDate: new Date().toISOString().slice(0, 10),
  entryType: 'Expense',
  category: '',
  amount: null,
})

onMounted(async () => {
  try {
    const data = await farmApi.getLedger()
    if (data?.length) entries.value = data
  } catch {}
})

const totals = computed(() => {
  let youPaid = 0, mamaPaid = 0, totalSales = 0
  entries.value.forEach((e) => {
    const amt = Number(e.amount) || 0
    if (e.entryType === 'Expense') {
      if (e.partnerName === 'You') youPaid += amt
      else mamaPaid += amt
    } else {
      totalSales += amt
    }
  })
  return { youPaid, mamaPaid, totalSales, netProfit: totalSales - (youPaid + mamaPaid) }
})

async function addEntry() {
  if (!form.value.category || !form.value.amount) return
  const payload = { ...form.value, partnerName: store.activeUser }
  try {
    const created = await farmApi.addLedgerEntry(payload)
    entries.value.unshift(created)
  } catch {
    entries.value.unshift({ id: Date.now(), ...payload })
  }
  form.value.category = ''
  form.value.amount = null
}
</script>

<template>
  <div style="max-width: 1100px; margin: 0 auto; display: flex; flex-direction: column; gap: 20px;">
    <div style="display: grid; grid-template-columns: repeat(auto-fit, minmax(200px, 1fr)); gap: 16px;">
      <Card>
        <template #title><small>You Invested</small></template>
        <template #content><h3>₹{{ totals.youPaid.toLocaleString() }}</h3></template>
      </Card>
      <Card>
        <template #title><small>Mama Invested</small></template>
        <template #content><h3>₹{{ totals.mamaPaid.toLocaleString() }}</h3></template>
      </Card>
      <Card>
        <template #title><small>Total Sales</small></template>
        <template #content><h3 style="color: #047857;">₹{{ totals.totalSales.toLocaleString() }}</h3></template>
      </Card>
      <Card>
        <template #title><small>Net Profit</small></template>
        <template #content><h3 :style="{ color: totals.netProfit >= 0 ? '#047857' : '#dc2626' }">₹{{ totals.netProfit.toLocaleString() }}</h3></template>
      </Card>
    </div>

    <Card>
      <template #title><i class="pi pi-wallet"></i> {{ store.t.ledger }} (Logging as: {{ store.activeUser }})</template>
      <template #content>
        <div style="display: flex; flex-wrap: wrap; gap: 12px; align-items: center;">
          <Select v-model="form.entryType" :options="entryTypes" />
          <InputText v-model="form.category" placeholder="Item (Feed, Medicine, Sale)" />
          <InputNumber v-model="form.amount" prefix="₹ " placeholder="Amount" />
          <input type="date" v-model="form.entryDate" style="padding: 8px; border: 1px solid #cbd5e1; border-radius: 6px;" />
          <Button label="Add Entry" icon="pi pi-plus" @click="addEntry" />
        </div>
      </template>
    </Card>

    <DataTable :value="entries" stripedRows showGridlines responsiveLayout="scroll">
      <Column field="entryDate" header="Date" />
      <Column header="Type">
        <template #body="{ data }">
          <Tag :value="data.entryType" :severity="data.entryType === 'Sale' ? 'success' : 'danger'" />
        </template>
      </Column>
      <Column field="category" header="Description" />
      <Column field="partnerName" header="Partner" />
      <Column header="Amount">
        <template #body="{ data }"><strong>₹{{ Number(data.amount).toLocaleString() }}</strong></template>
      </Column>
    </DataTable>
  </div>
</template>
