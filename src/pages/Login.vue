<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAppContextStore } from '@/stores/appContextStore'
import { farmApi } from '@/api/farmApi'
import Card from 'primevue/card'
import InputText from 'primevue/inputtext'
import Password from 'primevue/password'
import Button from 'primevue/button'
import Message from 'primevue/message'

const router = useRouter()
const store = useAppContextStore()

const username = ref('')
const password = ref('')
const loading = ref(false)
const errorMsg = ref('')

async function handleLogin() {
  errorMsg.value = ''
  if (!username.value || !password.value) {
    errorMsg.value = store.lang === 'TE' ? 'యూజర్ నేమ్ మరియు పాస్‌వర్డ్ నమోదు చేయండి' : 'Please enter username and password.'
    return
  }

  loading.value = true
  try {
    const data = await farmApi.checkLoginUser('/auth/login', {
      username: username.value,
      password: password.value,
    })

    localStorage.setItem('mm_token', data.token)
    if (data.user?.name) store.setUser(data.user.name)
    router.push('/')
  } catch (err) {
    // Demo fallback so you can test immediately before adding .NET AuthController
    if ((username.value === 'admin' || username.value === 'mama') && password.value === '1234') {
      localStorage.setItem('mm_token', 'demo-token')
      store.setUser(username.value === 'mama' ? 'Mama' : 'You')
      router.push('/')
    } else {
      errorMsg.value = err.message || (store.lang === 'TE' ? 'తప్పు యూజర్ నేమ్ లేదా పాస్‌వర్డ్' : 'Invalid username or password.')
    }
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <div style="min-height: 100vh; display: flex; align-items: center; justify-content: center; background: #ecfdf5; padding: 16px;">
    <Card style="width: 100%; max-width: 400px;">
      <template #title>
        <div style="display: flex; justify-content: space-between; align-items: center;">
          <span><i class="pi pi-shield"></i> {{ store.t.appTitle }}</span>
          <Button
            :label="store.lang === 'EN' ? 'తెలుగు' : 'English'"
            icon="pi pi-globe"
            severity="secondary"
            outlined
            size="small"
            @click="store.toggleLang"
          />
        </div>
      </template>

      <template #subtitle>
        {{ store.lang === 'TE' ? 'ఫారమ్ మేనేజ్‌మెంట్ లాగిన్' : 'Srikakulam Goat Farm Login' }}
      </template>

      <template #content>
        <form @submit.prevent="handleLogin" style="display: flex; flex-direction: column; gap: 14px; margin-top: 8px;">
          <Message v-if="errorMsg" severity="error">{{ errorMsg }}</Message>

          <div style="display: flex; flex-direction: column; gap: 6px;">
            <label style="font-size: 0.88rem; font-weight: 600;">
              {{ store.lang === 'TE' ? 'యూజర్ నేమ్ / ఫోన్' : 'Username or Phone' }}
            </label>
            <InputText v-model.trim="username" placeholder="admin or mama" fluid />
          </div>

          <div style="display: flex; flex-direction: column; gap: 6px;">
            <label style="font-size: 0.88rem; font-weight: 600;">
              {{ store.lang === 'TE' ? 'పాస్‌వర్డ్ / PIN' : 'Password / PIN' }}
            </label>
            <Password v-model="password" :feedback="false" toggleMask placeholder="1234" fluid />
          </div>

          <Button
            type="submit"
            :label="store.lang === 'TE' ? 'లాగిన్ (Login)' : 'Login to Farm'"
            icon="pi pi-sign-in"
            :loading="loading"
            fluid
          />
        </form>
      </template>
    </Card>
  </div>
</template>
