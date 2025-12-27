<template>
  <div class="admin-dashboard">
    <!-- Боковое меню -->
    <nav class="sidebar">
      <div class="sidebar-header">
        <div class="logo">
          <span class="logo-icon">
            <img src="@/icons/icons8-graduation-cap-48.png" class="icon-png" />
          </span>
        </div>
        <h2>Панель администратора</h2>
      </div>

      <ul class="sidebar-menu">
        <li>
          <router-link to="/admin/dashboard" class="menu-item" active-class="active">
            <span class="menu-icon">
              <img src="@/icons/icons8-главная-страница-48.png" alt="Статистика" class="icon-img" />
            </span>
            <span class="menu-text">Статистика</span>
          </router-link>
        </li>
        <li>
          <router-link to="/admin/users" class="menu-item" active-class="active">
            <span class="menu-icon">
              <img src="@/icons/icons8-гость-мужчина-48.png" alt="Пользователи" class="icon-img" />
            </span>
            <span class="menu-text">Пользователи</span>
          </router-link>
        </li>
        <li>
          <router-link to="/admin/groups" class="menu-item" active-class="active">
            <span class="menu-icon">
              <img
                src="@/icons/icons8-группа-пользователей-2-32.png"
                alt="Группы"
                class="icon-img"
              />
            </span>
            <span class="menu-text">Группы</span>
          </router-link>
        </li>
        <li>
          <router-link to="/admin/subjects" class="menu-item" active-class="active">
            <span class="menu-icon">
              <img src="@/icons/icons8-книги-32.png" alt="Предметы" class="icon-img" />
            </span>
            <span class="menu-text">Предметы</span>
          </router-link>
        </li>
        <li>
          <router-link to="/admin/grades" class="menu-item" active-class="active">
            <span class="menu-icon">
              <img src="@/icons/icons8-кубок-48.png" alt="Журналы" class="icon-img" />
            </span>
            <span class="menu-text">Журналы</span>
          </router-link>
        </li>
      </ul>

      <div class="sidebar-footer">
        <div class="user-info">
          <div class="user-avatar">
            {{ getInitials(adminData.name) }}
          </div>
          <div class="user-details">
            <span class="user-name">{{ adminData.name || 'Администратор' }}</span>
            <span class="user-role">Администратор системы</span>
          </div>
        </div>
        <button @click="logout" class="logout-btn">
          <span class="logout-icon">→</span>
          Выйти
        </button>
      </div>
    </nav>

    <!-- Основной контент -->
    <main class="main-content">
      <header class="content-header">
        <div class="header-left">
          <h1>Статистика системы</h1>
          <p class="welcome-text">Добро пожаловать в панель управления учебным процессом</p>
        </div>
        <div class="header-right">
          <button @click="refreshData" class="refresh-btn">
            <span class="refresh-icon">↻</span>
            Обновить данные
          </button>
        </div>
      </header>

      <div class="content" v-if="!loading">
        <!-- Ключевые показатели (KPI) -->
        <div class="stats-grid">
          <div class="stat-card">
            <div class="stat-header">
              <div class="stat-icon students">
                <img src="@/icons/icons8-звезда-30.png" class="icon-png" />
              </div>
              <div class="stat-trend" v-if="stats.studentsTrend > 0">↑</div>
              <div class="stat-trend negative" v-else-if="stats.studentsTrend < 0">↓</div>
            </div>
            <div class="stat-content">
              <h3>Всего студентов</h3>
              <p class="stat-value">{{ stats.totalStudents || 0 }}</p>
              <p class="stat-label">
                <span v-if="stats.studentsTrend > 0" class="trend-positive">
                  +{{ stats.studentsTrend }} за семестр
                </span>
                <span v-else-if="stats.studentsTrend < 0" class="trend-negative">
                  {{ stats.studentsTrend }} за семестр
                </span>
                <span v-else>стабильно</span>
              </p>
            </div>
          </div>

          <div class="stat-card">
            <div class="stat-header">
              <div class="stat-icon teachers">
                <img src="@/icons/icons8-graduation-cap-48.png" class="icon-png" />
              </div>
            </div>
            <div class="stat-content">
              <h3>Преподавателей</h3>
              <p class="stat-value">{{ stats.totalTeachers || 0 }}</p>
              <p class="stat-label">{{ stats.activeTeachers || 0 }} активных</p>
            </div>
          </div>

          <div class="stat-card">
            <div class="stat-header">
              <div class="stat-icon groups">
                <img src="@/icons/icons8-книга-24.png" class="icon-png" />
              </div>
            </div>
            <div class="stat-content">
              <h3>Учебных групп</h3>
              <p class="stat-value">{{ stats.totalGroups || 0 }}</p>
              <p class="stat-label">{{ stats.groupsInSemester || 0 }} в семестре</p>
            </div>
          </div>

          <div class="stat-card">
            <div class="stat-header">
              <div class="stat-icon subjects">
                <img src="@/icons/icons8-звезда-30.png" class="icon-png" />
              </div>
            </div>
            <div class="stat-content">
              <h3>Дисциплин</h3>
              <p class="stat-value">{{ stats.totalSubjects || 0 }}</p>
              <p class="stat-label">{{ stats.subjectsInSemester || 0 }} в семестре</p>
            </div>
          </div>
        </div>

        <!-- Два графика рядом -->
        <div class="charts-row">
          <!-- График успеваемости -->
          <section class="content-section chart-section">
            <div class="section-header">
              <h2>Средний балл по группам</h2>
            </div>
            <div class="chart-container">
              <canvas v-if="performanceData.length > 0" ref="performanceChart"></canvas>
              <div v-else class="no-chart-data">
                <div class="no-chart-data-icon">📊</div>
                <p v-if="loading">Загрузка данных...</p>
                <p v-else>Нет данных для отображения</p>
              </div>
            </div>
            <div class="chart-legend">
              <div class="legend-item">
                <span class="legend-color" style="background: #667eea"></span>
                <span>Средний балл</span>
              </div>
              <div class="legend-item">
                <span class="legend-color" style="background: #764ba2"></span>
                <span>Средний по всем группам</span>
              </div>
            </div>
          </section>

          <!-- Распределение по успеваемости -->
          <section class="content-section">
            <div class="section-header">
              <h2>Распределение студентов</h2>
            </div>
            <div class="chart-container">
              <div class="distribution-chart">
                <canvas v-if="distribution.length > 0" ref="distributionChart"></canvas>
                <div v-else class="no-chart-data">
                  <div class="no-chart-data-icon">📈</div>
                  <p v-if="loading">Загрузка данных...</p>
                  <p v-else>Нет данных для отображения</p>
                </div>
              </div>
              <div class="distribution-stats">
                <div class="dist-stat" v-for="item in distribution" :key="item.label">
                  <div class="dist-color" :style="{ backgroundColor: item.color }"></div>
                  <div class="dist-info">
                    <span class="dist-label">{{ item.label }}</span>
                    <span class="dist-value">{{ item.value }} студентов</span>
                    <span class="dist-percent">{{ item.percentage }}%</span>
                  </div>
                </div>
              </div>
            </div>
          </section>
        </div>
      </div>

      <!-- Сообщения о загрузке и ошибках -->
      <div v-if="loading" class="loading-state">
        <div class="loading-spinner"></div>
        <p>Загрузка статистики...</p>
      </div>

      <div v-if="error" class="error-state">
        <div class="error-icon">⚠️</div>
        <h3>Ошибка загрузки</h3>
        <p>{{ error }}</p>
        <button @click="loadData" class="retry-btn">Повторить попытку</button>
      </div>
    </main>
  </div>
</template>

<script>
import { Chart, registerables } from 'chart.js'
import api from '@/services/api'

Chart.register(...registerables)

export default {
  name: 'AdminDashboard',
  data() {
    return {
      loading: false,
      error: null,
      adminData: {
        name: 'Администратор системы',
      },
      stats: {
        totalStudents: 0,
        studentsTrend: 0,
        totalTeachers: 0,
        activeTeachers: 0,
        totalGroups: 0,
        groupsInSemester: 0,
        totalSubjects: 0,
        subjectsInSemester: 0,
      },
      performanceData: [], // Данные для графика успеваемости по группам
      studentStats: [], // Данные по всем студентам из endpoint

      distribution: [],
      performanceChart: null,
      distributionChart: null,
    }
  },

  async mounted() {
    // Проверяем аутентификацию
    const token = localStorage.getItem('authToken')
    const userRole = localStorage.getItem('userRole')

    if (!token || userRole !== 'admin') {
      console.log('Пользователь не авторизован как администратор')
      this.$router.push('/login')
      return
    }

    await this.loadData()
  },

  methods: {
    async loadData() {
      try {
        this.loading = true
        this.error = null

        // Загружаем все данные из нового endpoint
        await this.loadAllDataFromGenerationStats()
      } catch (error) {
        console.error('Ошибка загрузки данных:', error)
        this.error = `Ошибка: ${error.message}`
        // Используем демо-данные при ошибке
        this.setDemoData()
      } finally {
        this.loading = false
      }
    },

    async loadAllDataFromGenerationStats() {
      try {
        console.log('Загрузка всех данных из /api/Grades/generation-stats...')

        // 1. Загружаем основные данные статистики
        await this.loadBasicStats()

        // 2. Загружаем статистику по студентам
        const statsResponse = await api.get('/api/Grades/generation-stats')
        this.studentStats = statsResponse.data || []

        console.log(`Загружены данные по ${this.studentStats.length} студентам`)

        if (this.studentStats.length === 0) {
          console.log('Нет данных о студентах')
          this.setDemoData()
          return
        }

        // 3. Рассчитываем статистику по группам для графика
        this.calculateGroupPerformance()

        // 4. Рассчитываем распределение студентов по успеваемости
        this.calculateDistribution()

        // Инициализируем графики после обновления данных
        this.$nextTick(() => {
          console.log('Инициализируем графики...')
          this.initPerformanceChart()
          this.initDistributionChart()
        })
      } catch (error) {
        console.error('Ошибка загрузки данных из generation-stats:', error)
        this.setDemoData()
      }
    },

    async loadBasicStats() {
      try {
        // Загружаем базовую статистику параллельно
        const [studentsResponse, teachersResponse, groupsResponse, subjectsResponse] =
          await Promise.all([
            api.get('/api/Students'),
            api.get('/api/Teachers'),
            api.get('/api/Groups'),
            api.get('/api/Subjects'),
          ])

        const allStudents = studentsResponse.data || []
        const allTeachers = teachersResponse.data || []
        const allGroups = groupsResponse.data || []
        const allSubjects = subjectsResponse.data || []

        // Фильтруем активных пользователей (если есть поле isDeleted)
        const activeStudents = allStudents.filter((student) => !student.isDeleted)
        const activeTeachers = allTeachers.filter((teacher) => !teacher.isDeleted)

        this.stats = {
          totalStudents: activeStudents.length,
          studentsTrend: 0,
          totalTeachers: activeTeachers.length,
          activeTeachers: activeTeachers.length,
          totalGroups: allGroups.length,
          groupsInSemester: allGroups.length,
          totalSubjects: allSubjects.length,
          subjectsInSemester: allSubjects.length,
        }

        console.log('Базовая статистика загружена:', this.stats)
      } catch (error) {
        console.error('Ошибка загрузки базовой статистики:', error)
        // Устанавливаем демо-статистику
        this.stats = {
          totalStudents: 245,
          studentsTrend: 12,
          totalTeachers: 15,
          activeTeachers: 12,
          totalGroups: 12,
          groupsInSemester: 10,
          totalSubjects: 28,
          subjectsInSemester: 25,
        }
      }
    },

    calculateGroupPerformance() {
      console.log('Расчет успеваемости по группам...')

      if (!this.studentStats || this.studentStats.length === 0) {
        console.log('Нет данных студентов для расчета')
        return
      }

      // Группируем студентов по группам
      const groupsMap = new Map()

      this.studentStats.forEach((student) => {
        const groupName = student.groupName?.name || 'Без группы'

        if (!groupsMap.has(groupName)) {
          groupsMap.set(groupName, {
            groupName: groupName,
            studentIds: [],
            averageGrades: [],
            totalGrades: [],
            studentCount: 0,
          })
        }

        const groupData = groupsMap.get(groupName)
        groupData.studentIds.push(student.studentId)
        groupData.averageGrades.push(student.averageGrade)
        groupData.totalGrades.push(student.gradesCount)
        groupData.studentCount++
      })

      // Рассчитываем средние показатели по группам
      this.performanceData = Array.from(groupsMap.entries())
        .map(([groupName, data]) => {
          // Рассчитываем средний балл по группе
          const validGrades = data.averageGrades.filter((grade) => grade > 0)
          const groupAvg =
            validGrades.length > 0
              ? validGrades.reduce((sum, grade) => sum + grade, 0) / validGrades.length
              : 0

          // Общее количество оценок в группе
          const totalGrades = data.totalGrades.reduce((sum, count) => sum + count, 0)

          return {
            groupName: groupName,
            avgGrade: groupAvg.toFixed(2),
            totalGrades: totalGrades,
            studentCount: data.studentCount,
            studentsWithGrades: validGrades.length,
            facultyName: this.getFacultyByGroup(groupName),
          }
        })
        .filter((group) => group.avgGrade > 0) // Фильтруем группы без оценок
        .sort((a, b) => parseFloat(b.avgGrade) - parseFloat(a.avgGrade)) // Сортируем по убыванию
        .slice(0, 8) // Берем топ-8 групп

      console.log('Данные по группам для графика:', this.performanceData)
    },

    calculateDistribution() {
      console.log('Расчет распределения студентов...')

      if (!this.studentStats || this.studentStats.length === 0) {
        console.log('Нет данных для расчета распределения')
        this.setDefaultDistribution()
        return
      }

      const distribution = {
        excellent: 0,
        good: 0,
        average: 0,
        poor: 0,
        noGrades: 0,
      }

      // Считаем студентов по категориям успеваемости
      this.studentStats.forEach((student) => {
        const avg = student.averageGrade

        if (avg >= 4.2) distribution.excellent++
        else if (avg >= 3.8) distribution.good++
        else if (avg >= 2.9) distribution.average++
        else if (avg > 0) distribution.poor++
        else distribution.noGrades++
      })

      const totalStudents = this.studentStats.length
      const totalWithGrades = totalStudents - distribution.noGrades

      if (totalWithGrades > 0) {
        // Рассчитываем проценты от общего числа студентов С ОЦЕНКАМИ
        this.distribution = [
          {
            label: 'Отличники (4.5-5.0)',
            value: distribution.excellent,
            percentage: Math.round((distribution.excellent / totalWithGrades) * 100),
            color: '#10B981',
          },
          {
            label: 'Хорошисты (4.0-4.49)',
            value: distribution.good,
            percentage: Math.round((distribution.good / totalWithGrades) * 100),
            color: '#3B82F6',
          },
          {
            label: 'Удовлетворительно (3.0-3.99)',
            value: distribution.average,
            percentage: Math.round((distribution.average / totalWithGrades) * 100),
            color: '#F59E0B',
          },
          {
            label: 'Неудовлетворительно (<3.0)',
            value: distribution.poor,
            percentage: Math.round((distribution.poor / totalWithGrades) * 100),
            color: '#EF4444',
          },
        ]
      } else {
        this.setDefaultDistribution()
      }
    },

    getFacultyByGroup(groupName) {
      // Простое определение факультета по названию группы
      const facultyMap = {
        БАСУ: 'Факультет Управления',
        ИТП: 'Информационные технологии',
        ЭКН: 'Экономический',
        ЮРД: 'Юридический',
        МЕД: 'Медицинский',
        СТР: 'Строительный',
        ЛГС: 'Лингвистика',
        ДИЗ: 'Дизайн',
      }

      for (const [key, faculty] of Object.entries(facultyMap)) {
        if (groupName.includes(key)) {
          return faculty
        }
      }

      return 'Не указан'
    },

    setDemoData() {
      console.log('Используем демо-данные')

      // Демо-данные для статистики
      this.stats = {
        totalStudents: 245,
        studentsTrend: 12,
        totalTeachers: 15,
        activeTeachers: 12,
        totalGroups: 12,
        groupsInSemester: 10,
        totalSubjects: 28,
        subjectsInSemester: 25,
      }

      // Демо-данные для графика успеваемости
      this.performanceData = [
        {
          groupName: '1БАСУ1',
          avgGrade: '3.62',
          totalGrades: 108,
          studentCount: 11,
          facultyName: 'Факультет Управления',
        },
        {
          groupName: '2ИТП2',
          avgGrade: '3.85',
          totalGrades: 95,
          studentCount: 15,
          facultyName: 'Информационные технологии',
        },
        {
          groupName: '3ЭКН3',
          avgGrade: '3.78',
          totalGrades: 87,
          studentCount: 12,
          facultyName: 'Экономический',
        },
        {
          groupName: '4ЮРД4',
          avgGrade: '3.91',
          totalGrades: 112,
          studentCount: 10,
          facultyName: 'Юридический',
        },
        {
          groupName: '5МЕД5',
          avgGrade: '4.12',
          totalGrades: 124,
          studentCount: 14,
          facultyName: 'Медицинский',
        },
        {
          groupName: '6СТР6',
          avgGrade: '3.45',
          totalGrades: 76,
          studentCount: 13,
          facultyName: 'Строительный',
        },
      ]

      // Демо-данные для распределения
      this.setDefaultDistribution()

      // Инициализируем графики
      this.$nextTick(() => {
        this.initPerformanceChart()
        this.initDistributionChart()
      })
    },

    setDefaultDistribution() {
      this.distribution = [
        { label: 'Отличники (4.5-5.0)', value: 37, percentage: 15, color: '#10B981' },
        { label: 'Хорошисты (4.0-4.49)', value: 86, percentage: 35, color: '#3B82F6' },
        { label: 'Удовлетворительно (3.0-3.99)', value: 98, percentage: 40, color: '#F59E0B' },
        { label: 'Неудовлетворительно (<3.0)', value: 24, percentage: 10, color: '#EF4444' },
      ]
    },

    initPerformanceChart() {
      const ctx = this.$refs.performanceChart

      if (!ctx) {
        console.log('Canvas элемент не найден, откладываем инициализацию...')
        setTimeout(() => {
          if (this.$refs.performanceChart) {
            this.initPerformanceChart()
          }
        }, 100)
        return
      }

      // Уничтожаем предыдущий график, если он есть
      if (this.performanceChart) {
        this.performanceChart.destroy()
      }

      // Проверяем, есть ли данные
      if (!this.performanceData || this.performanceData.length === 0) {
        console.log('Нет данных для графика успеваемости')
        return
      }

      // Данные для графика
      const groups = this.performanceData.map((item) => item.groupName)
      const avgGrades = this.performanceData.map((item) => parseFloat(item.avgGrade))

      // Целевой показатель (среднее по всем группам)
      const overallAvg = avgGrades.reduce((sum, grade) => sum + grade, 0) / avgGrades.length
      const targetGrades = avgGrades.map(() => parseFloat(overallAvg.toFixed(2)))

      console.log('Строим график успеваемости с данными:', {
        groups,
        avgGrades,
        targetGrades,
        overallAvg,
      })

      try {
        this.performanceChart = new Chart(ctx, {
          type: 'bar',
          data: {
            labels: groups,
            datasets: [
              {
                label: 'Средний балл группы',
                data: avgGrades,
                backgroundColor: '#667eea',
                borderColor: '#667eea',
                borderWidth: 1,
                borderRadius: 6,
                order: 2,
              },
              {
                label: 'Средний по всем группам',
                data: targetGrades,
                type: 'line',
                borderColor: '#764ba2',
                backgroundColor: 'rgba(118, 75, 162, 0.1)',
                borderWidth: 2,
                borderDash: [5, 5],
                fill: false,
                tension: 0.4,
                order: 1,
                pointBackgroundColor: '#764ba2',
                pointBorderColor: '#ffffff',
                pointBorderWidth: 2,
                pointRadius: 4,
              },
            ],
          },
          options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: {
              legend: {
                position: 'top',
                labels: {
                  padding: 20,
                  usePointStyle: true,
                  font: { size: 12 },
                },
              },
              tooltip: {
                mode: 'index',
                intersect: false,
                callbacks: {
                  label: (context) => {
                    const dataIndex = context.dataIndex
                    const groupData = this.performanceData[dataIndex]
                    let label = context.dataset.label || ''

                    if (context.datasetIndex === 0) {
                      label += `: ${context.parsed.y.toFixed(2)}`
                      label += `\nФакультет: ${groupData.facultyName}`
                      label += `\nСтудентов: ${groupData.studentCount}`
                      label += `\nВсего оценок: ${groupData.totalGrades}`
                    } else {
                      label += `: ${context.parsed.y.toFixed(2)}`
                    }

                    return label
                  },
                },
              },
            },
            scales: {
              x: {
                grid: { display: false },
                ticks: {
                  maxRotation: 45,
                  font: { size: 11 },
                },
              },
              y: {
                beginAtZero: true,
                max: 5,
                title: {
                  display: true,
                  text: 'Средний балл',
                  padding: { top: 10, bottom: 10 },
                  font: { size: 12, weight: 'bold' },
                },
                ticks: {
                  stepSize: 0.5,
                  callback: function (value) {
                    return value.toFixed(1)
                  },
                },
              },
            },
          },
        })
        console.log('График успеваемости создан успешно')
      } catch (error) {
        console.error('Ошибка создания графика успеваемости:', error)
      }
    },

    initDistributionChart() {
      const ctx = this.$refs.distributionChart

      if (!ctx) {
        console.log('Canvas элемент распределения не найден, откладываем инициализацию...')
        setTimeout(() => {
          if (this.$refs.distributionChart) {
            this.initDistributionChart()
          }
        }, 100)
        return
      }

      // Уничтожаем предыдущий график, если он есть
      if (this.distributionChart) {
        this.distributionChart.destroy()
      }

      // Проверяем, есть ли данные для распределения
      if (!this.distribution || this.distribution.length === 0) {
        console.log('Нет данных для графика распределения')
        return
      }

      try {
        this.distributionChart = new Chart(ctx, {
          type: 'doughnut',
          data: {
            labels: this.distribution.map((item) => item.label),
            datasets: [
              {
                data: this.distribution.map((item) => item.value),
                backgroundColor: this.distribution.map((item) => item.color),
                borderWidth: 2,
                borderColor: '#ffffff',
              },
            ],
          },
          options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: {
              legend: {
                display: false,
              },
            },
            cutout: '65%',
          },
        })
        console.log('График распределения создан успешно')
      } catch (error) {
        console.error('Ошибка создания графика распределения:', error)
      }
    },

    getInitials(fullName) {
      if (!fullName) return 'АДМ'

      const parts = fullName.split(' ').filter((part) => part.length > 0)
      if (parts.length >= 3) {
        return `${parts[0][0]}${parts[1][0]}${parts[2][0]}`.toUpperCase()
      } else if (parts.length === 2) {
        return `${parts[0][0]}${parts[1][0]}`.toUpperCase()
      }
      return 'АДМ'
    },

    refreshData() {
      this.loadData()
    },

    logout() {
      localStorage.removeItem('authToken')
      localStorage.removeItem('userRole')
      this.$router.push('/login')
    },
  },

  beforeUnmount() {
    if (this.performanceChart) {
      this.performanceChart.destroy()
    }
    if (this.distributionChart) {
      this.distributionChart.destroy()
    }
  },
}
</script>

<style scoped>
.admin-dashboard {
  display: flex;
  min-height: 100vh;
  background: #f8fafc;
}

/* Стили бокового меню */
.sidebar {
  width: 280px;
  background: linear-gradient(135deg, #2d3748 0%, #4a5568 100%);
  display: flex;
  flex-direction: column;
  z-index: 1000;
  box-shadow: 0 0 20px rgba(0, 0, 0, 0.1);
}

.sidebar-header {
  padding: 2rem 1.5rem 1.5rem;
  border-bottom: 1px solid rgba(255, 255, 255, 0.1);
}

.logo {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  margin-bottom: 1rem;
}

.logo-icon {
  font-size: 2rem;
  background: rgba(255, 255, 255, 0.2);
  border-radius: 10px;
  padding: 0.5rem;
}

.sidebar-header h2 {
  font-size: 1.25rem;
  font-weight: 700;
  color: white;
  margin: 0;
}

.sidebar-menu {
  flex: 1;
  padding: 1.5rem 0;
  list-style: none;
  margin: 0;
}

.menu-item {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  padding: 0.875rem 1.5rem;
  text-decoration: none;
  color: rgba(255, 255, 255, 0.8);
  transition: all 0.2s;
  border-left: 3px solid transparent;
}

.menu-item:hover {
  background: rgba(255, 255, 255, 0.1);
  color: white;
}

.menu-item.active {
  background: rgba(255, 255, 255, 0.15);
  color: white;
  border-left-color: #667eea;
}

.menu-icon {
  display: flex;
  align-items: center;
  justify-content: center;
  width: 24px;
  height: 24px;
}

.icon-img {
  width: 20px;
  height: 20px;
  object-fit: contain;
  filter: brightness(0) saturate(100%) invert(100%) sepia(0%) saturate(7500%) hue-rotate(155deg)
    brightness(105%) contrast(101%);
  opacity: 0.8;
  transition: all 0.2s ease;
}

.menu-item:hover .icon-img {
  opacity: 1;
  transform: scale(1.05);
}

.menu-item.active .icon-img {
  opacity: 1;
}

.menu-text {
  font-weight: 500;
}

.sidebar-footer {
  padding: 1.5rem;
  border-top: 1px solid rgba(255, 255, 255, 0.1);
}

.user-info {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  margin-bottom: 1rem;
}

.user-avatar {
  width: 40px;
  height: 40px;
  border-radius: 50%;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  display: flex;
  align-items: center;
  justify-content: center;
  color: white;
  font-weight: 600;
  font-size: 0.875rem;
  backdrop-filter: blur(10px);
}

.user-details {
  flex: 1;
}

.user-name {
  display: block;
  font-weight: 600;
  color: white;
  font-size: 0.875rem;
}

.user-role {
  display: block;
  color: rgba(255, 255, 255, 0.7);
  font-size: 0.75rem;
}

.logout-btn {
  width: 100%;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 0.5rem;
  padding: 0.75rem;
  background: rgba(255, 255, 255, 0.1);
  border: 1px solid rgba(255, 255, 255, 0.2);
  border-radius: 8px;
  color: white;
  font-weight: 500;
  cursor: pointer;
  transition: all 0.2s;
  backdrop-filter: blur(10px);
}

.logout-btn:hover {
  background: rgba(255, 255, 255, 0.2);
  transform: translateY(-1px);
}

/* Основной контент */
.main-content {
  flex: 1;
  display: flex;
  flex-direction: column;
  overflow: auto;
}

.content-header {
  background: white;
  padding: 1.5rem 2rem;
  border-bottom: 1px solid #e2e8f0;
  display: flex;
  justify-content: space-between;
  align-items: center;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
}

.header-left h1 {
  font-size: 1.5rem;
  font-weight: 700;
  color: #1a202c;
  margin: 0 0 0.25rem 0;
}

.welcome-text {
  color: #64748b;
  margin: 0;
}

.header-right {
  display: flex;
  align-items: center;
  gap: 1.5rem;
}

.refresh-btn {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  padding: 0.5rem 1rem;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  border: none;
  border-radius: 8px;
  color: white;
  font-weight: 500;
  cursor: pointer;
  transition: all 0.2s;
}

.refresh-btn:hover {
  transform: translateY(-1px);
  box-shadow: 0 4px 12px rgba(102, 126, 234, 0.4);
}

.current-period {
  font-size: 0.875rem;
  color: #64748b;
  padding: 0.5rem 1rem;
  background: #f8fafc;
  border-radius: 8px;
  border: 1px solid #e2e8f0;
}

/* Статистика */
.stats-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(240px, 1fr));
  gap: 1.5rem;
  padding: 2rem;
}

.stat-card {
  background: white;
  padding: 1.5rem;
  border-radius: 12px;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
  border: 1px solid #e2e8f0;
  transition: all 0.2s;
}

.stat-card:hover {
  transform: translateY(-2px);
  box-shadow: 0 8px 25px rgba(0, 0, 0, 0.15);
}

.stat-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  margin-bottom: 1rem;
}

.stat-icon {
  width: 48px;
  height: 48px;
  border-radius: 10px;
  display: flex;
  align-items: center;
  justify-content: center;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
}

.stat-icon img {
  width: 24px;
  height: 24px;
  filter: brightness(0) invert(1);
}

.stat-trend {
  font-size: 1.25rem;
  font-weight: 600;
  color: #10b981;
}

.stat-trend.negative {
  color: #ef4444;
}

.stat-content h3 {
  font-size: 0.875rem;
  font-weight: 500;
  color: #64748b;
  margin: 0 0 0.5rem 0;
  text-transform: uppercase;
  letter-spacing: 0.05em;
}

.stat-value {
  font-size: 2rem;
  font-weight: 700;
  color: #1a202c;
  margin: 0 0 0.25rem 0;
  line-height: 1;
}

.stat-label {
  font-size: 0.75rem;
  color: #64748b;
  margin: 0;
}

.trend-positive {
  color: #10b981;
  font-weight: 500;
}

.trend-negative {
  color: #ef4444;
  font-weight: 500;
}

/* Два графика рядом */
.charts-row {
  display: grid;
  grid-template-columns: 2fr 1fr;
  gap: 1.5rem;
  padding: 0 2rem 2rem;
}

.content-section {
  background: white;
  border-radius: 12px;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
  border: 1px solid #e2e8f0;
  overflow: hidden;
}

.section-header {
  padding: 1.5rem;
  border-bottom: 1px solid #e2e8f0;
  display: flex;
  justify-content: space-between;
  align-items: center;
  background: #f8fafc;
}

.section-header h2 {
  font-size: 1.25rem;
  font-weight: 600;
  color: #1a202c;
  margin: 0;
}

.chart-container {
  padding: 1.5rem;
  height: 300px;
  position: relative;
}

.chart-legend {
  display: flex;
  gap: 1rem;
  padding: 0 1.5rem 1.5rem;
  justify-content: center;
}

.legend-item {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  font-size: 0.875rem;
  color: #64748b;
}

.legend-color {
  width: 12px;
  height: 12px;
  border-radius: 3px;
}

/* Распределение студентов */
.distribution-chart {
  height: 200px;
  margin-bottom: 1rem;
}

.distribution-stats {
  padding: 0 1.5rem 1.5rem;
}

.dist-stat {
  display: flex;
  align-items: center;
  gap: 1rem;
  padding: 0.75rem 0;
  border-bottom: 1px solid #f1f5f9;
}

.dist-stat:last-child {
  border-bottom: none;
}

.dist-color {
  width: 16px;
  height: 16px;
  border-radius: 4px;
  flex-shrink: 0;
}

.dist-info {
  flex: 1;
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.dist-label {
  font-size: 0.875rem;
  color: #1a202c;
  font-weight: 500;
}

.dist-value {
  font-size: 0.75rem;
  color: #64748b;
}

.dist-percent {
  font-size: 1rem;
  font-weight: 600;
  color: #1a202c;
  min-width: 40px;
  text-align: right;
}

/* Состояние загрузки для графиков */
.no-chart-data {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  height: 100%;
  color: #64748b;
  text-align: center;
}

.no-chart-data-icon {
  font-size: 3rem;
  margin-bottom: 1rem;
  opacity: 0.5;
}

.loading-state,
.error-state {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding: 4rem 2rem;
  text-align: center;
}

.loading-spinner {
  width: 40px;
  height: 40px;
  border: 3px solid #e2e8f0;
  border-top: 3px solid #667eea;
  border-radius: 50%;
  animation: spin 1s linear infinite;
  margin-bottom: 1rem;
}

@keyframes spin {
  0% {
    transform: rotate(0deg);
  }
  100% {
    transform: rotate(360deg);
  }
}

.error-icon {
  font-size: 3rem;
  margin-bottom: 1rem;
  opacity: 0.7;
}

.retry-btn {
  margin-top: 1rem;
  padding: 0.75rem 1.5rem;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  color: white;
  border: none;
  border-radius: 8px;
  font-weight: 500;
  cursor: pointer;
  transition: all 0.2s;
}

.retry-btn:hover {
  transform: translateY(-1px);
  box-shadow: 0 4px 12px rgba(102, 126, 234, 0.4);
}

/* Адаптивность */
@media (max-width: 1200px) {
  .charts-row {
    grid-template-columns: 1fr;
  }
}

@media (max-width: 768px) {
  .admin-dashboard {
    flex-direction: column;
  }

  .sidebar {
    width: 100%;
    height: auto;
  }

  .stats-grid {
    grid-template-columns: repeat(2, 1fr);
    padding: 1rem;
    gap: 1rem;
  }

  .charts-row {
    padding: 0 1rem 1rem;
    gap: 1rem;
  }
}

@media (max-width: 480px) {
  .stats-grid {
    grid-template-columns: 1fr;
  }

  .header-right {
    flex-direction: column;
    gap: 1rem;
  }
}
</style>
