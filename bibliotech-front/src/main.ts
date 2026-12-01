import { createApp } from 'vue'
import App from './App.vue'
import router from './router'
import { vMascara } from './utils/formatos'
import './assets/app.css'

createApp(App).use(router).directive('mascara', vMascara).mount('#app')
