
import { createRouter, createWebHistory } from 'vue-router';
const HomeView = () => import('../views/HomeView.vue');
const EmployeeForm = () => import('../components/EmployeeForm.vue');

const routes = [
    { path: '/', name: 'home', component: HomeView },
    { path: '/add', name: 'add', component: EmployeeForm },
    { path: '/edit/:id', name: 'edit', component: EmployeeForm, props: true }
];

const router = createRouter({
    history: createWebHistory(),
    routes,
});

export default router;
