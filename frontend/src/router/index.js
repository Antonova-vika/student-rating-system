import { createRouter, createWebHistory } from 'vue-router'
import Login from '@/views/Login.vue'
import StudentDashboard from '@/views/StudentDashboard.vue'
import TeacherDashboard from '@/views/TeacherDashboard.vue'
import AdminDashboard from '@/views/AdminDashboard.vue'
//import StudentGrades from '@/views/StudentGrades.vue'

const routes = [
  {
    path: '/',
    redirect: '/login', // или component: Login
  },
  {
    path: '/login',
    name: 'Login',
    component: Login,
  },
  {
    path: '/student/dashboard',
    name: 'StudentDashboard',
    component: () => import('@/views/StudentDashboard.vue'),
    meta: { requiresAuth: true, role: 'student' },
  },

  {
    path: '/student-profile',
    name: 'StudentProfile',
    component: () => import('@/views/StudentProfile.vue'),
    meta: { requiresAuth: true, role: 'student' },
  },
  {
    path: '/student/grades',
    name: 'StudentGrades',
    component: () => import('@/views/StudentGrades.vue'),
    meta: { requiresAuth: true, role: 'student' },
  },
  {
    path: '/group-rating',
    name: 'GroupRatingPage',
    component: () => import('@/views/GroupRatingPage.vue'),
    meta: { requiresAuth: true, role: 'student' },
  },

  {
    path: '/rating',
    name: 'Rating',
    component: StudentDashboard, // временно тот же компонент
  },
  {
    path: '/subjects',
    name: 'Subjects',
    component: StudentDashboard, // временно тот же компонент
  },
  {
    path: '/schedule',
    name: 'Schedule',
    component: StudentDashboard, // временно тот же компонент
  },

  // ИСПРАВЛЕННЫЙ МАРШРУТ ДЛЯ ПРЕПОДАВАТЕЛЯ
  {
    path: '/teacher',
    component: TeacherDashboard, // Это родительский компонент с боковым меню
    meta: { requiresAuth: true, role: 'teacher' },
    children: [
      {
        path: 'dashboard',
        name: 'TeacherDashboard',
        component: () => import('@/views/TeacherProfile.vue'),
      },
      {
        path: 'grades',
        name: 'TeacherGrades',
        component: () => import('@/views/TeacherGrades.vue'),
        meta: { requiresAuth: true, role: 'teacher' },
      },
      {
        path: 'groups',
        name: 'TeacherGroups',
        component: () => import('@/views/TeacherGroups.vue'),
        meta: { requiresAuth: true, role: 'teacher' },
      },
    ],
  },
  // Резервный маршрут для старых ссылок
  {
    path: '/teacher/dashboard',
    redirect: '/teacher/dashboard',
  },
  {
    path: '/teacher/grades',
    redirect: '/teacher/grades',
  },
  {
    path: '/teacher/groups',
    redirect: '/teacher/groups',
  },
  {
    path: '/admin',
    redirect: '/admin/dashboard',
    meta: { requiresAuth: true, role: 'admin' },
  },
  {
    path: '/admin/dashboard',
    name: 'AdminDashboard',
    component: AdminDashboard,
    meta: { requiresAuth: true, role: 'admin' },
  },
  {
    path: '/admin/users',
    name: 'AdminUsers',
    component: () => import('@/views/Users.vue'),
    meta: { requiresAuth: true, role: 'admin' },
  },
  {
    path: '/admin/groups',
    name: 'AdminGroups',
    component: () => import('@/views/Groups.vue'),
    meta: { requiresAuth: true, role: 'admin' },
  },
  {
    path: '/admin/subjects',
    name: 'AdminSubjects',
    component: () => import('@/views/Subjects.vue'),
    meta: { requiresAuth: true, role: 'admin' },
  },
  {
    path: '/admin/grades',
    name: 'AdminGrades',
    component: () => import('@/views/Grades.vue'),
    meta: { requiresAuth: true, role: 'admin' },
  },

  {
    path: '/admin/users/add',
    name: 'AddUser',
    component: AdminDashboard, // ВРЕМЕННО
    meta: { requiresAuth: true, role: 'admin' },
  },
  {
    path: '/admin/groups/add',
    name: 'AddGroup',
    component: AdminDashboard, // ВРЕМЕННО
    meta: { requiresAuth: true, role: 'admin' },
  },
  {
    path: '/admin/subjects/add',
    name: 'AddSubject',
    component: AdminDashboard, // ВРЕМЕННО
    meta: { requiresAuth: true, role: 'admin' },
  },
]

const router = createRouter({
  history: createWebHistory(),
  routes,
})

export default router
