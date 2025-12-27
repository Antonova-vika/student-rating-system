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
        <span class="current">Пользователи</span>
      </div>

      <!-- Заголовок и кнопки -->
      <div class="page-header">
        <div class="header-left">
          <h1>Управление пользователями</h1>
          <p class="subtitle">Все пользователи системы: студенты и преподаватели</p>
        </div>
        <div class="header-right">
          <div class="header-stats">
            <div class="stat-item">
              <span class="stat-value">{{ totalUsers }}</span>
              <span class="stat-label">Всего</span>
            </div>
            <div class="stat-item">
              <span class="stat-value">{{ stats.students }}</span>
              <span class="stat-label">Студентов</span>
            </div>
            <div class="stat-item">
              <span class="stat-value">{{ stats.teachers }}</span>
              <span class="stat-label">Преподавателей</span>
            </div>
          </div>
          <button @click="showAddUserModal = true" class="add-user-btn">
            <span class="btn-icon">+</span>
            Добавить пользователя
          </button>
        </div>
      </div>

      <!-- Фильтры и поиск -->
      <div class="filters-section">
        <div class="search-box">
          <input
            type="text"
            v-model="searchQuery"
            placeholder="Поиск по имени, email или ID..."
            class="search-input"
          />
          <span class="search-icon"></span>
        </div>

        <div class="filter-controls">
          <select v-model="selectedRole" class="filter-select">
            <option value="all">Все роли</option>
            <option value="student">Студенты</option>
            <option value="teacher">Преподаватели</option>
          </select>

          <button @click="resetFilters" class="reset-btn">Сбросить фильтры</button>
        </div>
      </div>

      <!-- Таблица пользователей -->
      <div class="users-table-container">
        <div class="table-responsive">
          <table class="users-table">
            <thead>
              <tr>
                <th>ФИО</th>
                <th>Роль</th>
                <th>Email</th>
                <th>Группа/Должность</th>
                <th>Дата изменения</th>
                <th>Действия</th>
              </tr>
            </thead>
            <tbody>
              <!-- Студенты -->
              <tr v-for="student in filteredStudents" :key="'student-' + student.id">
                <td>
                  <div class="user-info">
                    <div class="user-avatar student">
                      {{ getInitials(student.fullName) }}
                    </div>
                    <div class="user-details">
                      <span class="user-name">{{ student.fullName }}</span>
                      <span class="user-email">{{ student.email }}</span>
                    </div>
                  </div>
                </td>
                <td>
                  <span class="role-badge student">Студент</span>
                </td>
                <td>{{ student.email }}</td>
                <td>
                  <span class="group-badge">{{ student.groupName || 'Не назначена' }}</span>
                </td>
                <td>
                  <span class="date-change">
                    {{ formatDate(student.updatedAt || student.createdAt) }}
                  </span>
                </td>
                <td>
                  <div class="action-buttons">
                    <button
                      @click="editUser(student, 'student')"
                      class="action-btn edit"
                      title="Редактировать"
                    >
                      <span class="logo-icon">
                        <img src="@/icons/icons8-карандаш-24.png" class="icon-png" />
                      </span>
                    </button>
                    <button
                      @click="confirmDelete(student)"
                      class="action-btn delete"
                      title="Удалить"
                    >
                      <span class="logo-icon">
                        <img src="@/icons/icons8-мусорка-24.png" class="icon-png" />
                      </span>
                    </button>
                  </div>
                </td>
              </tr>

              <!-- Преподаватели -->
              <tr v-for="teacher in filteredTeachers" :key="'teacher-' + teacher.id">
                <td>
                  <div class="user-info">
                    <div class="user-avatar teacher">
                      {{ getInitials(teacher.fullName) }}
                    </div>
                    <div class="user-details">
                      <span class="user-name">{{ teacher.fullName }}</span>
                      <span class="user-email">{{ teacher.email }}</span>
                    </div>
                  </div>
                </td>
                <td>
                  <span class="role-badge teacher">Преподаватель</span>
                </td>
                <td>{{ teacher.email }}</td>
                <td>
                  <span class="position">{{ teacher.position || 'Преподаватель' }}</span>
                </td>
                <td>
                  <span class="date-change">
                    {{ formatDate(teacher.updatedAt || teacher.createdAt) }}
                  </span>
                </td>
                <td>
                  <div class="action-buttons">
                    <button
                      @click="editUser(teacher, 'teacher')"
                      class="action-btn edit"
                      title="Редактировать"
                    >
                      ✏️
                    </button>
                    <button
                      @click="confirmDelete(teacher)"
                      class="action-btn delete"
                      title="Удалить"
                    >
                      🗑️
                    </button>
                  </div>
                </td>
              </tr>
            </tbody>
          </table>
        </div>

        <!-- Сообщение если нет данных -->
        <div v-if="filteredUsers.length === 0" class="no-data">
          <div class="no-data-icon">👤</div>
          <h3>Пользователи не найдены</h3>
          <p>Попробуйте изменить параметры поиска или фильтры</p>
        </div>
      </div>

      <!-- Пагинация -->

      <!-- Модальное окно добавления пользователя -->
      <div v-if="showAddUserModal" class="modal-overlay" @click="showAddUserModal = false">
        <div class="modal-content" @click.stop>
          <div class="modal-header">
            <h2>Добавить нового пользователя</h2>
            <button @click="showAddUserModal = false" class="modal-close">×</button>
          </div>
          <div class="modal-body">
            <div class="form-group">
              <label>Тип пользователя</label>
              <div class="role-selector">
                <button
                  @click="newUser.type = 'student'"
                  :class="['role-option', { active: newUser.type === 'student' }]"
                >
                  Студент
                </button>
                <button
                  @click="newUser.type = 'teacher'"
                  :class="['role-option', { active: newUser.type === 'teacher' }]"
                >
                  Преподаватель
                </button>
              </div>
            </div>

            <div class="form-row">
              <div class="form-group">
                <label>Фамилия</label>
                <input v-model="newUser.lastName" type="text" placeholder="Иванов" />
              </div>
              <div class="form-group">
                <label>Имя</label>
                <input v-model="newUser.firstName" type="text" placeholder="Иван" />
              </div>
              <div class="form-group">
                <label>Отчество</label>
                <input v-model="newUser.middleName" type="text" placeholder="Иванович" />
              </div>
            </div>

            <div class="form-group">
              <label>Email</label>
              <input v-model="newUser.email" type="email" placeholder="user@example.com" />
            </div>

            <div v-if="newUser.type === 'student'" class="form-group">
              <label>Группа</label>
              <select v-model="newUser.groupId">
                <option value="">Выберите группу</option>
                <option
                  v-for="group in availableGroups"
                  :key="group.iD_group"
                  :value="group.iD_group"
                >
                  {{ group.name }} (ID: {{ group.iD_group }})
                </option>
              </select>
            </div>
          </div>
          <div class="modal-footer">
            <button @click="showAddUserModal = false" class="modal-btn cancel">Отмена</button>
            <button @click="addNewUser" class="modal-btn save">Сохранить</button>
          </div>
        </div>
      </div>

      <!-- Модальное окно редактирования -->
      <div v-if="editingUser" class="modal-overlay" @click="cancelEdit">
        <div class="modal-content" @click.stop>
          <div class="modal-header">
            <h2>Редактировать пользователя</h2>
            <button @click="cancelEdit" class="modal-close">×</button>
          </div>
          <div class="modal-body">
            <div class="form-group">
              <label>ФИО</label>
              <input v-model="editingUser.fullName" type="text" disabled class="disabled-input" />
            </div>

            <div class="form-group">
              <label>Email</label>
              <input v-model="editingUser.email" type="email" />
            </div>

            <div v-if="editingUser.type === 'student'" class="form-group">
              <label>Группа</label>
              <select v-model="editingUser.groupId">
                <option value="">Выберите группу</option>
                <option v-for="group in availableGroups" :key="group.id" :value="group.id">
                  {{ group.name }}
                </option>
              </select>
            </div>

            <div v-if="editingUser.type === 'teacher'" class="form-group">
              <label>Должность</label>
              <input v-model="editingUser.position" type="text" />
            </div>
          </div>
          <div class="modal-footer">
            <button @click="cancelEdit" class="modal-btn cancel">Отмена</button>
            <button @click="saveEdit" class="modal-btn save">Сохранить изменения</button>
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
  name: 'AdminUsers',
  data() {
    return {
      loading: false,
      adminData: {
        name: 'Администратор Системы',
      },
      students: [],
      teachers: [],
      availableGroups: [],

      // Фильтры
      searchQuery: '',
      selectedRole: 'all',

      // Пагинация
      currentPage: 1,
      pageSize: 10,

      // Модальные окна
      showAddUserModal: false,
      editingUser: null,

      // Новый пользователь
      newUser: {
        type: 'student',
        firstName: '',
        lastName: '',
        middleName: '',
        email: '',
        groupId: '',
        position: '',
      },

      // Уведомления
      notification: {
        show: false,
        message: '',
        type: 'success',
      },

      // Статистика
      stats: {
        students: 0,
        teachers: 0,
      },
    }
  },

  computed: {
    totalUsers() {
      return this.students.length + this.teachers.length
    },

    filteredStudents() {
      let filtered = this.students

      // Поиск
      if (this.searchQuery) {
        const query = this.searchQuery.toLowerCase()
        filtered = filtered.filter(
          (student) =>
            student.fullName?.toLowerCase().includes(query) ||
            student.email?.toLowerCase().includes(query) ||
            student.id?.toString().includes(query) ||
            student.groupName?.toLowerCase().includes(query),
        )
      }

      // Фильтр по роли всегда студенты
      if (this.selectedRole === 'teacher') return []

      return filtered
    },

    filteredTeachers() {
      let filtered = this.teachers

      // Поиск
      if (this.searchQuery) {
        const query = this.searchQuery.toLowerCase()
        filtered = filtered.filter(
          (teacher) =>
            teacher.fullName?.toLowerCase().includes(query) ||
            teacher.email?.toLowerCase().includes(query) ||
            teacher.id?.toString().includes(query) ||
            teacher.position?.toLowerCase().includes(query),
        )
      }

      // Фильтр по роли всегда преподаватели
      if (this.selectedRole === 'student') return []

      return filtered
    },

    filteredUsers() {
      return [...this.filteredStudents, ...this.filteredTeachers]
    },

    totalPages() {
      return Math.ceil(this.filteredUsers.length / this.pageSize)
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
    await this.loadData()
    this.loadAdminData()
  },

  methods: {
    getLastName(fullName) {
      if (!fullName) return ''
      const parts = fullName.split(' ')
      return parts[0] || ''
    },

    getFirstName(fullName) {
      if (!fullName) return ''
      const parts = fullName.split(' ')
      return parts[1] || ''
    },

    getMiddleName(fullName) {
      if (!fullName) return ''
      const parts = fullName.split(' ')
      return parts[2] || ''
    },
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

    async loadData() {
      try {
        this.loading = true

        // 1. Параллельно загружаем группы и преподавателей
        const [groupsResponse, teachersResponse] = await Promise.all([
          api.get('/api/Groups'),
          api.get('/api/Teachers'),
        ])

        this.availableGroups = groupsResponse.data || []

        // Фильтруем преподавателей (только активные)
        this.teachers = (teachersResponse.data || [])
          .filter((teacher) => !teacher.isDeleted) // Добавить фильтрацию
          .map((teacher) => ({
            ...teacher,
            type: 'teacher',
            fullName:
              teacher.fullName ||
              `${teacher.lastName || ''} ${teacher.firstName || ''} ${teacher.middleName || ''}`.trim(),
          }))

        console.log(`Загружено ${this.availableGroups.length} групп`)

        // 2. ВАЖНО: Загружаем ВСЕХ студентов из основного endpoint
        console.log('Загружаем всех студентов...')
        const startTime = Date.now()

        const allStudentsResponse = await api.get('/api/Students')
        const allStudents = allStudentsResponse.data || []

        const endTime = Date.now()
        console.log(`Загружено ${allStudents.length} студентов за ${endTime - startTime}ms`)

        // 3. Фильтруем только активных студентов (не мягко удаленных)
        const activeStudents = allStudents.filter((student) => !student.isDeleted)
        console.log(`Активных студентов: ${activeStudents.length}`)
        console.log(`Удаленных студентов: ${allStudents.length - activeStudents.length}`)

        // 4. Обогащаем студентов информацией о группе
        this.students = activeStudents.map((student) => {
          // Находим группу студента по iD_group
          const studentGroupId = student.iD_group || student.groupId
          const studentGroup = this.availableGroups.find(
            (group) => group.iD_group == studentGroupId || group.ID_group == studentGroupId,
          )

          return {
            ...student,
            type: 'student',
            fullName:
              student.fullName ||
              `${student.lastName || ''} ${student.firstName || ''} ${student.middleName || ''}`.trim(),
            groupId: studentGroupId,
            groupName: studentGroup ? studentGroup.name : 'Не назначена',
            facultyName: studentGroup ? studentGroup.facultyName : 'Unknown',
            courseNumber: studentGroup ? studentGroup.courseNumber : null,
          }
        })

        // 5. Проверяем результат
        console.log('Итоговое количество студентов:', this.students.length)
        console.log('Примеры загруженных студентов:')
        this.students.slice(0, 3).forEach((student, i) => {
          console.log(
            `${i + 1}. ${student.fullName}: группа="${student.groupName}", isDeleted=${student.isDeleted}`,
          )
        })

        // 6. Обновляем статистику
        this.updateStats()
      } catch (error) {
        console.error('Ошибка загрузки данных:', error)
        this.showNotification('Ошибка загрузки данных', 'error')
      } finally {
        this.loading = false
      }
    },

    updateStats() {
      this.stats.students = this.students.length
      this.stats.teachers = this.teachers.length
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

    editUser(user, type) {
      // Проверяем, какие поля ID есть у пользователя
      console.log('Редактируем пользователя:', user)
      console.log('Доступные ID поля:', {
        id: user.id,
        iD_student: user.iD_student,
        iD_teacher: user.iD_teacher,
        ID_student: user.ID_student,
        ID_teacher: user.ID_teacher,
      })

      this.editingUser = {
        ...user,
        type: type,
      }
    },

    async saveEdit() {
      try {
        if (this.editingUser.type === 'student') {
          // Получаем правильный ID студента
          const studentId = this.editingUser.iD_student || this.editingUser.id

          if (!studentId) {
            this.showNotification('Ошибка: не найден ID студента', 'error')
            return
          }

          // НАЙДЕМ ID группы по названию группы
          let groupId = this.editingUser.groupId || this.editingUser.iD_group

          // Если передано название группы, находим ID
          if (!groupId && this.editingUser.groupName) {
            const group = this.availableGroups.find(
              (g) =>
                g.name === this.editingUser.groupName || g.groupName === this.editingUser.groupName,
            )
            if (group) {
              groupId = group.iD_group || group.ID_group
              console.log('Найдена группа по названию:', this.editingUser.groupName, 'ID:', groupId)
            }
          }

          if (!groupId) {
            this.showNotification('Ошибка: не указана группа', 'error')
            return
          }

          // Подготавливаем данные для отправки - ТОЛЬКО ТЕ ПОЛЯ, КОТОРЫЕ ЖДЕТ СЕРВЕР
          const studentData = {
            iD_group: Number(groupId), // 🔴 ОБЯЗАТЕЛЬНО ЧИСЛО!
            lastName: this.getLastName(this.editingUser.fullName) || this.editingUser.lastName,
            firstName: this.getFirstName(this.editingUser.fullName) || this.editingUser.firstName,
            middleName:
              this.getMiddleName(this.editingUser.fullName) || this.editingUser.middleName,
            email: this.editingUser.email,
          }

          console.log('Отправляем данные студента:', studentData, 'ID студента:', studentId)

          // Отправляем PUT запрос для студента
          const response = await api.put(`/api/Students/${studentId}`, studentData)
          console.log('Ответ от сервера:', response.data)

          // Обновляем локальный массив студентов
          const index = this.students.findIndex(
            (s) => s.iD_student === studentId || s.id === studentId,
          )
          if (index !== -1) {
            // Находим название группы для отображения
            const group = this.availableGroups.find(
              (g) => g.iD_group == groupId || g.ID_group == groupId,
            )

            this.students.splice(index, 1, {
              ...this.editingUser,
              ...response.data,
              groupId: groupId,
              groupName: group ? group.name : this.editingUser.groupName,
            })
          }
        } else {
          // Для преподавателей
          const teacherId = this.editingUser.iD_teacher || this.editingUser.id

          if (!teacherId) {
            this.showNotification('Ошибка: не найден ID преподавателя', 'error')
            return
          }

          // Подготавливаем данные для отправки
          const teacherData = {
            lastName: this.getLastName(this.editingUser.fullName) || this.editingUser.lastName,
            firstName: this.getFirstName(this.editingUser.fullName) || this.editingUser.firstName,
            middleName:
              this.getMiddleName(this.editingUser.fullName) || this.editingUser.middleName,
            email: this.editingUser.email,
            position: this.editingUser.position || 'Преподаватель',
          }

          console.log('Отправляем данные преподавателя:', teacherData, 'ID:', teacherId)

          // Отправляем PUT запрос для преподавателя
          const response = await api.put(`/api/Teachers/${teacherId}`, teacherData)
          console.log('Ответ от сервера:', response.data)

          // Обновляем локальный массив преподавателей
          const index = this.teachers.findIndex(
            (t) => t.iD_teacher === teacherId || t.id === teacherId,
          )
          if (index !== -1) {
            this.teachers.splice(index, 1, {
              ...this.editingUser,
              ...response.data,
            })
          }
        }

        this.showNotification('Пользователь успешно обновлен', 'success')
        this.cancelEdit()
      } catch (error) {
        console.error('Ошибка обновления:', error)

        // Подробная информация об ошибке
        if (error.response) {
          console.error('Данные ошибки:', error.response.data)
          console.error('Статус ошибки:', error.response.status)
          console.error('Заголовки:', error.response.headers)
        }

        this.showNotification('Ошибка обновления пользователя', 'error')
      }
    },

    cancelEdit() {
      this.editingUser = null
    },

    async addNewUser() {
      try {
        const userData = {
          iD_group: Number(this.newUser.groupId),
          lastName: this.newUser.lastName,
          firstName: this.newUser.firstName,
          middleName: this.newUser.middleName,
          email: this.newUser.email,
        }
        let response
        if (this.newUser.type === 'student') {
          userData.iD_group = this.newUser.groupId

          console.log('Отправляемые данные:', userData)

          response = await api.post('/api/Students', userData)
          console.log('Ответ сервера:', response.data)

          // Добавляем студента в список
          const newStudent = {
            ...response.data,
            type: 'student',
            fullName: `${userData.lastName} ${userData.firstName} ${userData.middleName}`.trim(),
            groupName: 'Загрузка...',
          }

          // Находим название группы
          const selectedGroup = this.availableGroups.find(
            (g) => g.iD_group == this.newUser.groupId || g.ID_group == this.newUser.groupId,
          )
          if (selectedGroup) {
            newStudent.groupName = selectedGroup.name
            newStudent.groupId = selectedGroup.iD_group || selectedGroup.ID_group
          }

          this.students.push(newStudent)
        } else {
          // Для преподавателей
          userData.position = this.newUser.position

          response = await api.post('/api/Teachers', userData)

          this.teachers.push({
            ...response.data,
            type: 'teacher',
            fullName: `${userData.lastName} ${userData.firstName} ${userData.middleName}`.trim(),
          })
        }

        this.showNotification('Пользователь успешно добавлен', 'success')
        this.resetNewUserForm()
        this.showAddUserModal = false
        this.updateStats()
      } catch (error) {
        console.error('Полная ошибка:', {
          message: error.message,
          response: error.response?.data,
          status: error.response?.status,
          config: error.config,
        })

        let errorMessage = 'Ошибка добавления пользователя'
        if (error.response?.data) {
          errorMessage = `Ошибка сервера: ${JSON.stringify(error.response.data)}`
        }

        this.showNotification(errorMessage, 'error')
      }
    },

    resetNewUserForm() {
      this.newUser = {
        type: 'student',
        firstName: '',
        lastName: '',
        middleName: '',
        email: '',
        groupId: '',
        position: '',
      }
    },

    async confirmDelete(user) {
      // Показываем больше информации для отладки
      console.log('Подтверждение удаления пользователя:', user)
      console.log('Тип:', user.type)
      console.log('ID:', user.id)
      console.log('iD_student:', user.iD_student)
      console.log('iD_teacher:', user.iD_teacher)

      if (confirm(`Вы уверены, что хотите удалить пользователя "${user.fullName}"?`)) {
        await this.deleteUser(user)
      }
    },

    async deleteUser(user) {
      try {
        console.log('Удаляем пользователя:', user)
        console.log('Доступные ID поля у пользователя:', {
          id: user.id,
          iD_student: user.iD_student,
          iD_teacher: user.iD_teacher,
          ID_student: user.ID_student,
          ID_teacher: user.ID_teacher,
        })

        if (user.type === 'student') {
          // Получаем правильный ID студента
          const studentId = user.iD_student || user.ID_student || user.id

          if (!studentId) {
            this.showNotification('Ошибка: не найден ID студента', 'error')
            return
          }

          console.log('Удаляем студента с ID:', studentId)

          // Используем мягкое удаление для студентов
          await api.delete(`/api/Students/soft/${studentId}`)
          // Убираем пользователя из списка (мягкое удаление на фронте)
          this.students = this.students.filter(
            (s) => s.iD_student !== studentId && s.ID_student !== studentId && s.id !== studentId,
          )
        } else {
          // Для преподавателей
          const teacherId = user.iD_teacher || user.ID_teacher || user.id

          if (!teacherId) {
            this.showNotification('Ошибка: не найден ID преподавателя', 'error')
            return
          }

          console.log('Удаляем преподавателя с ID:', teacherId)

          // Пробуем мягкое удаление, если нет - обычное
          try {
            await api.delete(`/api/Teachers/soft/${teacherId}`)
          } catch (softError) {
            // Если endpoint не найден (404), пробуем обычное удаление
            if (softError.response?.status === 404) {
              await api.delete(`/api/Teachers/${teacherId}`)
            } else {
              throw softError
            }
          }

          this.teachers = this.teachers.filter(
            (t) => t.iD_teacher !== teacherId && t.ID_teacher !== teacherId && t.id !== teacherId,
          )
        }

        this.showNotification('Пользователь удален', 'success')
        this.updateStats()
      } catch (error) {
        console.error('Полная ошибка удаления:', error)

        // Детали ошибки
        if (error.response) {
          console.error('Данные ошибки:', error.response.data)
          console.error('Статус ошибки:', error.response.status)
          console.error('URL запроса:', error.config?.url)
        }

        this.showNotification('Ошибка удаления пользователя', 'error')
      }
    },

    resetFilters() {
      this.searchQuery = ''
      this.selectedRole = 'all'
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
/* Стили бокового меню */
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

.add-user-btn {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  padding: 0.75rem 1.5rem;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  color: white;
  border: none;
  border-radius: 8px;
  font-weight: 500;
  cursor: pointer;
  transition: all 0.2s;
}

.add-user-btn:hover {
  transform: translateY(-2px);
  box-shadow: 0 4px 12px rgba(102, 126, 234, 0.4);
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

.users-table-container {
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

.users-table {
  width: 100%;
  border-collapse: collapse;
  min-width: 1200px;
}

.users-table th {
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

.users-table td {
  padding: 1rem;
  border-bottom: 1px solid #f1f5f9;
  vertical-align: middle;
}

.users-table tr:hover td {
  background: #f8fafc;
}

.user-id {
  font-family: 'Courier New', monospace;
  color: #64748b;
  font-size: 0.875rem;
  width: 80px;
}

.user-info {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  min-width: 250px;
}

.user-avatar {
  width: 40px;
  height: 40px;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  font-weight: 600;
  font-size: 0.875rem;
  color: white;
  flex-shrink: 0;
}

.user-avatar.student {
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
}

.user-avatar.teacher {
  background: linear-gradient(135deg, #f59e0b 0%, #d97706 100%);
}

.user-details {
  display: flex;
  flex-direction: column;
  min-width: 200px;
}

.user-name {
  font-weight: 500;
  color: #1a202c;
  margin-bottom: 0.25rem;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}

.user-email {
  font-size: 0.75rem;
  color: #64748b;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}

.role-badge {
  padding: 0.25rem 0.75rem;
  border-radius: 20px;
  font-size: 0.75rem;
  font-weight: 600;
  text-transform: uppercase;
  letter-spacing: 0.05em;
  display: inline-block;
  min-width: 100px;
  text-align: center;
}

.role-badge.student {
  background: #dbeafe;
  color: #1e40af;
}

.role-badge.teacher {
  background: #fef3c7;
  color: #92400e;
}

.group-badge {
  padding: 0.25rem 0.75rem;
  background: #f1f5f9;
  border-radius: 6px;
  font-size: 0.875rem;
  color: #475569;
  display: inline-block;
  min-width: 80px;
  text-align: center;
}

.position {
  color: #475569;
  font-size: 0.875rem;
  min-width: 150px;
  display: inline-block;
}

.status-badge {
  padding: 0.25rem 0.75rem;
  border-radius: 20px;
  font-size: 0.75rem;
  font-weight: 600;
  display: inline-block;
  min-width: 100px;
  text-align: center;
}

.status-badge.active {
  background: #dcfce7;
  color: #166534;
}

.status-badge.inactive {
  background: #fee2e2;
  color: #991b1b;
}

.action-buttons {
  display: flex;
  gap: 0.5rem;
  min-width: 120px;
}

.action-btn {
  width: 32px;
  height: 32px;
  border: none;
  border-radius: 6px;
  background: #f1f5f9;
  color: #64748b;
  cursor: pointer;
  transition: all 0.2s;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 1rem;
  flex-shrink: 0;
}

.action-btn:hover {
  transform: translateY(-1px);
}

.action-btn.edit:hover {
  background: #dbeafe;
  color: #1e40af;
}

.action-btn.activate:hover {
  background: #dcfce7;
  color: #166534;
}

.action-btn.deactivate:hover {
  background: #fef3c7;
  color: #92400e;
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

.disabled-input {
  background: #f3f4f6;
  cursor: not-allowed;
}

.role-selector,
.status-selector {
  display: flex;
  gap: 0.5rem;
}

.role-option,
.status-option {
  flex: 1;
  padding: 0.75rem 1rem;
  border: 2px solid #e5e7eb;
  border-radius: 8px;
  background: white;
  color: #6b7280;
  cursor: pointer;
  transition: all 0.2s;
  font-size: 0.875rem;
}

.role-option:hover,
.status-option:hover {
  border-color: #9ca3af;
}

.role-option.active,
.status-option.active {
  border-color: #667eea;
  background: #667eea;
  color: white;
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

.notification.warning {
  background: #f59e0b;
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

  .users-table {
    font-size: 0.875rem;
  }

  .users-table th:nth-child(4),
  .users-table td:nth-child(4),
  .users-table th:nth-child(7),
  .users-table td:nth-child(7) {
    display: none;
  }

  .form-row {
    grid-template-columns: 1fr;
  }

  .action-buttons {
    flex-direction: column;
    gap: 0.25rem;
  }

  .action-btn {
    width: 28px;
    height: 28px;
    font-size: 0.875rem;
  }
}
</style>
