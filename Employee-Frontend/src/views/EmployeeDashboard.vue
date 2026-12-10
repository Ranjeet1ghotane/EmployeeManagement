/*This is the main component. It controls everything:
- API requests using your existing api service.
- Fetching employees.
- Adding employees.
- Updating employees.
- Deleting employees.
- Searching employees.
- Calculating dashboard statistics.
- Opening and closing the employee modal.
- Logout functionality.*/

<template>
    
  <div class="dashboard-layout">

    <!-- Sidebar -->
    <DashboardSidebar
      @add="openAddModal"
      @logout="logout"
    />

    <!-- Main Content -->
    <main class="main-content">

      <header class="dashboard-header">
        <div>
          <h1>Employee Dashboard</h1>
          <p>Welcome to your Employee Management System</p>
        </div>

        <div class="user-profile">
          <div class="user-avatar">A</div>
          <span>Administrator</span>
          <p></p>
        </div>
      </header>

      <!-- Statistics -->
      <EmployeeStats
        :totalEmployees="employees.length"
        :departments="departmentCount"
      />

      <!-- Employee Table -->
      <EmployeeTable
        :employees="filteredEmployees"
        :loading="loading"
        :totalEmployees="employees.length"
        v-model:searchQuery="searchQuery"
        @refresh="fetchEmployees"
        @add="openAddModal"
        @edit="openEditModal"
        @delete="deleteEmployee"
      />

    </main>

    <!-- Add / Edit Employee Modal -->
    <div
      v-if="showModal"
      class="modal-overlay"
      @click.self="closeModal"
    >
      <div class="modal">

        <div class="modal-header">
          <div>
            <h2>
              {{ isEditing ? 'Edit Employee' : 'Add Employee' }}
            </h2>
            <p>Enter employee information below.</p>
          </div>

          <button class="close-btn" @click="closeModal">
            ×
          </button>
        </div>

        <form @submit.prevent="saveEmployee">

          <div class="form-grid">

            <div class="form-group">
              <label>First Name *</label>
              <input
                v-model="employeeForm.firstName"
                type="text"
                placeholder="Enter first name"
                required
              />
            </div>

            <div class="form-group">
              <label>Last Name *</label>
              <input
                v-model="employeeForm.lastName"
                type="text"
                placeholder="Enter last name"
                required
              />
            </div>

            <div class="form-group">
              <label>Email *</label>
              <input
                v-model="employeeForm.email"
                type="email"
                placeholder="Enter email"
                required
              />
            </div>

            <div class="form-group">
              <label>Phone Number</label>
              <input
                v-model="employeeForm.phoneNumber"
                type="text"
                placeholder="Enter phone number"
              />
            </div>

            <div class="form-group">
              <label>Department</label>
              <input
                v-model="employeeForm.department"
                type="text"
                placeholder="Enter department"
              />
            </div>

            <div class="form-group">
              <label>Salary</label>
              <input
                v-model.number="employeeForm.salary"
                type="number"
                min="0"
                step="0.01"
                placeholder="Enter salary"
              />
            </div>

          </div>

          <div class="modal-actions">
            <button
              type="button"
              class="cancel-btn"
              @click="closeModal"
            >
              Cancel
            </button>

            <button
              type="submit"
              class="save-btn"
              :disabled="saving"
            >
              {{
                saving
                  ? 'Saving...'
                  : isEditing
                    ? 'Update Employee'
                    : 'Save Employee'
              }}
            </button>
          </div>

        </form>

      </div>
    </div>

  </div>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'

import api from '../services/api'

import DashboardSidebar from '../components/DashboardSidebar.vue'
import EmployeeStats from '../components/EmployeeStats.vue'
import EmployeeTable from '../components/EmployeeTable.vue'

const router = useRouter()

// Employee State
const employees = ref([])
const loading = ref(false)
const saving = ref(false)

// Search State
const searchQuery = ref('')

// Modal State
const showModal = ref(false)
const isEditing = ref(false)
const selectedId = ref(null)

// Employee Form
const employeeForm = ref({
  firstName: '',
  lastName: '',
  email: '',
  phoneNumber: '',
  department: '',
  salary: null
})

// Calculate Department Count
const departmentCount = computed(() => {
  const departments = employees.value
    .map(employee => employee.department)
    .filter(department => department?.trim())

  return new Set(departments).size
})

// Search Employees
const filteredEmployees = computed(() => {
  const search = searchQuery.value.toLowerCase().trim()

  if (!search) {
    return employees.value
  }

  return employees.value.filter(employee => {
    const fullName =
      `${employee.firstName} ${employee.lastName}`.toLowerCase()

    return (
      fullName.includes(search) ||
      employee.email?.toLowerCase().includes(search) ||
      employee.department?.toLowerCase().includes(search)||
      employee.phoneNumber?.toLowerCase().includes(search)||
      employee.salary?.toString().includes(search)
    )
  })
})

// Fetch Employees
const fetchEmployees = async () => {
  loading.value = true

  try {
    const response = await api.get('/api/employee')

    // Supports either an array response or a wrapped data response.
    const result = response.data

    employees.value = Array.isArray(result)
      ? result
      : result?.data ?? []

  } catch (error) {
    console.error('Error fetching employees:', error)
    alert(
      error.response?.data?.message ||
      'Failed to fetch employees.'
    )
  } finally {
    loading.value = false
  }
}

// Reset Employee Form
const resetForm = () => {
  employeeForm.value = {
    firstName: '',
    lastName: '',
    email: '',
    phoneNumber: '',
    department: '',
    salary: null
  }

  selectedId.value = null
}

// Open Add Employee Modal
const openAddModal = () => {
  resetForm()
  isEditing.value = false
  showModal.value = true
}

// Open Edit Employee Modal
const openEditModal = (employee) => {
  resetForm()

  isEditing.value = true
  selectedId.value = employee.id

  employeeForm.value = {
    firstName: employee.firstName || '',
    lastName: employee.lastName || '',
    email: employee.email || '',
    phoneNumber: employee.phoneNumber || '',
    department: employee.department || '',
    salary: employee.salary ?? null
  }

  showModal.value = true
}

// Close Modal
const closeModal = () => {
  showModal.value = false
  resetForm()
}

// Add Employee
const addEmployee = async () => {
  await api.post('/api/employee', employeeForm.value)

  alert('Employee added successfully!')

  closeModal()
  await fetchEmployees()
}

// Update Employee
const updateEmployee = async () => {
  await api.patch(
    `/api/employee/${selectedId.value}`,
    employeeForm.value
  )

  alert('Employee updated successfully!')

  closeModal()
  await fetchEmployees()
}

// Save Employee
const saveEmployee = async () => {
  saving.value = true

  try {
    if (isEditing.value) {
      await updateEmployee()
    } else {
      await addEmployee()
    }
  } catch (error) {
    console.error('Error saving employee:', error)

    alert(
      error.response?.data?.message ||
      'Failed to save employee.'
    )
  } finally {
    saving.value = false
  }
}

// Delete Employee
const deleteEmployee = async (id) => {
  const confirmed = window.confirm(
    'Are you sure you want to delete this employee?'
  )

  if (!confirmed) return

  try {
    await api.delete(`/api/employee/${id}`)

    alert('Employee deleted successfully!')

    await fetchEmployees()

  } catch (error) {
    console.error('Error deleting employee:', error)

    alert(
      error.response?.data?.message ||
      'Failed to delete employee.'
    )
  }
}

// Logout
const logout = () => {
  localStorage.removeItem('token')
  localStorage.removeItem('user')

  router.push('/login')
}

// Load Employees When Dashboard Opens
onMounted(() => {
  fetchEmployees()
})
</script>

<style scoped>

*,
*::before,
*::after {
  box-sizing: border-box;
}

/* Dashboard Layout */
.dashboard-layout {
  display: flex;
  min-height: 100vh;
  background: #f1f5f9;
}

.main-content {
  flex: 1;
  min-width: 0;
  padding: 30px;
}

/* Dashboard Header */
.dashboard-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 30px;
}

.dashboard-header h1 {
  color: #172554;
  font-size: 25px;
  margin-bottom: 7px;
}

.dashboard-header p {
  color: #64748b;
  font-size: 15px;
}

.user-profile {
  display: flex;
  align-items: center;
  gap: 10px;
  color: #334155;
  font-size: 15px;
}

.user-avatar {
  width: 38px;
  height: 38px;
  border-radius: 50%;
  background: #2563eb;
  color: white;
  display: grid;
  place-items: center;
  font-weight: bold;
}

/* Modal Overlay */
.modal-overlay {
  position: fixed;
  inset: 0;
  background: rgba(15, 23, 42, 0.55);
  display: flex;
  justify-content: center;
  align-items: center;
  padding: 20px;
  z-index: 1000;
}

/* Modal */
.modal {
  background: white;
  width: 100%;
  max-width: 650px;
  border-radius: 16px;
  padding: 30px;
  max-height: 90vh;
  overflow-y: auto;
  box-shadow: 0 20px 50px rgba(15, 23, 42, 0.18);
}

/* Modal Header */
.modal-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  margin-bottom: 28px;
}

.modal-header h2 {
  color: #172554;
  font-size: 21px;
  margin-bottom: 7px;
}

.modal-header p {
  color: #64748b;
  font-size: 13px;
}

.close-btn {
  border: none;
  background: #f1f5f9;
  width: 34px;
  height: 34px;
  border-radius: 8px;
  font-size: 23px;
  cursor: pointer;
  color: #475569;
  flex-shrink: 0;
}

.close-btn:hover {
  background: #e2e8f0;
}

/* Form Grid */
.form-grid {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  column-gap: 24px;
  row-gap: 20px;
  width: 100%;
}

/* Form Groups */
.form-group {
  display: flex;
  flex-direction: column;
  gap: 8px;
  width: 100%;
  min-width: 0;
}

.form-group label {
  font-size: 13px;
  color: #334155;
  font-weight: 600;
}

/* Input Fields */
.form-group input {
  display: block;
  width: 100%;
  min-width: 0;
  height: 44px;
  padding: 0 12px;
  border: 1px solid #cbd5e1;
  border-radius: 8px;
  outline: none;
  font-size: 13px;
  color: #334155;
  background: #ffffff;
  transition: border-color 0.2s ease,
              box-shadow 0.2s ease;
}

.form-group input::placeholder {
  color: #98a2b3;
}

.form-group input:focus {
  border-color: #2563eb;
  box-shadow: 0 0 0 3px rgba(37, 99, 235, 0.12);
}

/* Modal Buttons */
.modal-actions {
  display: flex;
  justify-content: flex-end;
  gap: 12px;
  margin-top: 30px;
}

.cancel-btn,
.save-btn {
  min-height: 42px;
  padding: 0 18px;
  border: none;
  border-radius: 8px;
  cursor: pointer;
  font-size: 13px;
  font-weight: 600;
}

.cancel-btn {
  background: #e2e8f0;
  color: #334155;
}

.cancel-btn:hover {
  background: #cbd5e1;
}

.save-btn {
  background: #2563eb;
  color: white;
}

.save-btn:hover {
  background: #1d4ed8;
}

.save-btn:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

/* Tablet */
@media (max-width: 900px) {
  .main-content {
    padding: 20px;
  }
}

/* Mobile */
@media (max-width: 600px) {
  .dashboard-layout {
    flex-direction: column;
  }

  .main-content {
    padding: 15px;
  }

  .dashboard-header {
    align-items: flex-start;
    gap: 15px;
    flex-direction: column;
  }

  .form-grid {
    grid-template-columns: minmax(0, 1fr);
    row-gap: 16px;
  }

  .modal-overlay {
    padding: 12px;
  }

  .modal {
    padding: 22px 18px;
    max-height: 94vh;
  }

  .modal-actions {
    flex-wrap: wrap;
  }
}

</style>
