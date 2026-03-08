import { createRouter, createWebHistory } from 'vue-router'
import LoginView from '../views/LoginView.vue'
import EmployeesView from '../views/EmployeesView.vue'
import EmployeeTasksView from '../views/EmployeeTasksView.vue'
import ReportView from '../views/ReportView.vue'

const router = createRouter({
    history: createWebHistory(import.meta.env.BASE_URL),
    routes: [
        {
            path: '/',
            redirect: '/login'
        },
        {
            path: '/login',
            name: 'login',
            component: LoginView
        },
        {
            path: '/employees',
            name: 'employees',
            component: EmployeesView
        },
        {
            path: '/employees/:id/tasks',
            name: 'employee-tasks',
            component: EmployeeTasksView,
            props: true
        },
        {
            path: '/report',
            name: 'report',
            component: ReportView
        }
    ]
})

export default router
