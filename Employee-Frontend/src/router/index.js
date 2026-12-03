//This allows you to navigate between:
//- http://localhost:5173/login
//- http://localhost:5173/register


import { createRouter, createWebHistory } from "vue-router";

import Login from "../views/Login.vue";
import Register from "../views/Register.vue";

const routes = [
    {
        path: "/",
        redirect: "/login"
    },
    {
        path: "/login",
        component: Login
    },
    {
        path: "/register",
        component: Register
    },
  
];

const router = createRouter({
    history: createWebHistory(),
    routes
});

// Protect dashboard route


export default router;
