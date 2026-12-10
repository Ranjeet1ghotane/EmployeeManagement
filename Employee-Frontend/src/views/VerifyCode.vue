
<template>
  <div class="verify-page">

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
          <span class="eyebrow">ACCOUNT VERIFICATION</span>

          <h1>
            One more step.
            <span>Verify your identity.</span>
          </h1>

          <p>
            We've sent a verification code to your registered
            email address. Enter the code to securely continue
            resetting your account password.
          </p>

          <div class="security-points">
            <div class="security-item">
              <div class="check-icon">✓</div>
              <span>Secure email verification</span>
            </div>

            <div class="security-item">
              <div class="check-icon">✓</div>
              <span>Six-digit verification code</span>
            </div>

            <div class="security-item">
              <div class="check-icon">✓</div>
              <span>Protected password recovery</span>
            </div>
          </div>
        </div>

        <div class="branding-footer">
          © 2026 EmployeeHub. All rights reserved.
        </div>

      </div>
    </div>

    <!-- Right Verification Section -->
    <div class="form-section">
      <div class="form-wrapper">

        <div class="mobile-logo">
          Employee<span>Hub</span>
        </div>

        <!-- Verification Icon -->
        <div class="form-icon">
          <svg viewBox="0 0 24 24" fill="none"
            stroke="currentColor" stroke-width="1.8">
            <rect x="3" y="5" width="18" height="14" rx="2"/>
            <path d="m3 7 9 6 9-6"/>
            <path d="m15 16 2 2 4-4"/>
          </svg>
        </div>

        <div class="form-heading">
          <h2>Verify Your Email</h2>

          <p>
            We've sent a six-digit verification code to your
            registered email address. Please enter it below.
          </p>

          <div class="email-info">
            <svg viewBox="0 0 24 24" fill="none"
              stroke="currentColor" stroke-width="1.8">
              <rect x="3" y="5" width="18" height="14" rx="2"/>
              <path d="m3 7 9 6 9-6"/>
            </svg>

            <span>{{ email || "Your registered email" }}</span>
          </div>
        </div>

        <!-- Verification Form -->
        <form @submit.prevent="verifyCode">

          <div class="input-group">
            <label for="verificationCode">
              Verification Code
            </label>

            <input
              id="verificationCode"
              v-model="code"
              type="text"
              maxlength="6"
              inputmode="numeric"
              autocomplete="one-time-code"
              placeholder="000000"
              pattern="[0-9]{6}"
              title="Please enter a valid six-digit code."
              class="code-input"
              required
            />

            <p class="input-hint">
              Enter the six-digit code sent to your email.
            </p>
          </div>

          <!-- Error Message -->
          <p v-if="errorMessage" class="error-message">
            {{ errorMessage }}
          </p>

          <!-- Success Message -->
          <p v-if="successMessage" class="success-message">
            {{ successMessage }}
          </p>

          <!-- Verify Button -->
          <button
            type="submit"
            class="submit-button"
            :disabled="loading || code.length !== 6"
          >
            <span>
              {{ loading ? "Verifying..." : "Verify Code" }}
            </span>

            <svg v-if="!loading" viewBox="0 0 24 24"
              fill="none" stroke="currentColor" stroke-width="2">
              <path d="M5 12h14"/>
              <path d="m12 5 7 7-7 7"/>
            </svg>

            <span v-else class="spinner"></span>
          </button>

        </form>

        <!-- Resend Code -->
        <div class="resend-section">
          <p>Didn't receive the verification code?</p>

          <button
            type="button"
            class="resend-button"
            @click="resendCode"
            :disabled="loading || resendLoading"
          >
            {{ resendLoading ? "Sending..." : "Resend Code" }}
          </button>
        </div>

        <!-- Back to Login -->
        <div class="back-link">
          <router-link to="/login">
            <svg viewBox="0 0 24 24" fill="none"
              stroke="currentColor" stroke-width="2">
              <path d="m15 18-6-6 6-6"/>
            </svg>
            Back to Login
          </router-link>
        </div>

        <!-- Help -->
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
import { useRoute, useRouter } from "vue-router";
import api from "../services/api";

const route = useRoute();
const router = useRouter();

// Get email from ForgotPassword page
const email = route.query.email;

// Form value
const code = ref("");

// UI states
const loading = ref(false);
const resendLoading = ref(false);

const errorMessage = ref("");
const successMessage = ref("");

// Step 1: Verify verification code
const verifyCode = async () => {
  errorMessage.value = "";
  successMessage.value = "";

  if (!email) {
    errorMessage.value =
      "Email address is missing. Please start again.";
    return;
  }

  if (!/^\d{6}$/.test(code.value)) {
    errorMessage.value =
      "Please enter a valid six-digit verification code.";
    return;
  }

  loading.value = true;

  try {
    await api.post("/api/Password/verify-code", {
      email,
      code: code.value
    });

    // Navigate to Reset Password page
    router.push({
      path: "/reset-password",
      query: {
        email,
        code: code.value
      }
    });

  } catch (error) {
    errorMessage.value =
      error.response?.data?.message ||
      "Invalid or expired verification code.";
  } finally {
    loading.value = false;
  }
};

// Step 2: Resend verification code
const resendCode = async () => {
  errorMessage.value = "";
  successMessage.value = "";

  if (!email) {
    errorMessage.value =
      "Email address is missing. Please start again.";
    return;
  }

  resendLoading.value = true;
  code.value = "";

  try {
    const response = await api.post(
      "/api/Password/forgot-password",
      { email }
    );

    successMessage.value =
      response.data.message ||
      "If an account exists with this email, a new verification code has been sent.";

  } catch (error) {
    errorMessage.value =
      error.response?.data?.message ||
      "Unable to resend verification code.";
  } finally {
    resendLoading.value = false;
  }
};
</script>

<style scoped>
* {
  box-sizing: border-box;
}

.verify-page {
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
}

.logo-icon {
  width: 42px;
  height: 42px;
  background: rgba(255,255,255,0.15);
  border-radius: 12px;
  display: flex;
  justify-content: center;
  align-items: center;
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
  padding: 45px 30px;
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
  margin-bottom: 25px;
}

.form-icon svg {
  width: 29px;
  height: 29px;
}

.form-heading h2 {
  font-size: 30px;
  color: #172b4d;
  margin: 0 0 12px;
}

.form-heading > p {
  color: #64748b;
  font-size: 14px;
  line-height: 1.8;
  margin-bottom: 18px;
}

/* EMAIL INFO */

.email-info {
  display: flex;
  align-items: center;
  gap: 9px;
  background: #eff6ff;
  border-radius: 8px;
  padding: 12px;
  margin-bottom: 28px;
  color: #1d4ed8;
  font-size: 13px;
  font-weight: 600;
  overflow-wrap: anywhere;
}

.email-info svg {
  width: 18px;
  height: 18px;
  flex-shrink: 0;
}

/* CODE INPUT */

.input-group {
  margin-bottom: 22px;
}

.input-group label {
  display: block;
  color: #334155;
  font-size: 13px;
  font-weight: 600;
  margin-bottom: 11px;
}

.code-input {
  width: 100%;
  height: 65px;
  border: 1px solid #dbe3ed;
  border-radius: 10px;
  outline: none;
  background: #f8fafc;
  text-align: center;
  font-size: 27px;
  font-weight: 700;
  letter-spacing: 13px;
  padding-left: 13px;
  color: #172b4d;
  transition: 0.2s;
}

.code-input:focus {
  border-color: #3b82f6;
  background: white;
  box-shadow: 0 0 0 3px rgba(59,130,246,0.1);
}

.code-input::placeholder {
  color: #cbd5e1;
}

.input-hint {
  color: #94a3b8;
  font-size: 11px;
  margin-top: 9px;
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
  opacity: 0.65;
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

/* RESEND SECTION */

.resend-section {
  text-align: center;
  margin-top: 27px;
}

.resend-section p {
  color: #64748b;
  font-size: 13px;
  margin-bottom: 7px;
}

.resend-button {
  border: none;
  background: transparent;
  color: #2563eb;
  font-size: 13px;
  font-weight: 700;
  cursor: pointer;
}

.resend-button:hover:not(:disabled) {
  color: #1d4ed8;
  text-decoration: underline;
}

.resend-button:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

/* MESSAGES */

.error-message {
  color: #dc2626;
  background: #fef2f2;
  border: 1px solid #fecaca;
  padding: 11px;
  border-radius: 7px;
  font-size: 13px;
  margin-bottom: 16px;
}

.success-message {
  color: #15803d;
  background: #f0fdf4;
  border: 1px solid #bbf7d0;
  padding: 11px;
  border-radius: 7px;
  font-size: 13px;
  margin-bottom: 16px;
}

/* LINKS */

.back-link {
  text-align: center;
  margin-top: 27px;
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

.help-text {
  margin-top: 38px;
  padding-top: 20px;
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

/* RESPONSIVE */

@media (max-width: 900px) {
  .branding-section {
    padding: 40px;
  }

  .branding-text h1 {
    font-size: 36px;
  }
}

@media (max-width: 650px) {
  .verify-page {
    grid-template-columns: 1fr;
  }

  .branding-section {
    display: none;
  }

  .form-section {
    min-height: 100vh;
    padding: 35px 22px;
  }

  .mobile-logo {
    display: block;
    font-size: 22px;
    font-weight: 700;
    color: #172b4d;
    margin-bottom: 40px;
  }

  .mobile-logo span {
    color: #2563eb;
  }

  .form-heading h2 {
    font-size: 27px;
  }

  .code-input {
    font-size: 24px;
    letter-spacing: 10px;
  }
}
</style>
