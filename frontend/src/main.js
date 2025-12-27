import { createApp } from 'vue'
import { createPinia } from 'pinia'
import App from './App.vue'
import router from './router'

// Создаем приложение и Pinia
const app = createApp(App)
const pinia = createPinia()

// Подключаем Pinia ПЕРЕД маршрутизатором
app.use(pinia)
app.use(router)

app.mount('#app')
