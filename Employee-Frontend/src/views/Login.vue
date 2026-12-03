
<script setup>
import { ref } from "vue";
import { useRouter } from "vue-router";
import api from "../services/api";

const router = useRouter();

// Login form data
const loginData = ref({
    email: "",
    password: ""
});

// UI states
const message = ref("");
const messageType = ref("");
const isLoading = ref(false);

// Login function
const login = async () => {
    // Clear previous messages
    message.value = "";
    messageType.value = "";

    // Prevent multiple submissions
    if (isLoading.value) return;

    isLoading.value = true;

    try {
        // Step 1: Prepare login credentials
        const payload = {
            email: loginData.value.email.trim(),
            password: loginData.value.password
        };

        // Step 2: Send credentials to backend
        const response = await api.post(
            "/api/auth/login",
            payload
        );

        // Step 3: Receive JWT token
        const token = response.data?.token;

        if (!token) {
            throw new Error(
                "Login response does not contain a JWT token."
            );
        }

        // Step 4: Store JWT token
        localStorage.setItem("token", token);

        // Step 5: Store user information
        const user = {
            email: response.data.email || payload.email,
            roles: Array.isArray(response.data.roles)
                ? response.data.roles
                : []
        };

        localStorage.setItem("user", JSON.stringify(user));

        // Step 6: Display success message
        message.value = "Login successful! Redirecting...";
        messageType.value = "success";

    } catch (error) {
        console.error("Login Error:", error);

        // Remove potentially stale authentication data
        localStorage.removeItem("token");
        localStorage.removeItem("user");

        // Handle different backend error formats
        const data = error.response?.data;

        let errorMessage =
            data?.message ||
            data?.title ||
            error.message ||
            "Invalid email or password.";

        // Handle ASP.NET Core validation errors
        if (data?.errors) {
            errorMessage = Object.values(data.errors)
                .flat()
                .join(" ");
        }

        message.value = errorMessage;
        messageType.value = "error";

        return;

    } finally {
        isLoading.value = false;
    }

    // Step 7: Navigate to Employee Dashboard
    try {
        await router.push("/EmployeeDashboard");
    } catch (navigationError) {
        console.error("Navigation Error:", navigationError);
        message.value = "Login successful, but dashboard navigation failed.";
        messageType.value = "error";
    }
};
</script>

<template>
    <div class="auth-container">

        <div class="auth-card">

            <div class="auth-header">
                <h2>Welcome Back</h2>
                <p>Login to your Employee Management account</p>
            </div>

            <form @submit.prevent="login">

                <!-- Email -->
                <div class="form-group">
                    <label for="email">Email Address</label>

                    <input
                        id="email"
                        type="email"
                        placeholder="Enter your email"
                        v-model="loginData.email"
                        autocomplete="username"
                        required
                        :disabled="isLoading"
                    />
                </div>

                <!-- Password -->
                <div class="form-group">
                    <label for="password">Password</label>

                    <input
                        id="password"
                        type="password"
                        placeholder="Enter your password"
                        v-model="loginData.password"
                        autocomplete="current-password"
                        required
                        :disabled="isLoading"
                    />
                </div>

                <!-- Login Button -->
                <button
                    type="submit"
                    :disabled="isLoading"
                >
                    {{ isLoading ? "Logging in..." : "Login" }}
                </button>

            </form>

            <!-- Success / Error Message -->
            <p
                v-if="message"
                class="message"
                :class="messageType"
                role="status"
                aria-live="polite"
            >
                {{ message }}
            </p>

            <!-- Register Link -->
            <p class="register-link">
                Don't have an account?
                <router-link to="/register">
                    Register
                </router-link>
            </p>

        </div>

    </div>
</template>

<style scoped>
.auth-container {
    display: flex;
    justify-content: center;
    align-items: center;
    min-height: 100vh;
    padding: 20px;
    background: #f1f5f9;
    box-sizing: border-box;
}

.auth-card {
    background: white;
    padding: 35px;
    width: 100%;
    max-width: 400px;
    border-radius: 12px;
    box-shadow: 0 4px 20px rgba(0, 0, 0, 0.08);
    text-align: center;
}

.auth-header h2 {
    color: #1e293b;
    margin-bottom: 8px;
    font-size: 26px;
}

.auth-header p {
    color: #64748b;
    margin-bottom: 25px;
    font-size: 14px;
}

.form-group {
    text-align: left;
    margin-bottom: 18px;
}

.form-group label {
    display: block;
    margin-bottom: 7px;
    font-size: 14px;
    font-weight: 600;
    color: #334155;
}

.form-group input {
    width: 100%;
    box-sizing: border-box;
    padding: 13px;
    border: 1px solid #cbd5e1;
    border-radius: 7px;
    outline: none;
    font-size: 14px;
    transition: border-color 0.2s;
}

.form-group input:focus {
    border-color: #2563eb;
}

.form-group input:disabled {
    background: #f1f5f9;
    cursor: not-allowed;
}

.auth-card button {
    width: 100%;
    padding: 13px;
    margin-top: 8px;
    background: #2563eb;
    color: white;
    border: none;
    border-radius: 7px;
    font-size: 15px;
    font-weight: 600;
    cursor: pointer;
    transition: background 0.2s;
}

.auth-card button:hover:not(:disabled) {
    background: #1d4ed8;
}

.auth-card button:disabled {
    opacity: 0.6;
    cursor: not-allowed;
}

.message {
    margin-top: 18px;
    padding: 11px;
    border-radius: 6px;
    font-size: 14px;
    overflow-wrap: anywhere;
}

.message.success {
    background: #dcfce7;
    color: #166534;
}

.message.error {
    background: #fee2e2;
    color: #b91c1c;
}

.register-link {
    margin-top: 22px;
    font-size: 14px;
    color: #64748b;
}

.register-link a {
    color: #2563eb;
    font-weight: 600;
    text-decoration: none;
}

.register-link a:hover {
    text-decoration: underline;
}
</style>
