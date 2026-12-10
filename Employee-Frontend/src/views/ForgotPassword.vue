
<template>
  <div class="forgot-page">

    <!-- Left Branding Section -->
    <div class="branding-section">
      <div class="brand-content">

        <div class="brand-logo">
          <div class="logo-icon">
            <svg viewBox="0 0 24 24" fill="none"
              stroke="currentColor" stroke-width="2">
              <rect x="3" y="7" width="18" height="14" rx="2"/>
              <path d="M8 7V5a4 4 0 0 1 8 0v2"/>
              <path d="M12 12v4"/>
            </svg>
          </div>
          <span>Employee<span class="brand-highlight">Hub</span></span>
        </div>

        <div class="branding-text">
          <span class="eyebrow">ACCOUNT SECURITY</span>

          <h1>
            Secure your account.
            <span>Regain access.</span>
          </h1>

          <p>
            Forgot your password? No worries.
            We'll help you securely recover access
            to your employee account in just a few steps.
          </p>

          <div class="security-points">
            <div class="security-item">
              <div class="check-icon">✓</div>
              <span>Secure email verification</span>
            </div>

            <div class="security-item">
              <div class="check-icon">✓</div>
              <span>Simple password recovery</span>
            </div>

            <div class="security-item">
              <div class="check-icon">✓</div>
              <span>Protected account access</span>
            </div>
          </div>
        </div>

        <div class="branding-footer">
          © 2026 EmployeeHub. All rights reserved.
        </div>

      </div>
    </div>

    <!-- Right Form Section -->
    <div class="form-section">
      <div class="form-wrapper">

        <div class="mobile-logo">
          Employee<span>Hub</span>
        </div>

        <div class="form-icon">
          <svg viewBox="0 0 24 24" fill="none"
            stroke="currentColor" stroke-width="1.8">
            <rect x="3" y="5" width="18" height="14" rx="2"/>
            <path d="m3 7 9 6 9-6"/>
            <path d="M16 3v4"/>
          </svg>
        </div>

        <div class="form-heading">
          <h2>Forgot Password?</h2>
          <p>
            Don't worry! Enter your registered email address
            and we'll send you a verification code to reset
            your password.
          </p>
        </div>

        <form @submit.prevent="sendCode">

          <div class="input-group">
            <label for="email">Email Address</label>

            <div class="input-wrapper">
              <svg viewBox="0 0 24 24" fill="none"
                stroke="currentColor" stroke-width="1.8">
                <rect x="3" y="5" width="18" height="14" rx="2"/>
                <path d="m3 7 9 6 9-6"/>
              </svg>

              <input
                id="email"
                v-model="email"
                type="email"
                placeholder="Enter your registered email"
                autocomplete="email"
                required
              />
            </div>
          </div>

          <p v-if="errorMessage" class="error-message">
            {{ errorMessage }}
          </p>

          <button
            type="submit"
            class="submit-button"
            :disabled="loading"
          >
            <span>
              {{ loading ? "Sending Code..." : "Send Verification Code" }}
            </span>

            <svg v-if="!loading" viewBox="0 0 24 24"
              fill="none" stroke="currentColor"
              stroke-width="2">
              <path d="M5 12h14"/>
              <path d="m12 5 7 7-7 7"/>
            </svg>

            <span v-else class="spinner"></span>
          </button>

        </form>

        <div class="back-link">
          <router-link to="/login">
            <svg viewBox="0 0 24 24" fill="none"
              stroke="currentColor" stroke-width="2">
              <path d="m15 18-6-6 6-6"/>
            </svg>
            Back to Login
          </router-link>
        </div>

        <div class="help-text">
          <svg viewBox="0 0 24 24" fill="none"
            stroke="currentColor" stroke-width="1.8">
            <circle cx="12" cy="12" r="9"/>
            <path d="M9.5 9a2.5 2.5 0 0 1 5 0c0 2-2.5 2-2.5 4"/>
            <path d="M12 17h.01"/>
          </svg>

          <span>
            Need help? Contact your system administrator.
          </span>
        </div>

      </div>
    </div>

  </div>
</template>

<script setup>
import { ref } from "vue";
import { useRouter } from "vue-router";
import api from "../services/api";

const router = useRouter();

const email = ref("");
const loading = ref(false);
const errorMessage = ref("");

const sendCode = async () => {
  loading.value = true;
  errorMessage.value = "";

  try {
    await api.post("/api/Password/forgot-password", {
      email: email.value
    });

    router.push({
      path: "/verify-code",
      query: { email: email.value }
    });

  } catch (error) {
    errorMessage.value =
      error.response?.data?.message ||
      "Unable to send verification code. Please try again.";
  } finally {
    loading.value = false;
  }
};
</script>

<style scoped>
* {
  box-sizing: border-box;
}

.forgot-page {
  min-height: 100vh;
  display: grid;
  grid-template-columns: 1fr 1fr;
  background: #ffffff;
  font-family: Inter, "Segoe UI", Arial, sans-serif;
}

/* LEFT BRANDING SECTION */

.branding-section {
  background: linear-gradient(145deg, #102b52, #174a85);
  color: white;
  padding: 55px 65px;
  display: flex;
  position: relative;
  overflow: hidden;
}

.branding-section::before {
  content: "";
  position: absolute;
  width: 420px;
  height: 420px;
  border: 1px solid rgba(255,255,255,0.08);
  border-radius: 50%;
  right: -170px;
  top: -130px;
}

.branding-section::after {
  content: "";
  position: absolute;
  width: 300px;
  height: 300px;
  border: 1px solid rgba(255,255,255,0.08);
  border-radius: 50%;
  left: -150px;
  bottom: 30px;
}

.brand-content {
  width: 100%;
  display: flex;
  flex-direction: column;
  position: relative;
  z-index: 1;
}

.brand-logo {
  display: flex;
  align-items: center;
  gap: 12px;
  font-size: 23px;
  font-weight: 700;
  letter-spacing: -0.5px;
}

.logo-icon {
  width: 42px;
  height: 42px;
  background: rgba(255,255,255,0.15);
  border-radius: 12px;
  display: flex;
  align-items: center;
  justify-content: center;
}

.logo-icon svg {
  width: 23px;
  height: 23px;
}

.brand-highlight {
  color: #60a5fa;
}

.branding-text {
  margin: auto 0;
  max-width: 480px;
  padding: 65px 0;
}

.eyebrow {
  color: #93c5fd;
  font-size: 12px;
  font-weight: 700;
  letter-spacing: 2px;
}

.branding-text h1 {
  font-size: clamp(34px, 4vw, 49px);
  line-height: 1.2;
  margin: 22px 0;
  letter-spacing: -1.5px;
}

.branding-text h1 span {
  display: block;
  color: #60a5fa;
}

.branding-text > p {
  color: #d0def0;
  font-size: 15px;
  line-height: 1.8;
  max-width: 420px;
}

.security-points {
  margin-top: 38px;
  display: flex;
  flex-direction: column;
  gap: 19px;
}

.security-item {
  display: flex;
  align-items: center;
  gap: 12px;
  color: #e2eaf5;
  font-size: 14px;
}

.check-icon {
  width: 23px;
  height: 23px;
  background: rgba(96,165,250,0.2);
  color: #93c5fd;
  border-radius: 50%;
  display: flex;
  justify-content: center;
  align-items: center;
  font-size: 13px;
}

.branding-footer {
  color: #9bb1cd;
  font-size: 12px;
}

/* RIGHT FORM SECTION */

.form-section {
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 50px 30px;
}

.form-wrapper {
  width: 100%;
  max-width: 420px;
}

.mobile-logo {
  display: none;
}

.form-icon {
  width: 58px;
  height: 58px;
  background: #eff6ff;
  color: #2563eb;
  border-radius: 16px;
  display: flex;
  justify-content: center;
  align-items: center;
  margin-bottom: 27px;
}

.form-icon svg {
  width: 29px;
  height: 29px;
}

.form-heading h2 {
  font-size: 30px;
  color: #172b4d;
  margin: 0 0 12px;
  letter-spacing: -0.7px;
}

.form-heading p {
  color: #64748b;
  font-size: 14px;
  line-height: 1.8;
  margin-bottom: 35px;
}

/* INPUT */

.input-group {
  margin-bottom: 23px;
}

.input-group label {
  display: block;
  color: #334155;
  font-size: 13px;
  font-weight: 600;
  margin-bottom: 9px;
}

.input-wrapper {
  height: 52px;
  display: flex;
  align-items: center;
  border: 1px solid #dbe3ed;
  border-radius: 9px;
  padding: 0 15px;
  gap: 12px;
  transition: 0.2s;
}

.input-wrapper:focus-within {
  border-color: #3b82f6;
  box-shadow: 0 0 0 3px rgba(59,130,246,0.1);
}

.input-wrapper svg {
  width: 19px;
  height: 19px;
  color: #94a3b8;
  flex-shrink: 0;
}

.input-wrapper input {
  width: 100%;
  height: 100%;
  border: none;
  outline: none;
  font-size: 13px;
  color: #1e293b;
  background: transparent;
}

.input-wrapper input::placeholder {
  color: #a0acbb;
}

/* BUTTON */

.submit-button {
  width: 100%;
  height: 52px;
  background: #2563eb;
  color: white;
  border: none;
  border-radius: 9px;
  font-size: 14px;
  font-weight: 600;
  cursor: pointer;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 12px;
  transition: 0.2s;
}

.submit-button:hover:not(:disabled) {
  background: #1d4ed8;
  transform: translateY(-1px);
  box-shadow: 0 5px 15px rgba(37,99,235,0.2);
}

.submit-button:disabled {
  opacity: 0.7;
  cursor: not-allowed;
}

.submit-button svg {
  width: 18px;
  height: 18px;
}

.spinner {
  width: 17px;
  height: 17px;
  border: 2px solid rgba(255,255,255,0.4);
  border-top-color: white;
  border-radius: 50%;
  animation: spin 0.7s linear infinite;
}

@keyframes spin {
  to {
    transform: rotate(360deg);
  }
}

/* LINKS AND MESSAGES */

.back-link {
  text-align: center;
  margin-top: 28px;
}

.back-link a {
  color: #2563eb;
  text-decoration: none;
  font-size: 13px;
  font-weight: 600;
  display: inline-flex;
  align-items: center;
  gap: 7px;
}

.back-link a:hover {
  color: #1d4ed8;
}

.back-link svg {
  width: 16px;
  height: 16px;
}

.error-message {
  color: #dc2626;
  background: #fef2f2;
  border: 1px solid #fecaca;
  padding: 11px;
  border-radius: 7px;
  font-size: 13px;
  margin-bottom: 16px;
}

.help-text {
  margin-top: 55px;
  padding-top: 22px;
  border-top: 1px solid #e9eef5;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 9px;
  color: #94a3b8;
  font-size: 12px;
}

.help-text svg {
  width: 17px;
  height: 17px;
  flex-shrink: 0;
}

/* RESPONSIVE DESIGN */

@media (max-width: 900px) {
  .branding-section {
    padding: 40px;
  }

  .form-section {
    padding: 35px 25px;
  }

  .branding-text h1 {
    font-size: 36px;
  }
}

@media (max-width: 650px) {
  .forgot-page {
    grid-template-columns: 1fr;
  }

  .branding-section {
    display: none;
  }

  .form-section {
    min-height: 100vh;
    padding: 35px 22px;
  }

  .form-wrapper {
    max-width: 430px;
  }

  .mobile-logo {
    display: block;
    font-size: 22px;
    font-weight: 700;
    color: #172b4d;
    margin-bottom: 55px;
  }

  .mobile-logo span {
    color: #2563eb;
  }

  .form-heading h2 {
    font-size: 27px;
  }

  .help-text {
    margin-top: 45px;
  }
}
</style>
