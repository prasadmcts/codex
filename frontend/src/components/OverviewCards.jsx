export default function OverviewCards({ students, teachers, classes, enrollments }) {
  const gradeCoverage = new Set(students.map((student) => student.gradeLevel))

  const cards = [
    { label: 'Students', value: students.length },
    { label: 'Teachers', value: teachers.length },
    { label: 'Classes', value: classes.length },
    { label: 'Enrollments', value: enrollments.length },
    { label: 'Grades Covered', value: `${gradeCoverage.size}/10` }
  ]

  return (
    <section className="cards-grid">
      {cards.map((card) => (
        <article key={card.label} className="card">
          <p className="card-label">{card.label}</p>
          <h2>{card.value}</h2>
        </article>
      ))}
    </section>
  )
}
