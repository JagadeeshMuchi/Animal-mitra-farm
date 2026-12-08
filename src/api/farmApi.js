import httpClient from './httpClient'

export const farmApi = {
    //Login 
     checkLoginUser:()=>httpClient.get('/login'),
  // Dashboard
  getDashboard: () => httpClient.get('/dashboard'),

  // Goats (Herd Registry)
  getGoats: () => httpClient.get('/goats'),
  addGoat: (data) => httpClient.post('/goats', data),
  updateGoat: (id, data) => httpClient.put(`/goats/${id}`, data),

  // Weights & ADG
  getWeightHistory: (goatId) => httpClient.get(`/weights/goat/${goatId}`),
  saveBulkWeights: (payload) => httpClient.post('/weights/bulk', payload),

  // Health & Vaccines
  getHealthRecords: () => httpClient.get('/health'),
  addHealthRecord: (payload) => httpClient.post('/health', payload),

  // Breeding
  getBreedings: () => httpClient.get('/breeding'),
  addBreeding: (payload) => httpClient.post('/breeding', payload),

  // Partner Ledger
  getLedger: () => httpClient.get('/ledger'),
  addLedgerEntry: (payload) => httpClient.post('/ledger', payload),

}
