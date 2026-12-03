//Search, employee list, Edit, Delete, Refresh


<template>
  <div class="table-container">

    <div class="table-header">
      <div>
        <h2>Employee List</h2>
        <p>Manage your employees</p>
      </div>

      <div class="table-actions">
        <input
          type="text"
          :value="searchQuery"
          @input="$emit('update:searchQuery', $event.target.value)"
          placeholder="Search employees..."
        />

        <button class="refresh-btn" @click="$emit('refresh')">
          ↻ Refresh
        </button>

        <button class="add-btn" @click="$emit('add')">
          + Add Employee
        </button>
      </div>
    </div>

    <div class="table-wrapper">
      <table>
        <thead>
          <tr>
            <th>ID</th>
            <th>Employee Name</th>
            <th>Email</th>
            <th>Phone</th>
            <th>Department</th>
            <th>Salary</th>
            <th>Actions</th>
          </tr>
        </thead>

        <tbody>
          <tr v-if="loading">
            <td colspan="7" class="empty-message">
              Loading employees...
            </td>
          </tr>

          <tr v-else-if="employees.length === 0">
            <td colspan="7" class="empty-message">
              No employees found.
            </td>
          </tr>

          <tr v-for="employee in employees" :key="employee.id">
            <td>{{ employee.id }}</td>

            <td>
              {{ employee.firstName }} {{ employee.lastName }}
            </td>

            <td>{{ employee.email }}</td>

            <td>{{ employee.phoneNumber || '-' }}</td>

            <td>
              <span class="department-badge">
                {{ employee.department || 'N/A' }}
              </span>
            </td>

            <td>
              {{ employee.salary }}
            </td>

            <td>
              <div class="action-buttons">
                <button
                  class="edit-btn"
                  @click="$emit('edit', employee)"
                >
                  Edit
                </button>

                <button
                  class="delete-btn"
                  @click="$emit('delete', employee.id)"
                >
                  Delete
                </button>
              </div>
            </td>
          </tr>
        </tbody>
      </table>
    </div>

    <div class="table-footer">
      Showing {{ employees.length }} of {{ totalEmployees }} employees
    </div>

  </div>
</template>

<script setup>
defineProps({
  employees: {
    type: Array,
    default: () => []
  },
  loading: {
    type: Boolean,
    default: false
  },
  totalEmployees: {
    type: Number,
    default: 0
  },
  searchQuery: {
    type: String,
    default: ''
  }
})

defineEmits([
  'update:searchQuery',
  'refresh',
  'add',
  'edit',
  'delete'
])
</script>

<style scoped>
.table-container {
  background: white;
  border-radius: 60px;
  padding: 22px;
  box-shadow: 0 2px 10px rgba(0,0,0,0.04);
}

.table-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: 15px;
  flex-wrap: wrap;
  margin-bottom: 25px;
}

.table-header h2 {
  color: #172554;
  font-size: 23px;
  margin-bottom: 5px;
}

.table-header p {
  color: #64748b;
  font-size: 18px;
}

.table-actions {
  display: flex;
  gap: 10px;
  flex-wrap: wrap;
}

.table-actions input {
  padding: 10px 12px;
  border: 1px solid #cbd5e1;
  border-radius: 7px;
  outline: none;
}

.table-actions input:focus {
  border-color: #2563eb;
}

.add-btn,
.refresh-btn {
  padding: 10px 14px;
  border: none;
  border-radius: 7px;
  cursor: pointer;
}

.add-btn {
  background: #2563eb;
  color: white;
}

.refresh-btn {
  background: #e2e8f0;
  color: #334155;
}

.table-wrapper {
  width: 100%;
  overflow-x: auto;
  
}

table {
  width: 100%;
  border-collapse: collapse;
  min-width: 850px;
}

th {
  background: #f1f5f9;
  color: #475569;
  font-size: 17px;
  text-align: left;
  padding: 14px 12px;
}

td {
  padding: 15px 12px;
  border-bottom: 1px solid #e2e8f0;
  font-size: 16px;
  color: #334155;
}

tr:hover td {
  background: #f8fafc;
}

.department-badge {
  background: #dbeafe;
  color: #1d4ed8;
  padding: 5px 9px;
  border-radius: 15px;
  font-size: 13px;
}

.action-buttons {
  display: flex;
  gap: 7px;
}

.edit-btn,
.delete-btn {
  padding: 6px 10px;
  border: none;
  border-radius: 5px;
  cursor: pointer;
  font-size: 13px;
}

.edit-btn {
  background: #dbeafe;
  color: #1d4ed8;
}

.delete-btn {
  background: #fee2e2;
  color: #dc2626;
}

.empty-message {
  text-align: center;
  padding: 30px;
  color: #64748b;
}

.table-footer {
  margin-top: 18px;
  font-size: 14px;
  color: #64748b;
}

@media (max-width: 768px) {
  .table-header {
    align-items: flex-start;
  }

  .table-actions {
    width: 100%;
  }

  .table-actions input {
    flex: 1;
    min-width: 150px;
  }
}
</style>
