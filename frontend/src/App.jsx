import { useEffect, useMemo, useState } from 'react'
import OverviewCards from './components/OverviewCards'
import EnrollmentTable from './components/EnrollmentTable'
import { fetchJson } from './services/api'

const gradeOptions = Array.from({ length: 10 }, (_, index) => index + 1)

export default function App() {
  const [students, setStudents] = useState([])
  const [teachers, setTeachers] = useState([])
  const [classes, setClasses] = useState([])
  const [enrollments, setEnrollments] = useState([])
  const [gradeFilter, setGradeFilter] = useState('all')
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  useEffect(() => {
    async function loadDashboard() {
      try {
        const [studentsData, teachersData, classesData, enrollmentsData] = await Promise.all([
          fetchJson('/students'),
          fetchJson('/teachers'),
          fetchJson('/classrooms'),
          fetchJson('/enrollments')
        ])

        setStudents(studentsData)
        setTeachers(teachersData)
        setClasses(classesData)
        setEnrollments(enrollmentsData)
      } catch (err) {
        setError(err.message)
      } finally {
        setLoading(false)
      }
    }

    loadDashboard()
  }, [])

  const filteredEnrollments = useMemo(() => {
    if (gradeFilter === 'all') {
      return enrollments
    }

    return enrollments.filter((enrollment) => enrollment.grade === Number(gradeFilter))
  }, [enrollments, gradeFilter])

  if (loading) {
    return <main className="app-shell">Loading school dashboard...</main>
  }

  if (error) {
    return <main className="app-shell error">Unable to load data: {error}</main>
  }

  return (
    <main className="app-shell">
      <header className="header">
        <div>
          <h1>School Management System (Grades 1-10)</h1>
          <p>Track students, classes, and enrollments from grade 1 through grade 10.</p>
        </div>
        <label>
          Filter by Grade
          <select value={gradeFilter} onChange={(event) => setGradeFilter(event.target.value)}>
            <option value="all">All</option>
            {gradeOptions.map((grade) => (
              <option key={grade} value={grade}>
                Grade {grade}
              </option>
            ))}
          </select>
        </label>
      </header>

      <OverviewCards
        students={students}
        teachers={teachers}
        classes={classes}
        enrollments={filteredEnrollments}
      />

      <section>
        <h2>Enrollment Register</h2>
        <EnrollmentTable enrollments={filteredEnrollments} />
      </section>
    </main>
  )
}
