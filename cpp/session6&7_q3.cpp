#include<iostream>
using namespace std;
class Student
{
    private:
    int rollno;
    int marks;
    public:
    Student():rollno(0),marks(0)
    { }
    void setData(int roll,int m)
    {
        rollno=roll;
        marks=m;
    }
    int getRollno()
    {
        return rollno;

    }
    int getMarks()
    {
        return marks;
    }
    void display()
    {
        cout<<"Roll No.: "<<rollno<<endl<<"Marks: "<<marks<<endl;
    }
};
int main()
{
    int n;
    cout<<"Enter number of students: ";
    cin>>n;
    if (n<=0)
    {
        cout<<"Invalid number of students!"<<endl;
        return 0;
    }
    Student *students = new Student[n];
    for (int i=0;i<n;i++)
    {
        int roll;
        int marks;
        cout<<"Enter student details: "<<(i+1)<<":"<<endl;
        cout<<"Roll no.: ";
        cin>>roll;
        cout<<"Marks: ";
        cin>>marks;

        students[i].setData(roll, marks);
    }
    // Display all student records
    cout << "\n===== All Student Records =====" << endl;
    for (int i = 0; i < n; i++)
    {
        students[i].display();
    }

    // Find highest marks
    int highestIndex = 0;
    for (int i = 1; i < n; i++)
    {
        if (students[i].getMarks() > students[highestIndex].getMarks())
        {
            highestIndex = i;
        }
    }

    cout << "\n===== Highest Marks =====" << endl;
    cout << "Roll No: " << students[highestIndex].getRollno()
         << "\tMarks: " << students[highestIndex].getMarks() << endl;

    // deallocate memory
    delete[] students;
    students = NULL; 

    cout << "\nMemory deallocated successfully." << endl;

    return 0;
    
}