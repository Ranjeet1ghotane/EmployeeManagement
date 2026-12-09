//Sidebar navigation, Add Employee, Logout

<template>
  <aside class="sidebar">
    <div class="sidebar-header">
      <div class="logo">EM</div>
      <h2>Employee<span>Hub</span></h2>
    </div>

    <div class="sidebar-menu">
      <p class="menu-label">MENU</p>

      <button class="menu-item active">
        <span>▦</span>
        Dashboard
      </button>

      <button class="menu-item" @click="$emit('add')">
        <span>＋</span>
        Add Employee
      </button>
    </div>

    <div class="sidebar-bottom">
      <button class="logout-btn" @click="$emit('logout')">
        <span>↪</span>
        Logout
      </button>
    </div>
  </aside>
</template>

<script setup>
defineEmits(['add', 'logout'])
</script>

<style scoped>
.sidebar {
  width: 250px;
  min-height: 100vh;
  background: #172554;
  color: white;
  padding: 25px 18px;
  display: flex;
  flex-direction: column;
}

.sidebar-header {
  display: flex;
  align-items: center;
  gap: 12px;
  margin-bottom: 55px;
}

.logo {
  background: #3b82f6;
  width: 42px;
  height: 42px;
  border-radius: 10px;
  display: grid;
  place-items: center;
  font-weight: bold;
}

.sidebar-header h2 {
  font-size: 19px;
}

.sidebar-header h2 span {
  color: #60a5fa;
}

.menu-label {
  color: #94a3b8;
  font-size: 11px;
  margin-bottom: 15px;
  letter-spacing: 1px;
}

.menu-item,
.logout-btn {
  width: 100%;
  border: none;
  padding: 13px;
  border-radius: 8px;
  background: transparent;
  color: #cbd5e1;
  text-align: left;
  cursor: pointer;
  margin-bottom: 8px;
  font-size: 16px;
}

.menu-item span,
.logout-btn span {
  margin-right: 12px;
}

.menu-item:hover,
.menu-item.active {
  background: #2563eb;
  color: white;
}

.sidebar-bottom {
  margin-top: auto;
}

.logout-btn:hover {
  background: #334155;
  color: white;
}
</style>
