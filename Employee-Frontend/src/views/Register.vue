
<script setup>
import { ref } from "vue";
import { useRouter } from "vue-router";
import api from "../services/api";

const router = useRouter();

// Registration form data
const registerData = ref({
    firstName: "",
    lastName: "",
    email: "",
    password: ""
});

// UI states
const message = ref("");
const messageType = ref("");
const isLoading = ref(false);

// Registration function
const register = async () => {
    // Clear previous messages
    message.value = "";
    messageType.value = "";

    // Prevent multiple submissions
    if (isLoading.value) return;

    // Step 1: Validate input fields
    const firstName = registerData.value.firstName.trim();
    const lastName = registerData.value.lastName.trim();
    const email = registerData.value.email.trim();
    const password = registerData.value.password;

    if (!firstName || !lastName || !email || !password) {
        message.value = "Please fill in all fields.";
        messageType.value = "error";
        return;
    }

    if (password.length < 8) {
        message.value = "Password must contain at least 8 characters.";
        messageType.value = "error";
        return;
    }

    isLoading.value = true;

    try {
        // Step 2: Prepare registration data
        const payload = {
            firstName,
            lastName,
            email,
            password
        };

        // Step 3: Send registration data to backend
        const response = await api.post(
            "/api/auth/register",
            payload
        );

        // Step 4: Display success message
        message.value =
            response.data?.message || "Registration successful!";

        messageType.value = "success";

        // Step 5: Reset form
        registerData.value = {
            firstName: "",
            lastName: "",
            email: "",
            password: ""
        };

        // Step 6: Redirect to login page
        await new Promise(resolve => setTimeout(resolve, 1000));

        await router.push("/login");

    } catch (error) {
        console.error("Registration Error:", error);

        const data = error.response?.data;

        // Step 7: Handle ASP.NET Core validation errors
        if (data?.errors) {
            message.value = Object.values(data.errors)
                .flat()
                .join(" ");
        } else {
            message.value =
                data?.message ||
                data?.title ||
                "Registration failed. Please try again.";
        }

        messageType.value = "error";

    } finally {
        isLoading.value = false;
    }
};
</script>

<template>
    <div class="auth-container">

        <div class="auth-card">

            <!-- Header -->
            <div class="auth-header">
                <h2>Create Account</h2>
                <p>Register to get started</p>
            </div>

            <form @submit.prevent="register">

                <!-- First Name -->
                <div class="form-group">
                    <label for="firstName">First Name</label>

                    <input
                        id="firstName"
                        type="text"
                        placeholder="Enter your first name"
                        v-model="registerData.firstName"
                        autocomplete="given-name"
                        required
                        :disabled="isLoading"
                    />
                </div>

                <!-- Last Name -->
                <div class="form-group">
                    <label for="lastName">Last Name</label>

                    <input
                        id="lastName"
                        type="text"
                        placeholder="Enter your last name"
                        v-model="registerData.lastName"
                        autocomplete="family-name"
                        required
                        :disabled="isLoading"
                    />
                </div>

                <!-- Email -->
                <div class="form-group">
                    <label for="email">Email Address</label>

                    <input
                        id="email"
                        type="email"
                        placeholder="Enter your email"
                        v-model="registerData.email"
                        autocomplete="email"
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
                        v-model="registerData.password"
                        autocomplete="new-password"
                        minlength="8"
                        required
                        :disabled="isLoading"
                    />

                    <small>
                        Minimum 8 characters, including uppercase,
                        lowercase, number and special character.
                    </small>
                </div>

                <!-- Register Button -->
                <button
                    type="submit"
                    :disabled="isLoading"
                >
                    {{ isLoading ? "Registering..." : "Register" }}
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

            <!-- Login Link -->
            <p class="login-link">
                Already have an account?
                <router-link to="/login">
                    Login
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

.form-group small {
    display: block;
    margin-top: 6px;
    color: #64748b;
    font-size: 11px;
    line-height: 1.5;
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

.login-link {
    margin-top: 22px;
    font-size: 14px;
    color: #64748b;
}

.login-link a {
    color: #2563eb;
    font-weight: 600;
    text-decoration: none;
}

.login-link a:hover {
    text-decoration: underline;
}
</style>
