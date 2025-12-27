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
              <img
                src="@/icons/icons8-группа-пользователей-2-32.png"
                alt="Пользователи"
                class="icon-img"
              />
            </span>
            <span class="menu-text">Пользователи</span>
          </router-link>
        </li>
        <li>
          <router-link to="/admin/groups" class="menu-item" active-class="active">
            <span class="menu-icon">
              <img src="@/icons/icons8-graduation-cap-48.png" alt="Группы" class="icon-img" />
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
      <!-- Хлебные крошки -->
      <div class="breadcrumbs">
        <router-link to="/admin/dashboard">Главная</router-link>
        <span class="separator">/</span>
        <span class="current">Группы</span>
      </div>

      <!-- Заголовок и кнопки -->
      <div class="page-header">
        <div class="header-left">
          <h1>Управление группами</h1>
          <p class="subtitle">Все учебные группы системы</p>
        </div>
        <div class="header-right">
          <div class="header-stats">
            <div class="stat-item">
              <span class="stat-value">{{ groups.length }}</span>
              <span class="stat-label">Всего групп</span>
            </div>

            <div class="stat-item">
              <span class="stat-value">{{ uniqueFaculties }}</span>
              <span class="stat-label">Факультетов</span>
            </div>
          </div>
          <button @click="showAddGroupModal = true" class="add-group-btn">
            <span class="btn-icon">+</span>
            Добавить группу
          </button>
        </div>
      </div>

      <!-- Фильтры и поиск -->
      <div class="filters-section">
        <div class="search-box">
          <input
            type="text"
            v-model="searchQuery"
            placeholder="Поиск по названию группы или факультету..."
            class="search-input"
          />
          <span class="search-icon"></span>
        </div>

        <div class="filter-controls">
          <select v-model="selectedFaculty" class="filter-select">
            <option value="all">Все факультеты</option>
            <option v-for="faculty in availableFaculties" :key="faculty" :value="faculty">
              {{ faculty }}
            </option>
          </select>

          <select v-model="selectedCourse" class="filter-select">
            <option value="all">Все курсы</option>
            <option v-for="course in availableCourses" :key="course" :value="course">
              {{ course }} курс
            </option>
          </select>

          <button @click="resetFilters" class="reset-btn">Сбросить фильтры</button>
        </div>
      </div>

      <!-- Таблица групп -->
      <div class="groups-table-container">
        <div class="table-responsive">
          <table class="groups-table">
            <thead>
              <tr>
                <th>Название группы</th>
                <th>Факультет</th>
                <th>Курс</th>
                <th>Кол-во студентов</th>
                <th>Дата создания</th>
                <th>Действия</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="group in filteredGroups" :key="getGroupId(group)">
                <td>
                  <div class="group-info">
                    <div class="group-icon">
                      <span class="menu-icon">
                        <img
                          src="@/icons/icons8-graduation-cap-48.png"
                          alt="Предметы"
                          class="icon-img"
                        />
                      </span>
                    </div>
                    <div class="group-details">
                      <span class="group-name">{{ group.name || group.groupName }}</span>
                    </div>
                  </div>
                </td>
                <td>
                  <span class="faculty-badge">{{ group.facultyName || 'Не указан' }}</span>
                </td>
                <td>
                  <span class="course-badge"
                    >{{ group.courseNumber || group.course || 1 }} курс</span
                  >
                </td>
                <td>
                  <div class="students-count">
                    <span class="count-value">{{ group.studentCount || 0 }}</span>
                    <span class="count-label">студентов</span>
                  </div>
                </td>
                <td>
                  <span class="date-created">
                    {{ formatDate(group.createdAt || group.createdDate) }}
                  </span>
                </td>
                <td>
                  <div class="action-buttons">
                    <button @click="editGroup(group)" class="action-btn edit" title="Редактировать">
                      <span class="logo-icon">
                        <img src="@/icons/icons8-карандаш-24.png" class="icon-png" />
                      </span>
                    </button>
                    <button
                      @click="viewGroupStudents(group)"
                      class="action-btn view"
                      title="Просмотреть студентов"
                    >
                      👥
                    </button>
                    <button @click="confirmDelete(group)" class="action-btn delete" title="Удалить">
                      <span class="logo-icon">
                        <img src="@/icons/icons8-мусорка-24.png" class="icon-png" />
                      </span>
                    </button>
                  </div>
                </td>
              </tr>
            </tbody>
          </table>
        </div>

        <!-- Сообщение если нет данных -->
        <div v-if="filteredGroups.length === 0" class="no-data">
          <div class="no-data-icon">🎓</div>
          <h3>Группы не найдены</h3>
          <p>Попробуйте изменить параметры поиска или фильтры</p>
        </div>
      </div>

      <!-- Модальное окно добавления группы -->
      <div v-if="showAddGroupModal" class="modal-overlay" @click="showAddGroupModal = false">
        <div class="modal-content" @click.stop>
          <div class="modal-header">
            <h2>Добавить новую группу</h2>
            <button @click="showAddGroupModal = false" class="modal-close">×</button>
          </div>
          <div class="modal-body">
            <div class="form-row">
              <div class="form-group">
                <label>Название группы *</label>
                <input v-model="newGroup.name" type="text" placeholder="Например: 15АСУ1" />
              </div>
              <div class="form-group">
                <label>Факультет *</label>
                <select v-model="newGroup.facultyName">
                  <option value="">Выберите факультет</option>
                  <option
                    v-for="faculty in faculties"
                    :key="faculty.iD_faculty"
                    :value="faculty.name"
                  >
                    {{ faculty.name }}
                  </option>
                </select>
                <small v-if="loadingFaculties">Загрузка факультетов...</small>
              </div>
              <div class="form-group">
                <label>Курс *</label>
                <select v-model="newGroup.courseNumber">
                  <option value="1">1 курс</option>
                  <option value="2">2 курс</option>
                  <option value="3">3 курс</option>
                  <option value="4">4 курс</option>
                  <option value="5">5 курс</option>
                  <option value="6">6 курс</option>
                </select>
              </div>
            </div>
          </div>
          <div class="modal-footer">
            <button @click="showAddGroupModal = false" class="modal-btn cancel">Отмена</button>
            <button @click="addNewGroup" class="modal-btn save">Сохранить</button>
          </div>
        </div>
      </div>

      <!-- Модальное окно редактирования группы -->
      <div v-if="editingGroup" class="modal-overlay" @click="cancelEdit">
        <div class="modal-content" @click.stop>
          <div class="modal-header">
            <h2>Редактировать группу</h2>
            <button @click="cancelEdit" class="modal-close">×</button>
          </div>
          <div class="modal-body">
            <div class="form-row">
              <div class="form-group">
                <label>Название группы *</label>
                <input v-model="editingGroup.name" type="text" />
              </div>
              <div class="form-group">
                <label>Факультет *</label>
                <select v-model="editingGroup.facultyName">
                  <option value="">Выберите факультет</option>
                  <option
                    v-for="faculty in faculties"
                    :key="faculty.iD_faculty"
                    :value="faculty.name"
                  >
                    {{ faculty.name }} (ID: {{ faculty.iD_faculty }})
                  </option>
                </select>
                <small v-if="loadingFaculties">Загрузка факультетов...</small>
              </div>
              <div class="form-group">
                <label>Курс *</label>
                <select v-model="editingGroup.courseNumber">
                  <option value="1">1 курс</option>
                  <option value="2">2 курс</option>
                  <option value="3">3 курс</option>
                  <option value="4">4 курс</option>
                  <option value="5">5 курс</option>
                  <option value="6">6 курс</option>
                </select>
              </div>
            </div>
          </div>
          <div class="modal-footer">
            <button @click="cancelEdit" class="modal-btn cancel">Отмена</button>
            <button @click="saveEdit" class="modal-btn save">Сохранить изменения</button>
          </div>
        </div>
      </div>

      <!-- Модальное окно студентов группы -->
      <div v-if="viewingGroup" class="modal-overlay" @click="closeStudentsModal">
        <div class="modal-content wide-modal" @click.stop>
          <div class="modal-header">
            <h2>Студенты группы: {{ viewingGroup.name || viewingGroup.groupName }}</h2>
            <button @click="closeStudentsModal" class="modal-close">×</button>
          </div>
          <div class="modal-body">
            <div v-if="groupStudents.length === 0" class="no-students">
              <div class="no-students-icon">👤</div>
              <h3>В этой группе нет студентов</h3>
              <p>Добавьте студентов через панель управления пользователями</p>
            </div>

            <div v-else class="students-list">
              <div
                class="student-item"
                v-for="student in groupStudents"
                :key="student.iD_student || student.id"
              >
                <div class="student-avatar">
                  {{ getInitials(student.fullName) }}
                </div>
                <div class="student-info">
                  <span class="student-name">{{ student.fullName }}</span>
                  <span class="student-email">{{ student.email }}</span>
                </div>
              </div>
            </div>
          </div>
          <div class="modal-footer">
            <button @click="closeStudentsModal" class="modal-btn cancel">Закрыть</button>
          </div>
        </div>
      </div>

      <!-- Уведомления -->
      <div v-if="notification.show" class="notification" :class="notification.type">
        {{ notification.message }}
      </div>
    </main>
  </div>
</template>

<script>
import api from '@/services/api'

export default {
  name: 'AdminGroups',
  data() {
    return {
      loading: false,
      adminData: {
        name: 'Администратор Системы',
      },
      groups: [],
      groupStudents: [],

      // Фильтры
      searchQuery: '',
      selectedFaculty: 'all',
      selectedCourse: 'all',

      // Пагинация
      currentPage: 1,
      pageSize: 10,

      // Модальные окна
      showAddGroupModal: false,
      editingGroup: null,
      viewingGroup: null,

      // Новая группа
      newGroup: {
        name: '',
        facultyName: '',
        courseNumber: '1',
      },

      // Уведомления
      notification: {
        show: false,
        message: '',
        type: 'success',
      },

      // Факультеты
      faculties: [], // Массив факультетов [{iD_faculty, name, ...}]
      loadingFaculties: false,
      coursesList: [], // Массив курсов [{iD_course, courseNumber, ...}]
      loadingCourses: false,
    }
  },

  computed: {
    filteredGroups() {
      let filtered = this.groups

      // Поиск
      if (this.searchQuery) {
        const query = this.searchQuery.toLowerCase()
        filtered = filtered.filter(
          (group) =>
            (group.name && group.name.toLowerCase().includes(query)) ||
            (group.groupName && group.groupName.toLowerCase().includes(query)) ||
            (group.facultyName && group.facultyName.toLowerCase().includes(query)),
        )
      }

      // Фильтр по факультету
      if (this.selectedFaculty !== 'all') {
        filtered = filtered.filter((group) => group.facultyName === this.selectedFaculty)
      }

      // Фильтр по курсу
      if (this.selectedCourse !== 'all') {
        filtered = filtered.filter(
          (group) =>
            String(group.courseNumber) === String(this.selectedCourse) ||
            String(group.course) === String(this.selectedCourse),
        )
      }

      return filtered
    },

    availableFaculties() {
      // Используем названия из загруженных факультетов
      return this.faculties.map((f) => f.name).sort()
    },

    availableCourses() {
      // Используем номера курсов из списка
      if (this.coursesList.length > 0) {
        return this.coursesList
          .map((c) => c.courseNumber || c.course || c.number)
          .filter((c) => c !== undefined && c !== null)
          .sort((a, b) => a - b)
      }

      // Если нет списка курсов, используем из групп
      const courses = new Set()
      this.groups.forEach((group) => {
        const course = group.courseNumber || group.course
        if (course) {
          courses.add(course)
        }
      })
      return Array.from(courses).sort((a, b) => a - b)
    },

    totalStudents() {
      return this.groups.reduce((total, group) => {
        return total + (group.studentCount || 0)
      }, 0)
    },

    uniqueFaculties() {
      return this.availableFaculties.length
    },

    totalPages() {
      return Math.ceil(this.filteredGroups.length / this.pageSize)
    },

    visiblePages() {
      const pages = []
      const total = this.totalPages
      const current = this.currentPage

      if (total <= 7) {
        for (let i = 1; i <= total; i++) pages.push(i)
      } else {
        if (current <= 4) {
          pages.push(1, 2, 3, 4, 5, '...', total)
        } else if (current >= total - 3) {
          pages.push(1, '...', total - 4, total - 3, total - 2, total - 1, total)
        } else {
          pages.push(1, '...', current - 1, current, current + 1, '...', total)
        }
      }

      return pages.filter((page) => page !== '...')
    },

    showEllipsis() {
      return this.totalPages > 7
    },
  },

  async mounted() {
    await this.loadFaculties() // Сначала загружаем факультеты
    await this.loadData()
    this.loadAdminData()
  },

  methods: {
    loadAdminData() {
      const userData = localStorage.getItem('userData')
      if (userData) {
        try {
          this.adminData = JSON.parse(userData)
        } catch (e) {
          console.error('Error parsing user data:', e)
        }
      }
    },
    async loadCourses() {
      try {
        this.loadingCourses = true
        const response = await api.get('/api/Courses')
        this.coursesList = response.data || []
        console.log('Загружено курсов:', this.coursesList.length)
        console.log('Пример курса:', this.coursesList[0])
      } catch (error) {
        console.error('Ошибка загрузки курсов:', error)
        this.coursesList = []
      } finally {
        this.loadingCourses = false
      }
    },
    async loadFaculties() {
      try {
        this.loadingFaculties = true
        const response = await api.get('/api/Faculties')
        this.faculties = response.data || []
        console.log('Загружено факультетов:', this.faculties.length)
        console.log('Пример факультета:', this.faculties[0])
      } catch (error) {
        console.error('Ошибка загрузки факультетов:', error)
        this.faculties = []
      } finally {
        this.loadingFaculties = false
      }
    },

    async loadData() {
      try {
        this.loading = true

        // Загружаем группы
        const response = await api.get('/api/Groups')
        console.log('Загруженные группы (полная структура):', response.data)

        // Проверим первую группу
        if (response.data.length > 0) {
          console.log('Структура первой группы:')
          Object.keys(response.data[0]).forEach((key) => {
            console.log(`  ${key}: ${response.data[0][key]} (тип: ${typeof response.data[0][key]})`)
          })
        }

        // Обрабатываем данные групп
        this.groups = response.data.map((group) => ({
          ...group,
          // Нормализуем названия полей
          name: group.name || group.groupName,
          facultyName: group.facultyName || group.faculty,
          courseNumber: group.courseNumber || group.course,
          studentCount: group.studentCount || 0,
        }))

        // Загружаем количество студентов для каждой группы
        await this.loadStudentCounts()

        console.log(`Загружено ${this.groups.length} групп`)
      } catch (error) {
        console.error('Ошибка загрузки групп:', error)
        this.showNotification('Ошибка загрузки групп', 'error')
      } finally {
        this.loading = false
      }
    },

    async loadStudentCounts() {
      try {
        // Параллельно загружаем студентов для каждой группы
        const promises = this.groups.map(async (group) => {
          try {
            const groupId = this.getGroupId(group)
            const response = await api.get(`/api/Students/by-group/${groupId}`)

            // 🔴 ФИЛЬТРУЕМ ТОЛЬКО АКТИВНЫХ СТУДЕНТОВ
            const activeStudents = (response.data || []).filter((student) => !student.isDeleted)

            return {
              groupId: groupId,
              count: activeStudents.length,
            }
          } catch (error) {
            console.error(`Ошибка загрузки студентов группы ${this.getGroupId(group)}:`, error)
            return {
              groupId: this.getGroupId(group),
              count: 0,
            }
          }
        })

        const results = await Promise.all(promises)

        // Обновляем количество студентов в группах
        results.forEach((result) => {
          const groupIndex = this.groups.findIndex((g) => this.getGroupId(g) === result.groupId)
          if (groupIndex !== -1) {
            this.groups[groupIndex].studentCount = result.count
          }
        })
      } catch (error) {
        console.error('Ошибка загрузки количества студентов:', error)
      }
    },

    getGroupId(group) {
      // Получаем ID группы из разных возможных полей
      const possibleIds = [
        group.iD_group,
        group.ID_group,
        group.id,
        group.groupId,
        group.GroupId,
        group.GroupID,
      ]

      const foundId = possibleIds.find(
        (id) => id !== undefined && id !== null && id !== '' && !isNaN(Number(id)),
      )

      return foundId
    },

    getInitials(fullName) {
      if (!fullName) return '??'
      const parts = fullName.split(' ').filter((p) => p.length > 0)
      if (parts.length >= 3) {
        return `${parts[0][0]}${parts[1][0]}${parts[2][0]}`.toUpperCase()
      } else if (parts.length === 2) {
        return `${parts[0][0]}${parts[1][0]}`.toUpperCase()
      }
      return parts[0].substring(0, 2).toUpperCase()
    },

    formatDate(dateString) {
      if (!dateString) return 'Не указана'
      try {
        return new Date(dateString).toLocaleDateString('ru-RU')
      } catch {
        return dateString
      }
    },

    editGroup(group) {
      console.log('=== РЕДАКТИРУЕМ ГРУППУ ===')
      console.log('Исходные данные группы:', group)
      console.log('ID группы (getGroupId):', this.getGroupId(group))
      console.log('Все доступные поля:', Object.keys(group))

      // Создаем копию с нормализованными полями
      this.editingGroup = {
        ...group,
        // Нормализуем названия полей
        name: group.name || group.groupName,
        facultyName: group.facultyName || group.faculty,
        courseNumber: group.courseNumber || group.course || '1',
      }

      console.log('Данные для редактирования:', this.editingGroup)
    },

    async saveEdit() {
      try {
        console.log('=== СОХРАНЕНИЕ ГРУППЫ ===')
        console.log('Данные для сохранения:', this.editingGroup)

        // Получаем ID группы
        const groupId = this.getGroupId(this.editingGroup)
        console.log('ID группы:', groupId)

        if (!groupId) {
          this.showNotification('Ошибка: не найден ID группы', 'error')
          return
        }

        // 1. Находим ID факультета
        const facultyName = this.editingGroup.facultyName
        console.log('Ищем факультет по названию:', facultyName)

        const faculty = this.faculties.find(
          (f) => f.name === facultyName || f.facultyName === facultyName,
        )

        if (!faculty) {
          console.error('Факультет не найден в списке:', facultyName)
          this.showNotification(`Ошибка: факультет "${facultyName}" не найден`, 'error')
          return
        }

        const facultyId = faculty.iD_faculty
        console.log('Найден ID факультета:', facultyId)

        // 2. 🔴 Теперь находим ID курса
        const courseNumber = this.editingGroup.courseNumber
        console.log('Ищем курс по номеру:', courseNumber)

        // Ищем курс в списке
        let courseId = null

        // Вариант 1: Ищем по courseNumber
        const course = this.coursesList.find(
          (c) =>
            c.courseNumber === Number(courseNumber) ||
            c.course === Number(courseNumber) ||
            c.number === Number(courseNumber),
        )

        if (course) {
          courseId = course.iD_course || course.ID_course || course.id
          console.log('Найден курс в списке:', course, 'ID:', courseId)
        } else {
          // Вариант 2: Если курс не найден, пробуем создать или использовать по умолчанию
          console.log('Курс не найден в списке. Пробуем использовать номер как ID')

          // 🔴 ВРЕМЕННО: Используем номер курса как ID (нужно уточнить у backend)
          // Или пробуем получить курсы из другого endpoint
          try {
            // Пробуем endpoint для одного курса
            const courseResponse = await api.get(`/api/Courses/${courseNumber}`)
            if (courseResponse.data) {
              courseId = courseResponse.data.iD_course || courseResponse.data.ID_course
              console.log('Получен курс с сервера:', courseResponse.data, 'ID:', courseId)
            }
          } catch (courseError) {
            console.log('Не удалось получить курс с сервера:', courseError.message)

            // 🔴 ВРЕМЕННО: Используем номер курса (это может быть неправильно!)
            // Спросите у backend-разработчика, какой ID курса нужно использовать
            courseId = Number(courseNumber) // ⚠️ Это предположение!
            console.log('Используем номер курса как ID:', courseId)
          }
        }

        if (!courseId) {
          this.showNotification(`Ошибка: не найден ID курса для "${courseNumber} курс"`, 'error')
          return
        }

        // 🔴 ПРАВИЛЬНЫЕ ДАННЫЕ ДЛЯ ОТПРАВКИ
        const groupData = {
          name: this.editingGroup.name,
          iD_faculty: facultyId, // 🔴 ID факультета
          iD_course: courseId, // 🔴 ID курса
        }

        console.log('Отправляемые данные на сервер:', groupData)
        console.log('URL запроса:', `/api/Groups/${groupId}`)

        // Отправляем PUT запрос
        const response = await api.put(`/api/Groups/${groupId}`, groupData)
        console.log('Ответ от сервера:', response.data)

        // Обновляем локальный массив
        const index = this.groups.findIndex((g) => this.getGroupId(g) === groupId)
        if (index !== -1) {
          this.groups.splice(index, 1, {
            ...this.editingGroup,
            ...response.data,
            facultyName: facultyName,
            courseNumber: courseNumber, // Сохраняем номер для отображения
          })
        }

        this.showNotification('Группа успешно обновлена', 'success')
        this.cancelEdit()
      } catch (error) {
        console.error('Полная ошибка обновления группы:', error)

        if (error.response) {
          console.error('Данные ошибки:', error.response.data)
          console.error('Статус ошибки:', error.response.status)
          console.error('URL запроса:', error.config?.url)
          console.error('Отправленные данные:', error.config?.data)

          // Проверяем тип ошибки
          const errorMessage = JSON.stringify(error.response.data).toLowerCase()
          if (errorMessage.includes('faculty') || errorMessage.includes('foreign')) {
            this.showNotification('Ошибка: неверный ID факультета', 'error')
          } else if (errorMessage.includes('course') || errorMessage.includes('курс')) {
            this.showNotification('Ошибка: неверный ID курса', 'error')
          }
        }

        this.showNotification('Ошибка обновления группы', 'error')
      }
    },

    cancelEdit() {
      this.editingGroup = null
    },

    async viewGroupStudents(group) {
      try {
        this.viewingGroup = group
        const groupId = this.getGroupId(group)

        const response = await api.get(`/api/Students/by-group/${groupId}`)

        // 🔴 ФИЛЬТРУЕМ ТОЛЬКО АКТИВНЫХ СТУДЕНТОВ
        const activeStudents = (response.data || []).filter((student) => !student.isDeleted)

        this.groupStudents = activeStudents.map((student) => ({
          ...student,
          fullName:
            student.fullName ||
            `${student.lastName || ''} ${student.firstName || ''} ${student.middleName || ''}`.trim(),
        }))

        console.log(`Загружено ${this.groupStudents.length} активных студентов группы`)
      } catch (error) {
        console.error('Ошибка загрузки студентов группы:', error)
        this.groupStudents = []
        this.showNotification('Ошибка загрузки студентов группы', 'error')
      }
    },

    closeStudentsModal() {
      this.viewingGroup = null
      this.groupStudents = []
    },

    async addNewGroup() {
      try {
        // Проверяем обязательные поля
        if (!this.newGroup.name || !this.newGroup.facultyName || !this.newGroup.courseNumber) {
          this.showNotification('Заполните все обязательные поля', 'error')
          return
        }

        // 1. Находим ID факультета
        const faculty = this.faculties.find((f) => f.name === this.newGroup.facultyName)
        if (!faculty) {
          this.showNotification('Ошибка: факультет не найден', 'error')
          return
        }

        // 2. Находим ID курса
        const courseNumber = this.newGroup.courseNumber
        let courseId = null

        // Ищем курс в списке
        const course = this.coursesList.find(
          (c) => c.courseNumber === Number(courseNumber) || c.course === Number(courseNumber),
        )

        if (course) {
          courseId = course.iD_course || course.ID_course || course.id
        } else {
          // 🔴 ВРЕМЕННО: Используем номер курса как ID
          courseId = Number(courseNumber)
          console.log('Курс не найден, используем номер как ID:', courseId)
        }

        if (!courseId) {
          this.showNotification('Ошибка: не найден ID курса', 'error')
          return
        }

        // Подготавливаем данные
        const groupData = {
          name: this.newGroup.name,
          iD_faculty: faculty.iD_faculty, // 🔴 ID факультета
          iD_course: courseId, // 🔴 ID курса
        }

        console.log('Добавляем новую группу:', groupData)

        // Отправляем POST запрос
        const response = await api.post('/api/Groups', groupData)
        console.log('Ответ сервера:', response.data)

        // Добавляем группу в список
        this.groups.push({
          ...response.data,
          facultyName: this.newGroup.facultyName,
          courseNumber: courseNumber,
          studentCount: 0,
        })

        this.showNotification('Группа успешно добавлена', 'success')
        this.resetNewGroupForm()
        this.showAddGroupModal = false
      } catch (error) {
        console.error('Ошибка добавления группы:', error)

        if (error.response) {
          console.error('Данные ошибки:', error.response.data)
        }

        this.showNotification('Ошибка добавления группы', 'error')
      }
    },

    resetNewGroupForm() {
      this.newGroup = {
        name: '',
        facultyName: '',
        courseNumber: '1',
      }
    },

    async confirmDelete(group) {
      const groupName = group.name || group.groupName
      if (confirm(`Вы уверены, что хотите удалить группу "${groupName}"?`)) {
        await this.deleteGroup(group)
      }
    },

    async deleteGroup(group) {
      try {
        const groupId = this.getGroupId(group)
        const groupName = group.name || group.groupName

        if (!groupId) {
          this.showNotification('Ошибка: не найден ID группы', 'error')
          return
        }

        console.log('Удаляем группу с ID:', groupId, 'Название:', groupName)

        // Используем мягкое удаление, если endpoint существует
        try {
          await api.delete(`/api/Groups/soft/${groupId}`)
        } catch (softError) {
          // Если endpoint не найден, используем обычное удаление
          if (softError.response?.status === 404) {
            await api.delete(`/api/Groups/${groupId}`)
          } else {
            throw softError
          }
        }

        // Убираем группу из списка
        this.groups = this.groups.filter((g) => this.getGroupId(g) !== groupId)

        this.showNotification(`Группа "${groupName}" удалена`, 'success')
      } catch (error) {
        console.error('Ошибка удаления группы:', error)

        if (error.response) {
          console.error('Данные ошибки:', error.response.data)
          console.error('Статус ошибки:', error.response.status)
        }

        this.showNotification('Ошибка удаления группы', 'error')
      }
    },

    resetFilters() {
      this.searchQuery = ''
      this.selectedFaculty = 'all'
      this.selectedCourse = 'all'
      this.currentPage = 1
    },

    prevPage() {
      if (this.currentPage > 1) this.currentPage--
    },

    nextPage() {
      if (this.currentPage < this.totalPages) this.currentPage++
    },

    goToPage(page) {
      this.currentPage = page
    },

    logout() {
      localStorage.removeItem('authToken')
      localStorage.removeItem('userRole')
      localStorage.removeItem('userData')
      this.$router.push('/login')
    },

    showNotification(message, type = 'success') {
      this.notification = {
        show: true,
        message,
        type,
      }

      setTimeout(() => {
        this.notification.show = false
      }, 3000)
    },
  },
}
</script>
<style scoped>
/* Стили бокового меню и основного контента такие же как в Users.vue */
.admin-dashboard {
  display: flex;
  min-height: 100vh;
  background: #f8fafc;
}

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
  padding: 2rem;
}

.breadcrumbs {
  margin-bottom: 1.5rem;
  font-size: 0.875rem;
  color: #64748b;
}

.breadcrumbs a {
  color: #667eea;
  text-decoration: none;
}

.breadcrumbs a:hover {
  text-decoration: underline;
}

.separator {
  margin: 0 0.5rem;
}

.page-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  margin-bottom: 2rem;
}

.header-left h1 {
  font-size: 1.75rem;
  font-weight: 700;
  color: #1a202c;
  margin-bottom: 0.5rem;
}

.subtitle {
  color: #64748b;
  margin: 0;
}

.header-right {
  display: flex;
  align-items: center;
  gap: 2rem;
}

.header-stats {
  display: flex;
  gap: 1.5rem;
}

.stat-item {
  text-align: center;
}

.stat-value {
  display: block;
  font-size: 1.5rem;
  font-weight: 700;
  color: #1a202c;
  margin-bottom: 0.25rem;
}

.stat-label {
  display: block;
  font-size: 0.75rem;
  color: #64748b;
  text-transform: uppercase;
  letter-spacing: 0.05em;
}

.add-group-btn {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  padding: 0.75rem 1.5rem;
  background: linear-gradient(135deg, #10b981 0%, #059669 100%);
  color: white;
  border: none;
  border-radius: 8px;
  font-weight: 500;
  cursor: pointer;
  transition: all 0.2s;
}

.add-group-btn:hover {
  transform: translateY(-2px);
  box-shadow: 0 4px 12px rgba(16, 185, 129, 0.4);
}

.btn-icon {
  font-size: 1.25rem;
}

.filters-section {
  background: white;
  padding: 1.5rem;
  border-radius: 12px;
  margin-bottom: 1.5rem;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
}

.search-box {
  position: relative;
  margin-bottom: 1rem;
}

.search-input {
  width: 100%;
  padding: 0.875rem 1rem 0.875rem 3rem;
  border: 1px solid #e2e8f0;
  border-radius: 8px;
  font-size: 0.875rem;
  transition: all 0.2s;
}

.search-input:focus {
  outline: none;
  border-color: #667eea;
  box-shadow: 0 0 0 3px rgba(102, 126, 234, 0.1);
}

.search-icon {
  position: absolute;
  left: 1rem;
  top: 50%;
  transform: translateY(-50%);
  color: #94a3b8;
}

.filter-controls {
  display: flex;
  gap: 1rem;
  align-items: center;
}

.filter-select {
  padding: 0.5rem 1rem;
  border: 1px solid #e2e8f0;
  border-radius: 6px;
  background: white;
  color: #1a202c;
  font-size: 0.875rem;
  cursor: pointer;
  min-width: 150px;
}

.reset-btn {
  padding: 0.5rem 1rem;
  background: #f1f5f9;
  border: 1px solid #e2e8f0;
  border-radius: 6px;
  color: #64748b;
  font-size: 0.875rem;
  cursor: pointer;
  transition: all 0.2s;
}

.reset-btn:hover {
  background: #e2e8f0;
}

.groups-table-container {
  background: white;
  border-radius: 12px;
  overflow: hidden;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
  margin-bottom: 1.5rem;
  flex: 1;
}

.table-responsive {
  overflow-x: auto;
  max-height: calc(100vh - 400px);
  overflow-y: auto;
}

.groups-table {
  width: 100%;
  border-collapse: collapse;
  min-width: 1000px;
}

.groups-table th {
  background: #f8fafc;
  padding: 1rem;
  text-align: left;
  font-size: 0.75rem;
  font-weight: 600;
  color: #64748b;
  text-transform: uppercase;
  letter-spacing: 0.05em;
  border-bottom: 1px solid #e2e8f0;
  position: sticky;
  top: 0;
  z-index: 10;
}

.groups-table td {
  padding: 1rem;
  border-bottom: 1px solid #f1f5f9;
  vertical-align: middle;
}

.groups-table tr:hover td {
  background: #f8fafc;
}

.group-info {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  min-width: 200px;
}

.group-icon {
  width: 40px;
  height: 40px;
  border-radius: 50%;
  background: linear-gradient(135deg, #8b5cf6 0%, #7c3aed 100%);
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 1.25rem;
  color: white;
  flex-shrink: 0;
}

.group-details {
  display: flex;
  flex-direction: column;
}

.group-name {
  font-weight: 600;
  color: #1a202c;
  margin-bottom: 0.25rem;
  font-size: 1rem;
}

.group-id {
  font-size: 0.75rem;
  color: #64748b;
}

.faculty-badge {
  padding: 0.375rem 0.75rem;
  background: #dbeafe;
  border-radius: 20px;
  font-size: 0.75rem;
  font-weight: 600;
  color: #1e40af;
  display: inline-block;
  min-width: 80px;
  text-align: center;
}

.course-badge {
  padding: 0.375rem 0.75rem;
  background: #fef3c7;
  border-radius: 20px;
  font-size: 0.75rem;
  font-weight: 600;
  color: #92400e;
  display: inline-block;
  min-width: 70px;
  text-align: center;
}

.students-count {
  display: flex;
  align-items: center;
  gap: 0.5rem;
}

.count-value {
  font-size: 1.25rem;
  font-weight: 700;
  color: #1a202c;
}

.count-label {
  font-size: 0.875rem;
  color: #64748b;
}

.date-created {
  font-size: 0.875rem;
  color: #64748b;
  min-width: 100px;
  display: inline-block;
}

.action-buttons {
  display: flex;
  gap: 0.5rem;
  min-width: 140px;
}

.action-btn {
  width: 36px;
  height: 36px;
  border: none;
  border-radius: 6px;
  background: #f1f5f9;
  color: #64748b;
  cursor: pointer;
  transition: all 0.2s;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 1.1rem;
  flex-shrink: 0;
}

.action-btn:hover {
  transform: translateY(-1px);
}

.action-btn.edit:hover {
  background: #dbeafe;
  color: #1e40af;
}

.action-btn.view:hover {
  background: #dcfce7;
  color: #166534;
}

.action-btn.delete:hover {
  background: #fee2e2;
  color: #991b1b;
}

.no-data {
  text-align: center;
  padding: 4rem 2rem;
  color: #64748b;
}

.no-data-icon {
  font-size: 3rem;
  margin-bottom: 1rem;
  opacity: 0.5;
}

.no-data h3 {
  margin-bottom: 0.5rem;
  color: #475569;
}

.pagination {
  display: flex;
  justify-content: center;
  align-items: center;
  gap: 1rem;
  padding: 1.5rem;
  background: white;
  border-radius: 12px;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
}

.page-btn {
  padding: 0.5rem 1rem;
  background: #f1f5f9;
  border: 1px solid #e2e8f0;
  border-radius: 6px;
  color: #475569;
  cursor: pointer;
  transition: all 0.2s;
}

.page-btn:hover:not(:disabled) {
  background: #e2e8f0;
}

.page-btn:disabled {
  opacity: 0.5;
  cursor: not-allowed;
}

.page-numbers {
  display: flex;
  gap: 0.5rem;
}

.page-number {
  width: 40px;
  height: 40px;
  display: flex;
  align-items: center;
  justify-content: center;
  border-radius: 6px;
  cursor: pointer;
  transition: all 0.2s;
  color: #475569;
  font-size: 0.875rem;
}

.page-number:hover {
  background: #f1f5f9;
}

.page-number.active {
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  color: white;
}

.ellipsis {
  display: flex;
  align-items: center;
  padding: 0 0.5rem;
  color: #94a3b8;
}

/* Модальные окна */
.modal-overlay {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background: rgba(0, 0, 0, 0.5);
  display: flex;
  align-items: center;
  justify-content: center;
  z-index: 1000;
}

.modal-content {
  background: white;
  border-radius: 12px;
  width: 90%;
  max-width: 500px;
  max-height: 90vh;
  overflow-y: auto;
  box-shadow: 0 20px 25px -5px rgba(0, 0, 0, 0.1);
}

.wide-modal {
  max-width: 800px;
}

.modal-header {
  padding: 1.5rem;
  border-bottom: 1px solid #e2e8f0;
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.modal-header h2 {
  font-size: 1.25rem;
  font-weight: 600;
  color: #1a202c;
  margin: 0;
}

.modal-close {
  background: none;
  border: none;
  font-size: 1.5rem;
  color: #64748b;
  cursor: pointer;
  padding: 0;
  width: 30px;
  height: 30px;
  display: flex;
  align-items: center;
  justify-content: center;
}

.modal-close:hover {
  color: #1a202c;
}

.modal-body {
  padding: 1.5rem;
}

.form-row {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 1rem;
  margin-bottom: 1rem;
}

.form-group {
  margin-bottom: 1.5rem;
}

.form-group label {
  display: block;
  font-size: 0.875rem;
  font-weight: 500;
  color: #374151;
  margin-bottom: 0.5rem;
}

.form-group input,
.form-group select {
  width: 100%;
  padding: 0.625rem 0.75rem;
  border: 1px solid #d1d5db;
  border-radius: 0.375rem;
  font-size: 0.875rem;
  transition: all 0.2s;
}

.form-group input:focus,
.form-group select:focus {
  outline: none;
  border-color: #667eea;
  box-shadow: 0 0 0 3px rgba(102, 126, 234, 0.1);
}

.modal-footer {
  padding: 1.5rem;
  border-top: 1px solid #e2e8f0;
  display: flex;
  justify-content: flex-end;
  gap: 0.75rem;
}

.modal-btn {
  padding: 0.625rem 1.25rem;
  border-radius: 0.375rem;
  font-size: 0.875rem;
  font-weight: 500;
  cursor: pointer;
  transition: all 0.2s;
  border: none;
}

.modal-btn.cancel {
  background: #f3f4f6;
  color: #374151;
}

.modal-btn.cancel:hover {
  background: #e5e7eb;
}

.modal-btn.save {
  background: #667eea;
  color: white;
}

.modal-btn.save:hover {
  background: #5a67d8;
}

/* Стили для списка студентов в модальном окне */
.no-students {
  text-align: center;
  padding: 3rem 2rem;
  color: #64748b;
}

.no-students-icon {
  font-size: 3rem;
  margin-bottom: 1rem;
  opacity: 0.5;
}

.no-students h3 {
  margin-bottom: 0.5rem;
  color: #475569;
}

.students-list {
  display: flex;
  flex-direction: column;
  gap: 0.75rem;
  max-height: 400px;
  overflow-y: auto;
}

.student-item {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  padding: 0.75rem;
  background: #f8fafc;
  border-radius: 8px;
  transition: all 0.2s;
}

.student-item:hover {
  background: #f1f5f9;
}

.student-avatar {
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
  flex-shrink: 0;
}

.student-info {
  display: flex;
  flex-direction: column;
  flex: 1;
}

.student-name {
  font-weight: 500;
  color: #1a202c;
  margin-bottom: 0.25rem;
}

.student-email {
  font-size: 0.75rem;
  color: #64748b;
}

/* Уведомления */
.notification {
  position: fixed;
  bottom: 2rem;
  right: 2rem;
  padding: 1rem 1.5rem;
  border-radius: 8px;
  color: white;
  font-weight: 500;
  box-shadow: 0 10px 15px -3px rgba(0, 0, 0, 0.1);
  z-index: 1001;
  animation: slideIn 0.3s ease;
}

.notification.success {
  background: #10b981;
}

.notification.error {
  background: #ef4444;
}

@keyframes slideIn {
  from {
    transform: translateX(100%);
    opacity: 0;
  }
  to {
    transform: translateX(0);
    opacity: 1;
  }
}

/* Адаптивность */
@media (max-width: 1200px) {
  .page-header {
    flex-direction: column;
    gap: 1.5rem;
  }

  .header-right {
    width: 100%;
    justify-content: space-between;
  }

  .form-row {
    grid-template-columns: repeat(2, 1fr);
  }
}

@media (max-width: 1024px) {
  .admin-dashboard {
    flex-direction: column;
  }

  .sidebar {
    width: 100%;
    height: auto;
  }

  .main-content {
    padding: 1rem;
  }
}

@media (max-width: 768px) {
  .header-stats {
    display: none;
  }

  .filter-controls {
    flex-direction: column;
    align-items: stretch;
  }

  .filter-select {
    width: 100%;
  }

  .groups-table {
    font-size: 0.875rem;
  }

  .form-row {
    grid-template-columns: 1fr;
  }

  .action-buttons {
    flex-direction: column;
    gap: 0.25rem;
  }

  .action-btn {
    width: 32px;
    height: 32px;
    font-size: 0.875rem;
  }
}
</style>
