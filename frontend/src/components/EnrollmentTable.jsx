export default function EnrollmentTable({ enrollments }) {
  return (
    <div className="table-wrapper">
      <table>
        <thead>
          <tr>
            <th>Student</th>
            <th>Admission No.</th>
            <th>Grade</th>
            <th>Class</th>
            <th>Subject</th>
            <th>Teacher</th>
          </tr>
        </thead>
        <tbody>
          {enrollments.map((enrollment) => (
            <tr key={enrollment.id}>
              <td>{enrollment.studentName}</td>
              <td>{enrollment.admissionNumber}</td>
              <td>{enrollment.grade}</td>
              <td>{enrollment.className}</td>
              <td>{enrollment.subject}</td>
              <td>{enrollment.teacher}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}
