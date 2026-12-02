
const express = require("express");

const app = express();
const PORT = 3000;

// Middleware to read JSON request body
app.use(express.json());

// Dummy Courses table
let courses = [
    { id: 1, name: "PG-DAC", duration: "6 Months", fees: 90000 },
    { id: 2, name: "PG-DBDA", duration: "6 Months", fees: 85000 },
    { id: 3, name: "PG-DITISS", duration: "6 Months", fees: 80000 }
];

// Dummy Students table
let students = [
    { id: 1, name: "Arjun", email: "arjun@gmail.com", courseId: 1 },
    { id: 2, name: "Rahul", email: "rahul@gmail.com", courseId: 2 },
    { id: 3, name: "Amit", email: "amit@gmail.com", courseId: 1 }
];

// HOME ROUTE
app.get("/", (req, res) => {
    res.send("Express Server is Running!");
});

// ==================================
//          COURSES CRUD
// ==================================

// GET all courses
app.get("/api/courses", (req, res) => {
    res.status(200).json(courses);
});

// GET course by ID
app.get("/api/courses/:id", (req, res) => {
    const course = courses.find(c => c.id === Number(req.params.id));

    if (!course) {
        return res.status(404).json({ message: "Course not found" });
    }

    res.json(course);
});

// POST - Add course
app.post("/api/courses", (req, res) => {
    const { name, duration, fees } = req.body;

    if (!name || !duration || fees == null) {
        return res.status(400).json({ message: "All fields are required" });
    }

    const newCourse = {
        id: courses.length ? Math.max(...courses.map(c => c.id)) + 1 : 1,
        name,
        duration,
        fees
    };

    courses.push(newCourse);

    res.status(201).json(newCourse);
});

// PUT - Update course
app.put("/api/courses/:id", (req, res) => {
    const course = courses.find(c => c.id === Number(req.params.id));

    if (!course) {
        return res.status(404).json({ message: "Course not found" });
    }

    const { name, duration, fees } = req.body;

    if (name !== undefined) course.name = name;
    if (duration !== undefined) course.duration = duration;
    if (fees !== undefined) course.fees = fees;

    res.json(course);
});

// DELETE - Delete course
app.delete("/api/courses/:id", (req, res) => {
    const id = Number(req.params.id);
    const exists = courses.some(c => c.id === id);

    if (!exists) {
        return res.status(404).json({ message: "Course not found" });
    }

    courses = courses.filter(c => c.id !== id);

    res.json({ message: "Course deleted successfully" });
});

// ==================================
//          STUDENTS CRUD
// ==================================

// GET all students
app.get("/api/students", (req, res) => {
    res.status(200).json(students);
});

// GET student by ID
app.get("/api/students/:id", (req, res) => {
    const student = students.find(s => s.id === Number(req.params.id));

    if (!student) {
        return res.status(404).json({ message: "Student not found" });
    }

    res.json(student);
});

// POST - Add student
app.post("/api/students", (req, res) => {
    const { name, email, courseId } = req.body;

    if (!name || !email || courseId == null) {
        return res.status(400).json({ message: "All fields are required" });
    }

    if (!courses.some(c => c.id === Number(courseId))) {
        return res.status(400).json({ message: "Invalid courseId" });
    }

    const newStudent = {
        id: students.length ? Math.max(...students.map(s => s.id)) + 1 : 1,
        name,
        email,
        courseId: Number(courseId)
    };

    students.push(newStudent);

    res.status(201).json(newStudent);
});

// PUT - Update student
app.put("/api/students/:id", (req, res) => {
    const student = students.find(s => s.id === Number(req.params.id));

    if (!student) {
        return res.status(404).json({ message: "Student not found" });
    }

    const { name, email, courseId } = req.body;

    if (courseId !== undefined &&
        !courses.some(c => c.id === Number(courseId))) {
        return res.status(400).json({ message: "Invalid courseId" });
    }

    if (name !== undefined) student.name = name;
    if (email !== undefined) student.email = email;
    if (courseId !== undefined) student.courseId = Number(courseId);

    res.json(student);
});

// DELETE - Delete student
app.delete("/api/students/:id", (req, res) => {
    const id = Number(req.params.id);
    const exists = students.some(s => s.id === id);

    if (!exists) {
        return res.status(404).json({ message: "Student not found" });
    }

    students = students.filter(s => s.id !== id);

    res.json({ message: "Student deleted successfully" });
});

// START SERVER
app.listen(PORT, () => {
    console.log(`Express Server running at http://localhost:${PORT}`);
});
