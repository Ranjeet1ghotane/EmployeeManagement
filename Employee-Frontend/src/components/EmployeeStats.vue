//Total employees and department statistics

<template>
  <div class="stats-container">

    <div class="stat-card">
      <div class="stat-icon blue">👥</div>
      <div>
        <p>Total Employees</p>
        <h2>{{ totalEmployees }}</h2>
      </div>
    </div>

    <div class="stat-card">
      <div class="stat-icon green">🏢</div>
      <div>
        <p>Departments</p>
        <h2>{{ departments }}</h2>
      </div>
    </div>

  </div>
</template>

<script setup>
defineProps({
  totalEmployees: {
    type: Number,
    default: 0
  },
  departments: {
    type: Number,
    default: 0
  }
})
</script>

<style scoped>
.stats-container {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap: 20px;
  margin-bottom: 25px;
}

.stat-card {
  background: white;
  padding: 24px;
  border-radius: 60px;
  display: flex;
  align-items: center;
  gap: 18px;
  box-shadow: 0 2px 10px rgba(0,0,0,0.04);
}

.stat-icon {
  width: 52px;
  height: 52px;
  display: grid;
  place-items: center;
  border-radius: 12px;
  font-size: 23px;
}

.blue {
  background: #dbeafe;
}

.green {
  background: #dcfce7;
}

.stat-card p {
  color: #64748b;
  font-size: 15px;
  margin-bottom: 5px;
}

.stat-card h2 {
  font-size: 25px;
  color: #172554;
}

@media (max-width: 600px) {
  .stats-container {
    grid-template-columns: 1fr;
  }
}
</style>
