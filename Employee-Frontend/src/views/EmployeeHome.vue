<script setup>
import { ref, onMounted } from 'vue'
import api from '../services/api'

const employee = ref(null)
const isLoading = ref(true)
const errorMessage = ref('')

const getMyProfile = async () => {
    try {
        const response = await api.get('/api/EmployeeProfile/my-profile')

        employee.value = response.data
    } catch (error) {
        console.error('Profile Error:', error)

        if (error.response?.status === 401) {
            errorMessage.value = 'Your session has expired. Please log in again.'
        } else if (error.response?.status === 403) {
            errorMessage.value = 'You are not authorized to view this profile.'
        } else if (error.response?.status === 404) {
            errorMessage.value = 'Employee profile not found.'
        } else {
            errorMessage.value = 'Unable to load your profile.'
        }
    } finally {
        isLoading.value = false
    }
}

onMounted(() => {
    getMyProfile()
})
</script>


<template>
    <div class="dashboard-container">

        <!-- Dashboard Header -->
        <header class="dashboard-header">
            <div>
                <p class="header-label">EMPLOYEE PORTAL</p>
                <h1>My Dashboard</h1>
                <p class="header-subtitle">
                    Welcome back! Here's your employee profile.
                </p>
            </div>

            <div class="header-badge">
                <span class="status-dot"></span>
                Employee
            </div>
        </header>

        <!-- Loading -->
        <div v-if="isLoading" class="state-card">
            <div class="loader"></div>
            <p>Loading your profile...</p>
        </div>

        <!-- Error -->
        <div v-else-if="errorMessage" class="error-card">
            <h3>Unable to load profile</h3>
            <p>{{ errorMessage }}</p>
        </div>

        <!-- Employee Profile -->
        <template v-else-if="employee">

            <section class="welcome-section">
                <div class="avatar">
                    {{ employee.firstName?.charAt(0) }}{{ employee.lastName?.charAt(0) }}
                </div>

                <div class="welcome-content">
                    <p class="welcome-label">WELCOME</p>
                    <h2>
                        {{ employee.firstName }} {{ employee.lastName }}
                    </h2>
                    <p>{{ employee.department }} Department</p>
                </div>
            </section>

            <section class="profile-section">
                <div class="section-heading">
                    <div>
                        <h2>Personal Information</h2>
                        <p>Your registered employee details</p>
                    </div>
                    <span class="profile-status">Active Profile</span>
                </div>

                <div class="profile-grid">

                    <div class="info-card">
                        <div class="info-icon email-icon">✉</div>
                        <div>
                            <p class="info-label">EMAIL ADDRESS</p>
                            <h3>{{ employee.email }}</h3>
                        </div>
                    </div>

                    <div class="info-card">
                        <div class="info-icon phone-icon">☎</div>
                        <div>
                            <p class="info-label">PHONE NUMBER</p>
                            <h3>{{ employee.phoneNumber }}</h3>
                        </div>
                    </div>

                    <div class="info-card">
                        <div class="info-icon department-icon">▣</div>
                        <div>
                            <p class="info-label">DEPARTMENT</p>
                            <h3>{{ employee.department }}</h3>
                        </div>
                    </div>


                    <div class="info-card">
                        <div class="info-icon salary-icon">₹</div>
                        <div>
                            <p class="info-label">SALARY</p>
                            <h3>₹{{ employee.salary?.toLocaleString('en-IN') }}</h3>
                        </div>
                    </div>

                </div>
            </section>

        </template>

    </div>
</template>

<style scoped>
.dashboard-container {
    min-height: 100vh;
    padding: 40px;
    background: #f4f7fb;
    font-family: 'Inter', 'Segoe UI', Arial, sans-serif;
    color: #1e293b;
}

/* Dashboard Header */
.dashboard-header {
    display: flex;
    justify-content: space-between;
    align-items: center;
    padding: 32px 36px;
    background: linear-gradient(120deg, #172554, #2563eb);
    border-radius: 16px;
    color: white;
    box-shadow: 0 8px 24px rgba(37, 99, 235, 0.15);
}

.header-label {
    font-size: 11px;
    letter-spacing: 2px;
    font-weight: 700;
    color: #bfdbfe;
    margin: 0 0 10px;
}

.dashboard-header h1 {
    font-size: 30px;
    margin: 0;
    font-weight: 700;
}
.salary-icon {
  background: #fef3c7;
  color: #d97706;
}

.header-subtitle {
    color: #dbeafe;
    margin: 9px 0 0;
    font-size: 14px;
}

.header-badge {
    display: flex;
    align-items: center;
    gap: 9px;
    background: rgba(255, 255, 255, 0.15);
    border: 1px solid rgba(255, 255, 255, 0.25);
    padding: 10px 17px;
    border-radius: 30px;
    font-size: 13px;
    font-weight: 600;
}

.status-dot {
    width: 8px;
    height: 8px;
    background: #4ade80;
    border-radius: 50%;
}

/* Welcome Section */
.welcome-section {
    display: flex;
    align-items: center;
    gap: 22px;
    background: white;
    padding: 28px;
    margin-top: 28px;
    border-radius: 14px;
    border: 1px solid #e2e8f0;
    box-shadow: 0 3px 12px rgba(15, 23, 42, 0.04);
}

.avatar {
    width: 76px;
    height: 76px;
    flex-shrink: 0;
    display: flex;
    align-items: center;
    justify-content: center;
    background: #dbeafe;
    color: #1d4ed8;
    border-radius: 50%;
    font-size: 25px;
    font-weight: 700;
}

.welcome-label {
    color: #64748b;
    font-size: 11px;
    font-weight: 700;
    letter-spacing: 1.5px;
    margin: 0 0 6px;
}

.welcome-content h2 {
    font-size: 23px;
    margin: 0;
    color: #0f172a;
}

.welcome-content>p:last-child {
    color: #64748b;
    font-size: 14px;
    margin: 7px 0 0;
}

/* Profile Section */
.profile-section {
    margin-top: 32px;
}

.section-heading {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-bottom: 20px;
}

.section-heading h2 {
    font-size: 20px;
    margin: 0;
    color: #0f172a;
}

.section-heading p {
    font-size: 13px;
    color: #64748b;
    margin: 6px 0 0;
}

.profile-status {
    color: #15803d;
    background: #dcfce7;
    padding: 7px 13px;
    border-radius: 20px;
    font-size: 12px;
    font-weight: 600;
}

/* Information Cards */
.profile-grid {
    display: grid;
    grid-template-columns: repeat(2, minmax(0, 1fr));
    gap: 18px;
}

.info-card {
    display: flex;
    align-items: center;
    gap: 18px;
    background: white;
    border: 1px solid #e2e8f0;
    border-radius: 13px;
    padding: 23px;
    min-width: 0;
    box-shadow: 0 3px 12px rgba(15, 23, 42, 0.03);
    transition: transform 0.2s ease, box-shadow 0.2s ease;
}

.info-card:hover {
    transform: translateY(-3px);
    box-shadow: 0 8px 20px rgba(15, 23, 42, 0.07);
}

.info-icon {
    width: 48px;
    height: 48px;
    flex-shrink: 0;
    display: flex;
    align-items: center;
    justify-content: center;
    border-radius: 12px;
    font-size: 23px;
}

.email-icon {
    background: #dbeafe;
    color: #2563eb;
}

.phone-icon {
    background: #dcfce7;
    color: #15803d;
}

.department-icon {
    background: #f3e8ff;
    color: #9333ea;
}

.user-icon {
    background: #ffedd5;
    color: #ea580c;
}

.info-label {
    color: #64748b;
    font-size: 10px;
    font-weight: 700;
    letter-spacing: 1px;
    margin: 0 0 8px;
}

.info-card h3 {
    color: #1e293b;
    font-size: 14px;
    font-weight: 600;
    margin: 0;
    overflow-wrap: anywhere;
}

/* Loading and Error States */
.state-card,
.error-card {
    margin-top: 30px;
    padding: 35px;
    background: white;
    border-radius: 14px;
    text-align: center;
    border: 1px solid #e2e8f0;
}

.state-card p {
    color: #64748b;
    font-size: 14px;
}

.loader {
    width: 32px;
    height: 32px;
    margin: 0 auto;
    border: 3px solid #dbeafe;
    border-top-color: #2563eb;
    border-radius: 50%;
    animation: spin 0.8s linear infinite;
}

.error-card {
    border-color: #fecaca;
    background: #fff7f7;
    color: #b91c1c;
}

.error-card p {
    font-size: 14px;
}

@keyframes spin {
    to {
        transform: rotate(360deg);
    }
}

/* Responsive Design */
@media (max-width: 768px) {
    .dashboard-container {
        padding: 20px;
    }

    .dashboard-header {
        padding: 25px;
        gap: 20px;
        flex-direction: column;
        align-items: flex-start;
    }

    .dashboard-header h1 {
        font-size: 25px;
    }

    .profile-grid {
        grid-template-columns: 1fr;
    }

    .welcome-section {
        padding: 22px;
    }

    .section-heading {
        gap: 12px;
        align-items: flex-start;
    }
}

@media (max-width: 420px) {
    .dashboard-container {
        padding: 14px;
    }

    .welcome-section {
        gap: 14px;
        padding: 18px;
    }

    .avatar {
        width: 58px;
        height: 58px;
        font-size: 20px;
    }

    .welcome-content h2 {
        font-size: 18px;
    }

    .info-card {
        padding: 17px;
    }
}
</style>
