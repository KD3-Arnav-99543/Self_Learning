#include <iostream>
using namespace std;

class Programmer
{
public:
    Programmer()
    {
        cout << "Programmer Constructor Called" << endl;
    }
    void work()
    {
        cout << "Programmer is writing code..." << endl;
    }
};

class Teacher
{
public:
    Teacher()
    {
        cout << "Teacher Constructor Called" << endl;
    }
    void work()
    {
        cout << "Teacher is teaching a class..." << endl;
    }
};

// Multiple Inheritance
class ProgrammingTeacher : public Programmer, public Teacher
{
public:
    ProgrammingTeacher()
    {
        cout << "ProgrammingTeacher Constructor Called" << endl;
    }

    // Resolving ambiguity by defining work() here
    void work()
    {
        Programmer::work();   // scope resolution operator
        Teacher::work();      // scope resolution operator
        cout << "ProgrammingTeacher does both roles!" << endl;
    }
};

int main()
{
    cout << "----- Creating ProgrammingTeacher Object -----" << endl;
    ProgrammingTeacher pt;

    cout << "\n----- Calling work() -----" << endl;
    pt.work();

    return 0;
}