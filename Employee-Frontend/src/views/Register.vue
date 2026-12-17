<script setup>
import { ref } from "vue";
import { useRouter } from "vue-router";
import api from "../services/api";

const router = useRouter();

const registerData = ref({
  firstName: "",
  lastName: "",
  email: "",
  password: "",
  phoneNumber: "",
  department: ""
});

//for registration
const message = ref("");
const messageType = ref("");
const isLoading = ref(false);

//For validating mail befor register
const isSendingCode = ref(false);
const isVerifyingCode = ref(false);
const verificationCode = ref("");
const verificationToken = ref("");
const isEmailVerified = ref(false);
const codeSent = ref(false);
const verifiedEmail = ref("");

//sendVerificationCode function for sending verification code to mail
const sendVerificationCode = async () => {
  message.value = "";
  messageType.value = "";

  const email = registerData.value.email.trim();

  if (!email) {
    message.value = "Please enter your email address.";
    messageType.value = "error";
    return;
  }

  isSendingCode.value = true;

  try {
    await api.post(
      "/api/auth/send-verification-code",
      { email }
    );

    codeSent.value = true;

    message.value = "Verification code sent to your email.";
    messageType.value = "success";

  } catch (error) {
    console.error("Send Verification Code Error:", error);

    message.value =
      error.response?.data?.message ||
      "Unable to send verification code.";

    messageType.value = "error";

  } finally {
    isSendingCode.value = false;
  }
};

//Verify email function 
const verifyEmail = async () => {
  message.value = "";
  messageType.value = "";

  const email = registerData.value.email.trim();
  const code = verificationCode.value.trim();

  if (!code) {
    message.value = "Please enter the verification code.";
    messageType.value = "error";
    return;
  }

  isVerifyingCode.value = true;

  try {
    const response = await api.post(
      "/api/auth/verify-email",
      {
        email,
        code
      }
    );

    verificationToken.value =
      response.data.verificationToken;

    verifiedEmail.value = email;
    isEmailVerified.value = true;

    message.value = "Email verified successfully!";
    messageType.value = "success";

  } catch (error) {
    console.error("Email Verification Error:", error);

    message.value =
      error.response?.data?.message ||
      "Invalid or expired verification code.";

    messageType.value = "error";

  } finally {
    isVerifyingCode.value = false;
  }
};

//whenever the email changes, its previous verification is cleared.
const resetEmailVerification = () => {
  isEmailVerified.value = false;
  verificationToken.value = "";
  verificationCode.value = "";
  verifiedEmail.value = "";
  codeSent.value = false;
};

//Register function for registering user
const register = async () => {
  message.value = "";
  messageType.value = "";

  if (isLoading.value) return;

  const firstName = registerData.value.firstName.trim();
  const lastName = registerData.value.lastName.trim();
  const email = registerData.value.email.trim();
  const password = registerData.value.password;
  const phoneNumber = registerData.value.phoneNumber.trim();
  const department = registerData.value.department.trim();


  if (
    !firstName ||
    !lastName ||
    !email ||
    !password ||
    !phoneNumber ||
    !department
  ) {
    message.value = "Please fill in all fields.";
    messageType.value = "error";
    return;
  }

  if (password.length < 8) {
    message.value = "Password must contain at least 8 characters.";
    messageType.value = "error";
    return;
  }

  if (
    !isEmailVerified.value ||
    verifiedEmail.value !== email
  ) {
    message.value = "Please verify your email before registering.";
    messageType.value = "error";
    return;
  }

  isLoading.value = true;

  try {
    const payload = {
      firstName,
      lastName,
      email,
      password,
      phoneNumber,
      department,
      verificationToken: verificationToken.value
    };

    const response = await api.post(
      "/api/auth/register",
      payload
    );

    message.value =
      response.data?.message || "Registration successful!";

    messageType.value = "success";

    registerData.value = {
      firstName: "",
      lastName: "",
      email: "",
      password: "",
      phoneNumber: "",
      department: ""
    };

    //After successful registration, also reset the verification variables:
    resetEmailVerification();

    await new Promise(resolve => setTimeout(resolve, 1000));

    await router.push("/login");

  } catch (error) {
    console.error("Registration Error:", error);

    const data = error.response?.data;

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
  <div class="auth-page">

    <div class="auth-wrapper">

      <!-- Left Branding Section -->
      <section class="welcome-panel">

        <div class="brand">
          <div class="brand-icon">EM</div>
          <span>Employee<span class="brand-highlight">Hub</span></span>
        </div>

        <div class="welcome-content">
          <span class="welcome-tag">JOIN OUR WORKSPACE</span>

          <h1>
            Build your team.
            <span>Manage it smarter.</span>
          </h1>

          <p>
            Create your account and experience a simple,
            organized way to manage your employee information.
          </p>

          <div class="feature-list">
            <div class="feature">
              <span class="feature-check">✓</span>
              <span>Easy account registration</span>
            </div>

            <div class="feature">
              <span class="feature-check">✓</span>
              <span>Organized employee records</span>
            </div>

            <div class="feature">
              <span class="feature-check">✓</span>
              <span>Manage your workforce efficiently</span>
            </div>
          </div>
        </div>

        <div class="welcome-footer">
          © 2026 EmployeeHub. All rights reserved.
        </div>

      </section>

      <!-- Right Registration Section -->
      <section class="form-panel">

        <div class="mobile-brand">
          <div class="brand-icon">EM</div>
          <span>Employee<span class="brand-highlight">Hub</span></span>
        </div>

        <div class="form-content">

          <div class="form-heading">
            <div class="heading-icon">✦</div>
            <span class="form-tag">GET STARTED</span>

            <h2>Create your account</h2>

            <p>
              Fill in your details to get started with EmployeeHub.
            </p>
          </div>

          <form @submit.prevent="register">

            <div class="name-row">

              <div class="form-group">
                <label for="firstName">First Name</label>

                <div class="input-wrapper">
                  <input id="firstName" type="text" placeholder="First name" v-model="registerData.firstName"
                    autocomplete="given-name" required :disabled="isLoading" />
                </div>
              </div>

              <div class="form-group">
                <label for="lastName">Last Name</label>

                <div class="input-wrapper">
                  <input id="lastName" type="text" placeholder="Last name" v-model="registerData.lastName"
                    autocomplete="family-name" required :disabled="isLoading" />
                </div>
              </div>

            </div>

            <!-- Allows users to enter their email address and request a verification code.
            Displays the verification status and prevents email changes during verification. -->
            <div class="form-group">
              <label for="email">Email Address</label>

              <div class="input-wrapper">
                <span class="input-icon">✉</span>

                <input id="email" type="email" placeholder="name@example.com" v-model="registerData.email"
                  @input="resetEmailVerification" autocomplete="email" required
                  :disabled="isLoading || isSendingCode || isVerifyingCode" />

                <span v-if="isEmailVerified" class="verified-label">
                  ✓ Verified
                </span>
              </div>

              <button type="button" class="verify-btn" @click="sendVerificationCode"
                :disabled="isSendingCode || isVerifyingCode || isEmailVerified">
                {{
                  isSendingCode
                    ? "Sending..."
                    : codeSent
                      ? "Code Sent"
                      : "Verify Email"
                }}
              </button>
            </div>

            <!-- Displays the 6-digit email verification code input after the code is sent.
              Allows users to submit the code for verification and handles the verification loading state. -->
            <div v-if="codeSent && !isEmailVerified" class="form-group">

              <label for="verificationCode">
                Email Verification Code
              </label>

              <div class="input-wrapper">
                <input id="verificationCode" type="text" placeholder="Enter 6-digit code" v-model="verificationCode"
                  maxlength="6" inputmode="numeric" autocomplete="one-time-code" />
              </div>

              <button type="button" class="verify-btn" @click="verifyEmail"
                :disabled="isVerifyingCode || !verificationCode.trim()">
                {{
                  isVerifyingCode
                    ? "Verifying..."
                : "Verify Code"
                }}
              </button>

            </div>

            <!-- Phone Number -->
            <div class="form-group">
              <label for="phoneNumber">Phone Number</label>

              <div class="input-wrapper">
                <input id="phoneNumber" type="tel" placeholder="Enter phone number" v-model="registerData.phoneNumber"
                  autocomplete="tel" required :disabled="isLoading" />
              </div>
            </div>

            <!-- Department -->
            <div class="form-group">
              <label for="department">Department</label>

              <div class="input-wrapper">
                <input id="department" type="text" placeholder="Enter department" v-model="registerData.department"
                  required :disabled="isLoading" />
              </div>
            </div>

            <div class="form-group">
              <label for="password">Password</label>

              <div class="input-wrapper">
                <span class="input-icon">⌑</span>
                <input id="password" type="password" placeholder="Create a password" v-model="registerData.password"
                  autocomplete="new-password" minlength="8" required :disabled="isLoading" />
              </div>

              <small>
                Minimum 8 characters, including uppercase,
                lowercase, number and special character.
              </small>
            </div>

            <button type="submit" class="submit-btn" :disabled="isLoading">
              {{ isLoading ? "Creating Account..." : "Create Account" }}
              <span v-if="!isLoading">→</span>
            </button>

          </form>

          <p v-if="message" class="message" :class="messageType" role="status" aria-live="polite">
            {{ message }}
          </p>

          <div class="form-divider">
            <span>ALREADY REGISTERED?</span>
          </div>

          <p class="switch-link">
            Already have an account?
            <router-link to="/login">Sign in</router-link>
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
  padding: 30px;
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
  min-height: 680px;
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

/* Registration form */
.form-panel {
  padding: 35px 55px 22px;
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
  margin-bottom: 25px;
}

.heading-icon {
  width: 45px;
  height: 45px;
  display: grid;
  place-items: center;
  background: #eff6ff;
  color: #2563eb;
  border-radius: 13px;
  font-size: 23px;
  margin-bottom: 17px;
}

.form-tag {
  color: #2563eb;
  font-size: 11px;
  font-weight: 700;
  letter-spacing: 1.5px;
}

.form-heading h2 {
  color: #172554;
  font-size: 28px;
  margin: 10px 0;
}

.form-heading p {
  color: #64748b;
  font-size: 14px;
  line-height: 1.7;
}

.name-row {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 15px;
}

.form-group {
  margin-bottom: 19px;
  min-width: 0;
}

.form-group label {
  display: block;
  margin-bottom: 8px;
  color: #334155;
  font-size: 13px;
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
  padding-left: 13px;
  color: #94a3b8;
  font-size: 17px;
}

.input-wrapper input {
  width: 100%;
  min-width: 0;
  padding: 13px;
  border: none;
  outline: none;
  background: transparent;
  font-size: 13px;
  color: #1e293b;
}

.input-wrapper input:disabled {
  cursor: not-allowed;
}

.form-group small {
  display: block;
  margin-top: 7px;
  color: #94a3b8;
  font-size: 11px;
  line-height: 1.5;
}

.submit-btn {
  width: 100%;
  padding: 15px;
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
  margin-top: 15px;
  padding: 11px;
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
  margin: 25px 0 17px;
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
  margin-top: 20px;
}

.mobile-brand {
  display: none;
}

/* Styles the email verification button with hover and disabled states.
   Displays a green Verified label to indicate successful email verification. */
   .verify-btn {
  margin-top: 9px;
  padding: 10px 15px;
  border: 1px solid #2563eb;
  border-radius: 8px;
  background: white;
  color: #2563eb;
  font-size: 12px;
  font-weight: 700;
  cursor: pointer;
  transition: 0.2s ease;
}

.verify-btn:hover:not(:disabled) {
  background: #eff6ff;
}

.verify-btn:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

.verified-label {
  padding-right: 12px;
  color: #15803d;
  font-size: 11px;
  font-weight: 700;
  white-space: nowrap;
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
    padding: 30px;
  }

  .mobile-brand {
    display: flex;
    align-items: center;
    justify-content: center;
    gap: 10px;
    margin-bottom: 25px;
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
    padding: 25px 20px;
  }

  .name-row {
    grid-template-columns: 1fr;
    gap: 0;
  }

  .form-heading h2 {
    font-size: 25px;
  }
}
</style>
