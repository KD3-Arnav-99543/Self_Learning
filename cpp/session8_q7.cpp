#include <iostream>
#include <string>
using namespace std;

namespace college
{
    // ---------------- Student Class ----------------
    class Student
    {
    private:
        int rollNumber;
        string name;
        string branch;

    public:
        // Constructor
        Student(int roll, string n, string b)
        {
            rollNumber = roll;
            name = n;
            branch = b;
        }

        // Setters
        void setRollNumber(int roll)
        {
            rollNumber = roll;
        }

        void setName(string n)
        {
            name = n;
        }

        void setBranch(string b)
        {
            branch = b;
        }

        // Getters
        int getRollNumber()
        {
            return rollNumber;
        }

        string getName()
        {
            return name;
        }

        string getBranch()
        {
            return branch;
        }

        // Display method
        void display()
        {
            cout << "---- Student Details ----" << endl;
            cout << "Roll Number : " << rollNumber << endl;
            cout << "Name        : " << name << endl;
            cout << "Branch      : " << branch << endl;
        }
    };

    // ---------------- Teacher Class ----------------
    class Teacher
    {
    private:
        int employeeId;
        string name;
        string subject;

    public:
        // Constructor
        Teacher(int id, string n, string sub)
        {
            employeeId = id;
            name = n;
            subject = sub;
        }

        // Setters
        void setEmployeeId(int id)
        {
            employeeId = id;
        }

        void setName(string n)
        {
            name = n;
        }

        void setSubject(string sub)
        {
            subject = sub;
        }

        // Getters
        int getEmployeeId()
        {
            return employeeId;
        }

        string getName()
        {
            return name;
        }

        string getSubject()
        {
            return subject;
        }

        // Display method
        void display()
        {
            cout << "---- Teacher Details ----" << endl;
            cout << "Employee ID : " << employeeId << endl;
            cout << "Name        : " << name << endl;
            cout << "Subject     : " << subject << endl;
        }
    };
}

int main()
{
    // Objects created using classes inside 'college' namespace
    college::Student s1(101, "Ankit Kumar", "Information Technology");
    college::Teacher t1(501, "Arnav kumar", "Data Structures");

    cout << "===== Displaying Student Info =====" << endl;
    s1.display();

    cout << "\n===== Displaying Teacher Info =====" << endl;
    t1.display();

    // Demonstrating getters
    cout << "\n===== Using Getters =====" << endl;
    cout << "Student Name (via getter): " << s1.getName() << endl;
    cout << "Teacher Subject (via getter): " << t1.getSubject() << endl;

    // Demonstrating setters
    cout << "\n===== Using Setters to Update Data =====" << endl;
    s1.setBranch("Computer Science");
    t1.setSubject("Operating Systems");

    cout << "\n===== Displaying Updated Info =====" << endl;
    s1.display();
    t1.display();

    return 0;
}