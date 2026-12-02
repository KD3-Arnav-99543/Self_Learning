import { Link } from "react-router-dom";

function Students() {
  const students = [
    { id: 1, name: "Arnav" },
    { id: 2, name: "Rahul" },
    { id: 3, name: "Aman" }
  ];

  return (
    <div>
      <h1>Students List</h1>

      {students.map((student) => (
        <p key={student.id}>
          <Link to={`/students/${student.id}`}>
            {student.name}
          </Link>
        </p>
      ))}
    </div>
  );
}

export default Students;