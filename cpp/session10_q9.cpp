#include <iostream>
using namespace std;

class Person
{
protected:
    string name;
    int age;

public:
    Person(string n, int a)
    {
        name = n;
        age = a;
    }

    void display()
    {
        cout << "Name: " << name << endl;
        cout << "Age : " << age << endl;
    }

    // Abstract method - makes Person an abstract class
    virtual void work() = 0;

    virtual ~Person() {}   // virtual destructor - good practice with polymorphism
};

class Student : public Person
{
private:
    float marks;

public:
    Student(string n, int a, float m) : Person(n, a)
    {
        marks = m;
    }

    void study()
    {
        cout << name << " is studying for exams." << endl;
    }

    void work() override
    {
        cout << name << "'s work: Studying (Marks: " << marks << ")" << endl;
    }
};

class Teacher : public Person
{
private:
    double salary;

public:
    Teacher(string n, int a, double s) : Person(n, a)
    {
        salary = s;
    }

    void teach()
    {
        cout << name << " is teaching a class." << endl;
    }

    void work() override
    {
        cout << name << "'s work: Teaching (Salary: " << salary << ")" << endl;
    }
};

int main()
{
    // Person p;   // ERROR - abstract class, cannot instantiate

    Student s("Ankit", 20, 85.5);
    Teacher t("Sunita", 35, 45000.0);

    cout << "----- Student Details -----" << endl;
    s.display();
    s.study();

    cout << "\n----- Teacher Details -----" << endl;
    t.display();
    t.teach();

    cout << "\n----- Run-time Polymorphism (via Person*) -----" << endl;
    Person *people[2];
    people[0] = &s;
    people[1] = &t;

    for (int i = 0; i < 2; i++)
    {
        people[i]->work();   // decided at runtime, based on actual object type
    }

    return 0;
}