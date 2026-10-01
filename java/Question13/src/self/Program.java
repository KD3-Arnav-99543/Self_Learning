package self;

import java.util.Arrays;
import java.util.Comparator;

public class Program implements Comparator<Student> {

    @Override
    public int compare(Student o1, Student o2) {

        // 1st level: City DESC
        if (!o1.getCity().equals(o2.getCity())) {

            return o2.getCity().compareTo(o1.getCity());
        }

        // 2nd level: Marks DESC
        else if (o1.getMarks() != o2.getMarks()) {

            return Double.compare(o2.getMarks(), o1.getMarks());
        }

        // 3rd level: Name ASC
        else {

            return o1.getName().compareTo(o2.getName());
        }
    }

    public static void main(String[] args) {

        Student[] students = {

            new Student(1, "Rahul", "Delhi", 80),
            new Student(2, "Aman", "Mumbai", 90),
            new Student(3, "Ravi", "Delhi", 90),
            new Student(4, "Karan", "Mumbai", 85),
            new Student(5, "Amit", "Delhi", 90),
            new Student(6, "Vikas", "Mumbai", 90)
        };

        // Create Comparator object
        Program p = new Program();

        // Sort array
        Arrays.sort(students, p);

        // Display
        for (Student s : students) {

            System.out.println(s);
        }
    }
}