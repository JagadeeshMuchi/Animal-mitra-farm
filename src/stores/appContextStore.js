import { defineStore } from 'pinia'
import { ref, computed } from 'vue'

export const useAppContextStore = defineStore('appContext', () => {
  const activeUser = ref(localStorage.getItem('mm_user') || 'You')
  const lang = ref(localStorage.getItem('mm_lang') || 'EN')

  function setUser(user) {
    activeUser.value = user
    localStorage.setItem('mm_user', user)
  }

  function toggleLang() {
    lang.value = lang.value === 'EN' ? 'TE' : 'EN'
    localStorage.setItem('mm_lang', lang.value)
  }

  const t = computed(() => {
    const dict = {
      EN: {
        appTitle: 'HCM Mitra',
        dashboard: 'Dashboard',
        herd: 'Herd (60+ Goats)',
        weights: 'Weight & ADG',
        health: 'Vaccines & Health',
        breeding: 'Breeding Log',
        ledger: 'Partner Ledger',
        activeGoats: 'Active Goats',
        pregnantDoes: 'Pregnant Does',
        avgAdg: 'Avg Daily Gain',
        dueVaccines: 'Due Vaccines',
        saveAll: 'Save All Weights',
      },
      TE: {
        appTitle: 'మేకల మిత్ర',
        dashboard: 'డాష్‌బోర్డ్',
        herd: 'మేకల వివరాలు',
        weights: 'బరువు & పెరుగుదల',
        health: 'టీకాలు & ఆరోగ్యం',
        breeding: 'సంతానోత్పత్తి',
        ledger: 'ఖర్చులు & లాభాలు',
        activeGoats: 'మొత్తం మేకలు',
        pregnantDoes: 'చూడి మేకలు',
        avgAdg: 'రోజువారీ బరువు',
        dueVaccines: 'వేయాల్సిన టీకాలు',
        saveAll: 'బరువులు సేవ్ చేయండి',
      },
    }
    return dict[lang.value]
  })

  return { activeUser, lang, setUser, toggleLang, t }
})
