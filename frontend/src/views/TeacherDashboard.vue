<template>
  <div class="dashboard-container">
    <!-- Боковое меню -->

    <!-- Основное содержимое -->
    <main class="main-content">
      <div class="content-wrapper">
        <router-view></router-view>
      </div>
    </main>
  </div>
</template>

<script>
export default {
  name: 'TeacherDashboard',

  data() {
    return {
      activeMenu: '/teacher/dashboard',
      menuItems: [
        { label: 'Мой профиль', path: '/teacher/dashboard' },
        { label: 'Мой журнал', path: '/teacher/grades' },
        { label: 'Мои группы', path: '/teacher/groups' },
      ],
      teacherId: '',
    }
  },

  mounted() {
    this.teacherId = localStorage.getItem('teacherId') || 'ID не найден'
    this.activeMenu = this.$route.path
  },

  methods: {
    navigateTo(path) {
      this.activeMenu = path
      if (this.$route.path !== path) {
        this.$router.push(path)
      }
    },
  },

  watch: {
    '$route.path'(newPath) {
      this.activeMenu = newPath
    },
  },
}
</script>

<style scoped>
.dashboard-container {
  display: flex;
  min-height: 100vh;
  background-color: #f8f9fa;
}

/* Боковое меню - фиолетовые тона как на скриншоте */
.sidebar {
  width: 280px;
  background: linear-gradient(180deg, #6a11cb 0%, #2575fc 100%);
  color: white;
  padding: 20px 0;
  box-shadow: 3px 0 10px rgba(106, 17, 203, 0.3);
}

.sidebar-header {
  padding: 0 25px 25px;
  border-bottom: 1px solid rgba(255, 255, 255, 0.2);
  margin-bottom: 15px;
}

.sidebar-header h2 {
  margin: 0 0 25px 0;
  font-size: 20px;
  font-weight: 600;
  color: white;
  text-align: center;
}

.user-info {
  display: flex;
  align-items: center;
  gap: 15px;
}

.avatar-placeholder {
  width: 60px;
  height: 60px;
  background: linear-gradient(135deg, #8a2be2, #9370db);
  border-radius: 15px;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 20px;
  font-weight: bold;
  color: white;
  box-shadow: 0 5px 15px rgba(0, 0, 0, 0.2);
}

.user-details .user-id {
  margin: 0;
  font-weight: 700;
  font-size: 18px;
  color: white;
}

.user-details .user-role {
  margin: 5px 0 0 0;
  font-size: 14px;
  color: rgba(255, 255, 255, 0.8);
}

/* Навигация */
.sidebar-nav ul {
  list-style: none;
  padding: 0;
  margin: 0;
}

.sidebar-nav li {
  padding: 18px 30px;
  display: flex;
  align-items: center;
  gap: 15px;
  cursor: pointer;
  transition: all 0.3s ease;
  border-left: 5px solid transparent;
  margin: 5px 0;
}

.sidebar-nav li:hover {
  background-color: rgba(255, 255, 255, 0.1);
  border-left-color: rgba(255, 255, 255, 0.3);
}

.sidebar-nav li.active {
  background-color: rgba(255, 255, 255, 0.15);
  border-left-color: #ffd700;
}

.sidebar-nav li.active .menu-text {
  color: #ffd700;
  font-weight: 600;
}

.menu-icon {
  font-size: 20px;
}

.menu-text {
  font-size: 16px;
  font-weight: 500;
  color: rgba(255, 255, 255, 0.9);
}

/* Основное содержимое */
.main-content {
  flex: 1;
  padding: 0;
  background-color: #f8f9fa;
  overflow-y: auto;
}

.content-wrapper {
  width: 100%;
  height: 100%;
}
</style>
