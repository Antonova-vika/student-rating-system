<template>
  <div class="teacher-groups">
    <!-- Боковое меню -->
    <nav class="sidebar">
      <div class="sidebar-header">
        <div class="logo">
          <span class="logo-icon">
            <img src="@/icons/icons8-учитель-48.png" class="icon-png" />
          </span>
        </div>
        <h2>Панель преподавателя</h2>
      </div>

      <ul class="sidebar-menu">
        <li>
          <router-link to="/teacher/dashboard" class="menu-item">
            <span class="menu-icon">
              <img src="@/icons/icons8-гость-мужчина-48.png" alt="Главная" class="icon-img" />
            </span>
            <span class="menu-text">Мой профиль</span>
          </router-link>
        </li>
        <li>
          <router-link to="/teacher/grades" class="menu-item">
            <span class="menu-icon">
              <img src="@/icons/icons8-результаты-теста-30.png" alt="Главная" class="icon-img" />
            </span>
            <span class="menu-text">Мой журнал</span>
          </router-link>
        </li>
        <li>
          <a href="#" class="menu-item active" @click.prevent>
            <span class="menu-icon">
              <img
                src="@/icons/icons8-группа-пользователей-2-32.png"
                alt="Главная"
                class="icon-img"
              />
            </span>
            <span class="menu-text">Мои группы</span>
          </a>
        </li>
      </ul>

      <div class="sidebar-footer">
        <div class="user-info">
          <div class="user-avatar">
            {{ getInitials(teacherName) }}
          </div>
          <div class="user-details">
            <span class="user-name">{{ teacherName || `ID: ${teacherId}` }}</span>
            <span class="user-role">Преподаватель</span>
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
          <h1>Мои группы</h1>
          <p class="welcome-text">Управление группами студентов</p>
        </div>
      </header>

      <div class="content" v-if="!loading">
        <!-- Загрузка -->
        <div v-if="loadingGroups" class="loading-state">
          <div class="loading-spinner"></div>
          <p>Загрузка групп...</p>
        </div>

        <!-- Сообщение если нет групп -->
        <div v-else-if="groups.length === 0" class="no-groups">
          <div class="empty-state">
            <div class="empty-icon">
              <img
                src="@/icons/icons8-группа-пользователей-2-32.png"
                alt="Нет групп"
                class="empty-icon-img"
              />
            </div>
            <h3>Нет привязанных групп</h3>
            <p>У вас пока нет групп для преподавания</p>
          </div>
        </div>

        <!-- Список групп -->
        <div v-else class="groups-container">
          <!-- Статистика -->
          <div class="groups-stats">
            <div class="stat-card">
              <div class="stat-value">{{ groups.length }}</div>
              <div class="stat-label">Всего групп</div>
            </div>
            <div class="stat-card">
              <div class="stat-value">{{ totalStudents }}</div>
              <div class="stat-label">Всего студентов</div>
            </div>
            <div class="stat-card">
              <div class="stat-value">{{ uniqueTeacherSubjectsCount }}</div>
              <div class="stat-label">Преподаваемых предметов</div>
            </div>
          </div>

          <!-- Список групп -->
          <div class="groups-list">
            <div v-for="group in groups" :key="group.id" class="group-card">
              <div class="group-header">
                <div class="group-info">
                  <h3>{{ group.name || `Группа ${group.id}` }}</h3>
                  <div class="group-meta">
                    <span class="meta-item">
                      <span class="meta-icon">
                        <img
                          src="@/icons/icons8-группа-пользователей-2-32.png"
                          alt="студенты"
                          class="meta-icon-img"
                        />
                      </span>
                      {{ group.students?.length || 0 }} студентов
                    </span>
                    <span class="meta-item">
                      <span class="meta-icon">
                        <img
                          src="@/icons/icons8-книги-32.png"
                          alt="студенты"
                          class="meta-icon-img"
                        />
                      </span>
                      {{ group.subjects?.length || 0 }} предметов
                    </span>
                    <span v-if="group.course" class="meta-item">
                      <span class="meta-icon">
                        <img
                          src="@/icons/icons8-graduation-cap-48.png"
                          alt="студенты"
                          class="meta-icon-img"
                        />
                      </span>
                      {{ group.course }} курс
                    </span>
                  </div>
                </div>
                <button @click="toggleGroup(group.id)" class="group-toggle-btn">
                  {{ expandedGroupId === group.id ? '▲ Свернуть' : '▼ Развернуть' }}
                </button>
              </div>

              <!-- Предметы группы -->
              <div v-if="group.subjects && group.subjects.length > 0" class="group-subjects">
                <h4>Преподаваемые предметы:</h4>
                <div class="subjects-list">
                  <span v-for="subject in group.subjects" :key="subject.id" class="subject-badge">
                    {{ subject.name || subject.subjectName }}
                  </span>
                </div>
              </div>

              <!-- Студенты группы (раскрывающийся список) -->
              <div v-if="expandedGroupId === group.id" class="group-students">
                <div class="students-header">
                  <h4>Список студентов</h4>
                  <span class="students-count">{{ group.students?.length || 0 }} человек</span>
                </div>

                <div v-if="!group.students || group.students.length === 0" class="no-students">
                  <p>В группе нет студентов</p>
                </div>

                <div v-else class="students-table-container">
                  <table class="students-table">
                    <thead>
                      <tr>
                        <th>№</th>
                        <th>Студент</th>
                        <th>ID студента</th>
                        <th>Email</th>
                      </tr>
                    </thead>
                    <tbody>
                      <tr v-for="(student, index) in group.students" :key="student.id">
                        <td>{{ index + 1 }}</td>
                        <td>
                          <div class="student-info">
                            <div class="student-avatar">
                              {{ getStudentInitials(student) }}
                            </div>
                            <div class="student-details">
                              <div class="student-name">
                                {{ getStudentFullName(student) }}
                              </div>
                            </div>
                          </div>
                        </td>
                        <td>{{ student.iD_student || student.id }}</td>
                        <td>{{ student.email || 'Не указан' }}</td>
                      </tr>
                    </tbody>
                  </table>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </main>
  </div>
</template>

<script>
import api from '@/services/api'

export default {
  name: 'TeacherGroups',

  data() {
    return {
      loading: true,
      loadingGroups: false,

      teacherId: '',
      teacherName: '',

      groups: [],
      teacherSubjects: [],
      expandedGroupId: null,
    }
  },

  computed: {
    totalStudents() {
      return this.groups.reduce((total, group) => total + (group.students?.length || 0), 0)
    },

    uniqueTeacherSubjectsCount() {
      if (this.teacherSubjects.length === 0 && this.groups.length > 0) {
        // Если teacherSubjects еще не загружены, считаем из групп
        const uniqueSubjects = new Set()
        this.groups.forEach((group) => {
          if (group.subjects) {
            group.subjects.forEach((subject) => {
              uniqueSubjects.add(subject.id || subject.subjectId)
            })
          }
        })
        return uniqueSubjects.size
      }
      // Используем teacherSubjects если они загружены
      const uniqueSubjectIds = new Set()
      this.teacherSubjects.forEach((subject) => {
        uniqueSubjectIds.add(subject.subjectId || subject.id)
      })
      return uniqueSubjectIds.size
    },
    totalSubjectsAllGroups() {
      let total = 0
      this.groups.forEach((group) => {
        total += group.subjects?.length || 0
      })
      return total
    },
  },

  async mounted() {
    console.log(' TeacherGroups mounted')

    // Проверяем аутентификацию
    const token = localStorage.getItem('authToken')
    const userRole = localStorage.getItem('userRole')

    if (!token || userRole !== 'teacher') {
      console.log(' Пользователь не авторизован как преподаватель')
      this.$router.push('/login')
      return
    }

    await this.loadTeacherData()
  },

  methods: {
    async loadTeacherData() {
      try {
        this.loading = true
        this.loadingGroups = true

        this.teacherId = localStorage.getItem('teacherId') || ''
        this.teacherName = localStorage.getItem('userFullName') || 'Преподаватель'

        console.log(' Загружаем группы для преподавателя ID:', this.teacherId)

        if (!this.teacherId) {
          console.log(' ID преподавателя не найден')
          this.groups = this.getDemoGroups()
          return
        }

        // Загружаем группы преподавателя
        await this.loadTeacherGroups()
      } catch (error) {
        console.error(' Ошибка загрузки данных:', error)
        this.groups = this.getDemoGroups()
      } finally {
        this.loading = false
        this.loadingGroups = false
      }
    },

    async loadTeacherGroups() {
      try {
        console.log(' Загружаем предметы преподавателя для получения групп...')

        // 1. Загружаем предметы преподавателя и сохраняем их
        const subjectsResponse = await api.get(`/api/TeacherSubjects/by-teacher/${this.teacherId}`)
        this.teacherSubjects = subjectsResponse.data || []

        console.log(' Предметы преподавателя:', this.teacherSubjects)
        console.log(' Всего предметов у преподавателя:', this.teacherSubjects.length)

        if (this.teacherSubjects.length === 0) {
          this.groups = []
          return
        }

        const groupsMap = new Map()

        // 2. Для каждого предмета получаем группу
        for (const subjectItem of this.teacherSubjects) {
          const subjectId = subjectItem.subjectId || subjectItem.id
          const subjectName = subjectItem.subjectName || subjectItem.name

          try {
            // Получаем группу по предмету
            const groupResponse = await api.get(`/api/Subjects/group-by-subject/${subjectId}`)

            if (groupResponse.data) {
              const groupData = groupResponse.data
              const groupId = groupData.iD_group

              if (groupId) {
                if (!groupsMap.has(groupId)) {
                  // Создаем новую группу
                  let students = []
                  try {
                    const studentsResponse = await api.get(`/api/Students/by-group/${groupId}`)
                    students = studentsResponse.data || []
                  } catch (studentsError) {
                    console.warn(
                      ` Не удалось загрузить студентов для группы ${groupId}:`,
                      studentsError.message,
                    )
                  }

                  groupsMap.set(groupId, {
                    id: groupId,
                    name: groupData.name || `Группа ${groupId}`,
                    groupName: groupData.name,
                    course: groupData.iD_course || groupData.course,
                    faculty: groupData.iD_faculty || groupData.faculty,
                    description: groupData.description,
                    students: students,
                    subjects: [], // Инициализируем пустой массив предметов
                    originalData: groupData,
                  })
                }

                // Добавляем предмет к существующей группе
                const group = groupsMap.get(groupId)

                // Проверяем, нет ли уже такого предмета в группе
                const subjectExists = group.subjects.some(
                  (s) => (s.id || s.subjectId) === (subjectId || subjectItem.id),
                )

                if (!subjectExists) {
                  group.subjects.push({
                    id: subjectId,
                    subjectId: subjectId,
                    name: subjectName,
                    subjectName: subjectName,
                  })
                }
              }
            }
          } catch (error) {
            console.warn(` Не удалось получить группу для предмета ${subjectId}:`, error.message)
          }
        }

        // Преобразуем Map в массив
        this.groups = Array.from(groupsMap.values())

        console.log(' Загружено групп:', this.groups.length)
        console.log(' Данные групп:', this.groups)

        // Логируем статистику по предметам
        this.groups.forEach((group) => {
          console.log(`📋 Группа ${group.name}: ${group.subjects.length} предметов`)
          console.log(`   Предметы:`, group.subjects.map((s) => s.name).join(', '))
        })

        console.log(
          ` Всего уникальных предметов у преподавателя: ${this.uniqueTeacherSubjectsCount}`,
        )
      } catch (error) {
        console.error(' Ошибка загрузки групп:', error)
        throw error
      }
    },
    toggleGroup(groupId) {
      if (this.expandedGroupId === groupId) {
        this.expandedGroupId = null
      } else {
        this.expandedGroupId = groupId
      }
    },

    getStudentInitials(student) {
      const fullName = this.getStudentFullName(student)
      if (!fullName) return 'С'
      return fullName
        .split(' ')
        .map((n) => n[0])
        .join('')
        .toUpperCase()
    },

    getStudentFullName(student) {
      return (
        student.fullName ||
        (student.lastName && student.firstName
          ? `${student.lastName} ${student.firstName}`
          : student.name || 'Студент')
      )
    },

    getInitials(fullName) {
      if (!fullName) return 'П'
      return fullName
        .split(' ')
        .map((n) => n[0])
        .join('')
        .toUpperCase()
    },

    logout() {
      localStorage.removeItem('authToken')
      localStorage.removeItem('userRole')
      localStorage.removeItem('userData')
      localStorage.removeItem('teacherId')
      localStorage.removeItem('userFullName')
      this.$router.push('/login')
    },

    // Демо-данные для разработки
  },
}
</script>

<style scoped>
/* Основные стили как у других компонентов */
.teacher-groups {
  display: flex;
  min-height: 100vh;
  background: #f8fafc;
  justify-content: center;
}

.sidebar {
  width: 280px;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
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
  border-left-color: white;
}

.menu-item.router-link-exact-active {
  background: rgba(255, 255, 255, 0.15);
  color: white;
  border-left-color: white;
}

.menu-icon {
  font-size: 1.125rem;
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
  background: rgba(255, 255, 255, 0.2);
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

.main-content {
  flex: 1;
  display: flex;
  flex-direction: column;
  overflow: auto;
  max-width: 1400px;
  width: 100%;
}

.content-header {
  background: white;
  padding: 1.5rem 2rem;
  border-bottom: 1px solid #e2e8f0;
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
}

.header-left h1 {
  font-size: 1.8rem;
  font-weight: 700;
  color: #1a202c;
  margin: 0 0 0.5rem 0;
}

.welcome-text {
  color: #64748b;
  margin: 0;
}

.content {
  padding: 2rem;
  display: flex;
  flex-direction: column;
}

/* Загрузка */
.loading-state {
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

/* Пустое состояние */
.no-groups {
  display: flex;
  justify-content: center;
  align-items: center;
  min-height: 400px;
}

.empty-state {
  text-align: center;
  max-width: 400px;
}

.empty-icon {
  font-size: 4rem;
  margin-bottom: 1.5rem;
  opacity: 0.5;
}

.empty-state h3 {
  margin: 0 0 0.5rem 0;
  color: #1a202c;
  font-size: 1.5rem;
}

.empty-state p {
  color: #64748b;
  margin: 0;
}

/* Статистика */
.groups-stats {
  display: flex;
  gap: 1.5rem;
  margin-bottom: 2rem;
  flex-wrap: wrap;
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
  filter: brightness(0) saturate(100%) invert(100%) sepia(0%) saturate(7500%) hue-rotate(155deg)
    brightness(105%) contrast(101%);
}

.stat-card {
  background: white;
  border-radius: 12px;
  padding: 1.5rem;
  text-align: center;
  box-shadow: 0 2px 10px rgba(0, 0, 0, 0.05);
  border: 1px solid #e2e8f0;
  min-width: 180px;
  flex: 1;
}

.stat-card .stat-value {
  font-size: 2rem;
  font-weight: 700;
  color: #667eea;
  margin-bottom: 0.5rem;
}

.stat-card .stat-label {
  color: #718096;
  font-size: 0.875rem;
}

/* Список групп */
.groups-list {
  display: flex;
  flex-direction: column;
  gap: 1.5rem;
}

.group-card {
  background: white;
  border-radius: 12px;
  box-shadow: 0 2px 10px rgba(0, 0, 0, 0.05);
  border: 1px solid #e2e8f0;
  overflow: hidden;
}

.group-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 1.5rem;
  background: #f8fafc;
  border-bottom: 1px solid #e2e8f0;
}

.group-info h3 {
  margin: 0 0 0.5rem 0;
  color: #1a202c;
  font-size: 1.25rem;
}

.group-meta {
  display: flex;
  gap: 1.5rem;
  flex-wrap: wrap;
}
/* Стили для иконок в мета-данных */
.meta-icon-img {
  width: 16px;
  height: 16px;
  object-fit: contain;
  opacity: 0.7;
  filter: brightness(1) saturate(100%) invert(40%) sepia(10%) saturate(1000%) hue-rotate(180deg)
    brightness(10%) contrast(10%);
}

/* Стили для иконки в пустом состоянии */
.empty-icon-img {
  width: 64px;
  height: 64px;
  object-fit: contain;
  opacity: 0.5;
  filter: brightness(0) saturate(100%) invert(50%) sepia(10%) saturate(500%) hue-rotate(180deg)
    brightness(100%) contrast(100%);
}

/* Стили для иконки предмета (если используется) */
.subject-icon-img {
  width: 16px;
  height: 16px;
  object-fit: contain;
  opacity: 0.7;
  margin-right: 4px;
}

/* Стили для PNG в логотипе (добавьте если нужно) */

.meta-item {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  color: #64748b;
  font-size: 0.875rem;
}

.meta-icon {
  opacity: 0.7;
}

.group-toggle-btn {
  padding: 0.5rem 1rem;
  background: #667eea;
  color: white;
  border: none;
  border-radius: 6px;
  font-weight: 500;
  font-size: 0.875rem;
  cursor: pointer;
  transition: all 0.2s;
}

.group-toggle-btn:hover {
  background: #5a67d8;
  transform: translateY(-1px);
}

/* Предметы группы */
.group-subjects {
  padding: 1.5rem;
  border-bottom: 1px solid #e2e8f0;
}

.group-subjects h4 {
  margin: 0 0 1rem 0;
  color: #4a5568;
  font-size: 1rem;
}

.subjects-list {
  display: flex;
  flex-wrap: wrap;
  gap: 0.5rem;
}

.subject-badge {
  background: #e2e8f0;
  color: #4a5568;
  padding: 0.5rem 1rem;
  border-radius: 20px;
  font-size: 0.875rem;
  font-weight: 500;
}

/* Студенты группы */
.group-students {
  padding: 1.5rem;
  background: #fafbff;
}

.students-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 1.5rem;
}

.students-header h4 {
  margin: 0;
  color: #1a202c;
  font-size: 1.125rem;
}

.students-count {
  color: #64748b;
  font-size: 0.875rem;
}

.no-students {
  text-align: center;
  padding: 2rem;
  color: #718096;
}

/* Таблица студентов */
.students-table-container {
  overflow-x: auto;
}

.students-table {
  width: 100%;
  border-collapse: collapse;
  background: white;
  border-radius: 8px;
  overflow: hidden;
}

.students-table th {
  background: #f7fafc;
  padding: 1rem;
  text-align: left;
  font-weight: 600;
  color: #4a5568;
  border-bottom: 2px solid #e2e8f0;
}

.students-table td {
  padding: 1rem;
  border-bottom: 1px solid #edf2f7;
}

.students-table tr:hover {
  background-color: #fafbff;
}

.student-info {
  display: flex;
  align-items: center;
  gap: 0.75rem;
}

.student-avatar {
  width: 36px;
  height: 36px;
  border-radius: 50%;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  display: flex;
  align-items: center;
  justify-content: center;
  color: white;
  font-weight: 600;
  font-size: 0.875rem;
}

.student-details {
  display: flex;
  flex-direction: column;
}

.student-name {
  font-weight: 500;
  color: #2d3748;
}

/* Адаптивность */
@media (max-width: 1024px) {
  .sidebar {
    width: 240px;
  }

  .groups-stats {
    flex-direction: column;
  }

  .stat-card {
    min-width: 100%;
  }
}

@media (max-width: 768px) {
  .teacher-groups {
    flex-direction: column;
  }

  .sidebar {
    width: 100%;
    height: auto;
  }

  .content {
    padding: 1rem;
  }

  .group-header {
    flex-direction: column;
    align-items: flex-start;
    gap: 1rem;
  }

  .group-toggle-btn {
    align-self: stretch;
  }

  .group-meta {
    flex-direction: column;
    gap: 0.5rem;
  }

  .students-table {
    min-width: 600px;
  }

  .sidebar-menu {
    display: flex;
    justify-content: space-around;
    padding: 1rem 0;
  }

  .sidebar-menu li {
    flex: 1;
    text-align: center;
  }

  .menu-item {
    flex-direction: column;
    gap: 0.5rem;
    padding: 0.5rem;
    font-size: 0.875rem;
  }

  .menu-icon {
    font-size: 1.25rem;
  }
}

@media (max-width: 480px) {
  .content-header {
    padding: 1rem;
  }

  .group-card,
  .stat-card {
    padding: 1rem;
  }

  .students-table th,
  .students-table td {
    padding: 0.75rem;
  }
}
</style>
