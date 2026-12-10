<script setup>
import { ref } from "vue";
import { useRouter } from "vue-router";
import api from "../services/api";

const router = useRouter();

const loginData = ref({
  email: "",
  password: ""
});

const message = ref("");
const messageType = ref("");
const isLoading = ref(false);

const login = async () => {
  message.value = "";
  messageType.value = "";

  if (isLoading.value) return;

  isLoading.value = true;

  let role = "";
  try {
    const payload = {
      email: loginData.value.email.trim(),
      password: loginData.value.password
    };

    const response = await api.post("/api/auth/login", payload);

    const token = response.data?.token;

    if (!token) {
      throw new Error("Login response does not contain a JWT token.");
    }

    localStorage.setItem("token", token);
    role = response.data?.role;

    if (!role) {
      throw new Error("Login response does not contain a user role.");
    }

    const user = {
      email: response.data.email || payload.email,
      role: role
    };

    localStorage.setItem("user", JSON.stringify(user));

    message.value = "Login successful! Redirecting...";
    messageType.value = "success";

  } catch (error) {
    console.error("Login Error:", error);

    localStorage.removeItem("token");
    localStorage.removeItem("user");

    const data = error.response?.data;

    let errorMessage =
      data?.message ||
      data?.title ||
      error.message ||
      "Invalid email or password.";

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

  try {
    if (role === "Administrator") {
      await router.push("/EmployeeDashboard");
    } else if (role === "Employee") {
      await router.push("/EmployeeHome");
    } else {
      throw new Error("Invalid user role.");
    }
  } catch (navigationError) {
    console.error("Navigation Error:", navigationError);
    message.value = "Login successful, but dashboard navigation failed.";
    messageType.value = "error";
  }
};
</script>

<template>
  <div class="auth-page">

    <div class="auth-wrapper">

      <!-- Left Branding Section -->
      <section class="welcome-panel">

        <div class="brand">
          <div class="brand-icon">EM</div>
          <span>Employee<span class="brand-highlight">Hub</span></span>
        </div>

        <div class="welcome-content">
          <span class="welcome-tag">EMPLOYEE MANAGEMENT SYSTEM</span>

          <h1>
            Manage your team.
            <span>Grow your business.</span>
          </h1>

          <p>
            A smarter way to manage employees, organize departments
            and keep your workforce connected.
          </p>

          <div class="feature-list">
            <div class="feature">
              <span class="feature-check">✓</span>
              <span>Centralized employee management</span>
            </div>

            <div class="feature">
              <span class="feature-check">✓</span>
              <span>Easy employee tracking</span>
            </div>

            <div class="feature">
              <span class="feature-check">✓</span>
              <span>Simple and organized dashboard</span>
            </div>
          </div>
        </div>

        <div class="welcome-footer">
          © 2026 EmployeeHub. All rights reserved.
        </div>

      </section>

      <!-- Right Login Section -->
      <section class="form-panel">

        <div class="mobile-brand">
          <div class="brand-icon">EM</div>
          <span>Employee<span class="brand-highlight">Hub</span></span>
        </div>

        <div class="form-content">

          <div class="form-heading">
            <div class="heading-icon">↗</div>
            <span class="form-tag">WELCOME BACK</span>

            <h2>Sign in to your account</h2>

            <p>
              Enter your credentials to access your employee dashboard.
            </p>
          </div>

          <form @submit.prevent="login">

            <div class="form-group">
              <label for="email">Email Address</label>

              <div class="input-wrapper">
                <span class="input-icon">✉</span>
                <input id="email" type="email" placeholder="name@example.com" v-model="loginData.email"
                  autocomplete="username" required :disabled="isLoading" />
              </div>
            </div>

            <div class="form-group">
              <label for="password">Password</label>

              <div class="input-wrapper">
                <span class="input-icon">⌑</span>
                <input id="password" type="password" placeholder="Enter your password" v-model="loginData.password"
                  autocomplete="current-password" required :disabled="isLoading" />
              </div>
            </div>
            <!-- Forgot Password Link -->
            <div class="forgot-password">
              <router-link to="/forgot-password">
                Forgot Password?
              </router-link>
            </div>

            <button type="submit" class="submit-btn" :disabled="isLoading">
              {{ isLoading ? "Signing in..." : "Sign In to Dashboard" }}
              <span v-if="!isLoading">→</span>
            </button>

          </form>

          <p v-if="message" class="message" :class="messageType" role="status" aria-live="polite">
            {{ message }}
          </p>

          <div class="form-divider">
            <span>NEW TO EMPLOYEEHUB?</span>
          </div>

          <p class="switch-link">
            Don't have an account?
            <router-link to="/register">Create an account</router-link>
          </p>

        </div>

        <p class="form-footer">
          Secure employee management platform
        </p>

      </section>

    </div>
  </div>
</template>

<style scoped>
* {
  box-sizing: border-box;
}

.auth-page {
  min-height: 100vh;
  padding: 35px;
  display: flex;
  justify-content: center;
  align-items: center;
  background:
    radial-gradient(circle at 10% 10%, #dbeafe 0, transparent 35%),
    radial-gradient(circle at 90% 90%, #e0e7ff 0, transparent 35%),
    #f1f5f9;
  font-family: Arial, sans-serif;
}

.auth-wrapper {
  width: 100%;
  max-width: 1100px;
  min-height: 650px;
  display: grid;
  grid-template-columns: 1fr 1fr;
  background: white;
  border-radius: 22px;
  overflow: hidden;
  box-shadow: 0 25px 70px rgba(30, 41, 59, 0.13);
}

/* Branding panel */
.welcome-panel {
  padding: 45px;
  display: flex;
  flex-direction: column;
  justify-content: space-between;
  color: white;
  background: linear-gradient(145deg, #1e40af, #2563eb 55%, #4f46e5);
  position: relative;
  overflow: hidden;
}

.welcome-panel::before,
.welcome-panel::after {
  content: "";
  position: absolute;
  border: 1px solid rgba(255, 255, 255, 0.13);
  border-radius: 50%;
  pointer-events: none;
}

.welcome-panel::before {
  width: 330px;
  height: 330px;
  right: -140px;
  top: -100px;
}

.welcome-panel::after {
  width: 420px;
  height: 420px;
  right: -180px;
  bottom: -210px;
}

.brand {
  display: flex;
  align-items: center;
  gap: 12px;
  font-size: 22px;
  font-weight: 700;
  position: relative;
  z-index: 1;
}

.brand-icon {
  width: 43px;
  height: 43px;
  display: grid;
  place-items: center;
  background: white;
  color: #2563eb;
  border-radius: 12px;
  font-size: 14px;
  font-weight: 800;
}

.brand-highlight {
  color: #bfdbfe;
}

.welcome-content {
  max-width: 420px;
  position: relative;
  z-index: 1;
}

.welcome-tag {
  display: inline-block;
  padding: 8px 12px;
  border-radius: 20px;
  background: rgba(255, 255, 255, 0.13);
  font-size: 10px;
  font-weight: 700;
  letter-spacing: 1.5px;
}

.welcome-content h1 {
  font-size: 40px;
  line-height: 1.2;
  margin: 25px 0 18px;
}

.welcome-content h1 span {
  display: block;
  color: #bfdbfe;
}

.welcome-content>p {
  color: #dbeafe;
  font-size: 15px;
  line-height: 1.8;
}

.feature-list {
  margin-top: 35px;
  display: grid;
  gap: 19px;
}

.feature {
  display: flex;
  align-items: center;
  gap: 12px;
  color: #eff6ff;
  font-size: 14px;
}

.feature-check {
  width: 23px;
  height: 23px;
  display: grid;
  place-items: center;
  background: rgba(255, 255, 255, 0.18);
  border-radius: 50%;
  font-weight: 700;
}

.welcome-footer {
  color: #bfdbfe;
  font-size: 12px;
  position: relative;
  z-index: 1;
}

/* Form panel */
.form-panel {
  padding: 45px 55px 25px;
  display: flex;
  flex-direction: column;
  justify-content: center;
}

.form-content {
  width: 100%;
  max-width: 390px;
  margin: auto;
}

.form-heading {
  margin-bottom: 35px;
}

.heading-icon {
  width: 48px;
  height: 48px;
  display: grid;
  place-items: center;
  background: #eff6ff;
  color: #2563eb;
  border-radius: 13px;
  font-size: 25px;
  margin-bottom: 22px;
}

.form-tag {
  color: #2563eb;
  font-size: 11px;
  font-weight: 700;
  letter-spacing: 1.5px;
}

.form-heading h2 {
  color: #172554;
  font-size: 29px;
  margin: 12px 0;
}

.form-heading p {
  color: #64748b;
  font-size: 14px;
  line-height: 1.7;
}

.form-group {
  margin-bottom: 23px;
}

.form-group label {
  display: block;
  margin-bottom: 9px;
  color: #334155;
  font-size: 14px;
  font-weight: 600;
}

.input-wrapper {
  display: flex;
  align-items: center;
  border: 1px solid #dbe2ea;
  border-radius: 9px;
  background: #f8fafc;
  transition: 0.2s ease;
}

.input-wrapper:focus-within {
  border-color: #2563eb;
  background: white;
  box-shadow: 0 0 0 4px rgba(37, 99, 235, 0.10);
}

.input-icon {
  padding-left: 15px;
  color: #94a3b8;
  font-size: 18px;
}

.input-wrapper input {
  width: 100%;
  padding: 15px 13px;
  border: none;
  outline: none;
  background: transparent;
  font-size: 14px;
  color: #1e293b;
}

.input-wrapper input:disabled {
  cursor: not-allowed;
}

.submit-btn {
  width: 100%;
  padding: 16px;
  margin-top: 7px;
  border: none;
  border-radius: 9px;
  background: linear-gradient(100deg, #2563eb, #4f46e5);
  color: white;
  font-size: 15px;
  font-weight: 700;
  cursor: pointer;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 12px;
  transition: 0.2s ease;
}

.submit-btn:hover:not(:disabled) {
  transform: translateY(-2px);
  box-shadow: 0 8px 20px rgba(37, 99, 235, 0.25);
}

.submit-btn:disabled {
  opacity: 0.65;
  cursor: not-allowed;
}

.message {
  margin-top: 18px;
  padding: 12px;
  border-radius: 8px;
  font-size: 13px;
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

.form-divider {
  display: flex;
  align-items: center;
  gap: 12px;
  margin: 35px 0 20px;
  color: #94a3b8;
  font-size: 10px;
  font-weight: 700;
  letter-spacing: 1px;
}

.form-divider::before,
.form-divider::after {
  content: "";
  height: 1px;
  flex: 1;
  background: #e2e8f0;
}

.switch-link {
  text-align: center;
  font-size: 13px;
  color: #64748b;
}

.switch-link a {
  color: #2563eb;
  font-weight: 700;
  text-decoration: none;
}

.switch-link a:hover {
  text-decoration: underline;
}

.form-footer {
  text-align: center;
  color: #94a3b8;
  font-size: 11px;
  margin-top: 25px;
}

.mobile-brand {
  display: none;
}

@media (max-width: 800px) {
  .auth-page {
    padding: 20px;
  }

  .auth-wrapper {
    max-width: 520px;
    grid-template-columns: 1fr;
    min-height: auto;
  }

  .welcome-panel {
    display: none;
  }

  .form-panel {
    padding: 35px 30px;
  }

  .mobile-brand {
    display: flex;
    align-items: center;
    justify-content: center;
    gap: 10px;
    margin-bottom: 35px;
    color: #172554;
    font-size: 21px;
    font-weight: 700;
  }

  .mobile-brand .brand-icon {
    background: #2563eb;
    color: white;
  }
}

@media (max-width: 480px) {
  .auth-page {
    padding: 12px;
  }

  .form-panel {
    padding: 30px 22px;
  }

  .form-heading h2 {
    font-size: 25px;
  }
  .forgot-password {
  text-align: right;
  margin: 8px 0 15px;
}

.forgot-password a {
  color: #007bff;
  text-decoration: none;
  font-size: 14px;
}

.forgot-password a:hover {
  text-decoration: underline;
}
}
</style>
