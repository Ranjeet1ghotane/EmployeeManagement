
import { createRouter, createWebHistory } from 'vue-router'

import Login from '../views/Login.vue'
import Register from '../views/Register.vue'
import EmployeeDashboard from '../views/EmployeeDashboard.vue'
import EmployeeHome from '../views/EmployeeHome.vue'
import ForgotPassword from "../views/ForgotPassword.vue";
import ResetPassword from "../views/ResetPassword.vue";
import VerifyCode from "../views/VerifyCode.vue";

const routes = [
  {
    path: '/',
    redirect: '/login'
  },
  {
    path: '/login',
    name: 'Login',
    component: Login
  },
  {
    path: '/register',
    name: 'Register',
    component: Register
  },
  {
    path: '/EmployeeDashboard',
    name: 'EmployeeDashboard',
    component: EmployeeDashboard,
    meta: {
      requiresAuth: true,
      roles: ['Administrator']
    }
  },
  {
    path: '/EmployeeHome',
    name: 'EmployeeHome',
    component: EmployeeHome,
    meta: {
      requiresAuth: true,
      roles: ['Employee']
    }
  },
  {
    path: '/forgot-password',
    name: 'ForgotPassword',
    component: ForgotPassword
  },
  {
    path: '/verify-code',
    name: 'VerifyCode',
    component: VerifyCode
  },
  {
    path: '/reset-password',
    name: 'ResetPassword',
    component: ResetPassword
  },
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

// Global navigation guard
router.beforeEach((to) => {
  const token = localStorage.getItem('token')
  let user = null

  try {
    user = JSON.parse(localStorage.getItem('user'))
  } catch {
    user = null
  }

  // Check whether authentication is required
  if (to.meta.requiresAuth && !token) {
    return { name: 'Login' }
  }

  // Check whether the logged-in user has the required role
  if (to.meta.roles && !to.meta.roles.includes(user?.role)) {
    if (user?.role === 'Administrator') {
      return { name: 'EmployeeDashboard' }
    }

    if (user?.role === 'Employee') {
      return { name: 'EmployeeHome' }
    }

    return { name: 'Login' }
  }

  return true
})

export default router
