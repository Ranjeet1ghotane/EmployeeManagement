
<template>
  <div class="reset-page">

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
            Create a new password.
            <span>Stay protected.</span>
          </h1>

          <p>
            You're almost there! Choose a strong new password
            to secure your employee account and continue
            using EmployeeHub.
          </p>

          <div class="security-points">
            <div class="security-item">
              <div class="check-icon">✓</div>
              <span>Use a strong password</span>
            </div>

            <div class="security-item">
              <div class="check-icon">✓</div>
              <span>Keep your account secure</span>
            </div>

            <div class="security-item">
              <div class="check-icon">✓</div>
              <span>Protect your personal information</span>
            </div>
          </div>
        </div>

        <div class="branding-footer">
          © 2026 EmployeeHub. All rights reserved.
        </div>

      </div>
    </div>

    <!-- Right Reset Password Section -->
    <div class="form-section">
      <div class="form-wrapper">

        <div class="mobile-logo">
          Employee<span>Hub</span>
        </div>

        <!-- Icon -->
        <div class="form-icon">
          <svg viewBox="0 0 24 24" fill="none"
            stroke="currentColor" stroke-width="1.8">
            <rect x="4" y="10" width="16" height="11" rx="2"/>
            <path d="M8 10V7a4 4 0 0 1 8 0v3"/>
            <path d="M12 14v3"/>
          </svg>
        </div>

        <div class="form-heading">
          <h2>Reset Password</h2>
          <p>
            Create a new password for your account.
            Make sure it is strong and easy for you to remember.
          </p>
        </div>

        <!-- Success Message -->
        <div v-if="isSuccess" class="success-container">
          <div class="success-icon">✓</div>

          <h3>Password Reset Successful!</h3>

          <p>
            Your password has been updated successfully.
            You can now log in using your new password.
          </p>

          <button class="submit-button" @click="router.push('/login')">
            Go to Login
          </button>
        </div>

        <!-- Reset Form -->
        <form v-else @submit.prevent="resetPassword">

          <!-- New Password -->
          <div class="input-group">
            <label for="newPassword">New Password</label>

            <div class="input-wrapper">
              <svg viewBox="0 0 24 24" fill="none"
                stroke="currentColor" stroke-width="1.8">
                <rect x="4" y="10" width="16" height="11" rx="2"/>
                <path d="M8 10V7a4 4 0 0 1 8 0v3"/>
              </svg>

              <input
                id="newPassword"
                v-model="newPassword"
                :type="showNewPassword ? 'text' : 'password'"
                placeholder="Enter new password"
                autocomplete="new-password"
                required
                minlength="8"
                pattern="(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z0-9]).{8,}"
                title="Password must contain at least 8 characters, uppercase, lowercase, a number and a special character."
              />

              <button
                type="button"
                class="toggle-password"
                @click="showNewPassword = !showNewPassword"
                :aria-label="showNewPassword ? 'Hide password' : 'Show password'"
              >
                {{ showNewPassword ? "Hide" : "Show" }}
              </button>
            </div>
          </div>

          <!-- Confirm Password -->
          <div class="input-group">
            <label for="confirmPassword">Confirm Password</label>

            <div class="input-wrapper">
              <svg viewBox="0 0 24 24" fill="none"
                stroke="currentColor" stroke-width="1.8">
                <rect x="4" y="10" width="16" height="11" rx="2"/>
                <path d="M8 10V7a4 4 0 0 1 8 0v3"/>
                <path d="m9 15 2 2 4-4"/>
              </svg>

              <input
                id="confirmPassword"
                v-model="confirmPassword"
                :type="showConfirmPassword ? 'text' : 'password'"
                placeholder="Confirm new password"
                autocomplete="new-password"
                required
                minlength="8"
              />

              <button
                type="button"
                class="toggle-password"
                @click="showConfirmPassword = !showConfirmPassword"
                :aria-label="showConfirmPassword ? 'Hide password' : 'Show password'"
              >
                {{ showConfirmPassword ? "Hide" : "Show" }}
              </button>
            </div>
          </div>

          <!-- Password Requirements -->
          <div class="password-info">
            <p>Password requirements:</p>

            <ul>
              <li>At least 8 characters</li>
              <li>One uppercase and one lowercase letter</li>
              <li>At least one number</li>
              <li>At least one special character</li>
            </ul>
          </div>

          <!-- Error Message -->
          <p v-if="errorMessage" class="error-message">
            {{ errorMessage }}
          </p>

          <!-- Submit Button -->
          <button
            type="submit"
            class="submit-button"
            :disabled="loading"
          >
            <span>
              {{ loading ? "Resetting Password..." : "Reset Password" }}
            </span>

            <svg v-if="!loading" viewBox="0 0 24 24"
              fill="none" stroke="currentColor" stroke-width="2">
              <path d="M5 12h14"/>
              <path d="m12 5 7 7-7 7"/>
            </svg>

            <span v-else class="spinner"></span>
          </button>

        </form>

        <div v-if="!isSuccess" class="back-link">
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
import { useRoute, useRouter } from "vue-router";
import api from "../services/api";

const route = useRoute();
const router = useRouter();

// Get email and verification code from previous page
const email = route.query.email;
const code = route.query.code;

// Form values
const newPassword = ref("");
const confirmPassword = ref("");

// UI states
const loading = ref(false);
const errorMessage = ref("");
const isSuccess = ref(false);

const showNewPassword = ref(false);
const showConfirmPassword = ref(false);

// Reset password
const resetPassword = async () => {
  errorMessage.value = "";

  if (!email || !code) {
    errorMessage.value =
      "Password reset session is invalid. Please start again.";
    return;
  }

  if (newPassword.value !== confirmPassword.value) {
    errorMessage.value = "Passwords do not match.";
    return;
  }

  loading.value = true;

  try {
    const response = await api.post(
      "/api/Password/reset-password",
      {
        email,
        code,
        newPassword: newPassword.value
      }
    );

    isSuccess.value = true;

    // Clear password fields
    newPassword.value = "";
    confirmPassword.value = "";

  } catch (error) {
    errorMessage.value =
      error.response?.data?.message ||
      "Unable to reset password. Please try again.";
  } finally {
    loading.value = false;
  }
};
</script>

<style scoped>
* {
  box-sizing: border-box;
}

.reset-page {
  min-height: 100vh;
  display: grid;
  grid-template-columns: 1fr 1fr;
  background: #ffffff;
  font-family: Inter, "Segoe UI", Arial, sans-serif;
}

/* LEFT BRANDING */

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

/* RIGHT FORM */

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

.form-heading p {
  color: #64748b;
  font-size: 14px;
  line-height: 1.8;
  margin-bottom: 28px;
}

/* INPUT FIELDS */

.input-group {
  margin-bottom: 20px;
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
  padding: 0 13px;
  gap: 10px;
  transition: 0.2s;
}

.input-wrapper:focus-within {
  border-color: #3b82f6;
  box-shadow: 0 0 0 3px rgba(59,130,246,0.1);
}

.input-wrapper > svg {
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
  min-width: 0;
}

.input-wrapper input::placeholder {
  color: #a0acbb;
}

.toggle-password {
  border: none;
  background: transparent;
  color: #2563eb;
  font-size: 12px;
  font-weight: 600;
  cursor: pointer;
}

/* PASSWORD REQUIREMENTS */

.password-info {
  background: #f8fafc;
  border: 1px solid #e2e8f0;
  border-radius: 8px;
  padding: 13px 16px;
  margin: 5px 0 20px;
}

.password-info p {
  font-size: 12px;
  font-weight: 600;
  color: #334155;
  margin: 0 0 8px;
}

.password-info ul {
  margin: 0;
  padding-left: 18px;
}

.password-info li {
  color: #64748b;
  font-size: 11px;
  line-height: 1.8;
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

/* ERROR */

.error-message {
  color: #dc2626;
  background: #fef2f2;
  border: 1px solid #fecaca;
  padding: 11px;
  border-radius: 7px;
  font-size: 13px;
  margin-bottom: 16px;
}

/* SUCCESS */

.success-container {
  text-align: center;
}

.success-icon {
  width: 65px;
  height: 65px;
  background: #dcfce7;
  color: #16a34a;
  border-radius: 50%;
  display: flex;
  justify-content: center;
  align-items: center;
  font-size: 32px;
  margin: 0 auto 20px;
}

.success-container h3 {
  color: #172b4d;
  font-size: 21px;
}

.success-container p {
  color: #64748b;
  font-size: 14px;
  line-height: 1.7;
  margin-bottom: 25px;
}

/* LINKS */

.back-link {
  text-align: center;
  margin-top: 25px;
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
  .reset-page {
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
}
</style>
