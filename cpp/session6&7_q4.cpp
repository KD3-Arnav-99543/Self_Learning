#include <iostream>
using namespace std;

class Laptop
{
private:
    int brandId;
    double price;

public:
    // Parameterless constructor
    Laptop()
    {
        brandId = 1;
        price = 50000;
        cout << "Laptop Constructor Called" << endl;
    }

    // Destructor
    ~Laptop()
    {
        cout << "Laptop Destructor Called" << endl;
    }

    // Member function to display laptop details
    void display()
    {
        cout << "Brand ID : " << brandId << endl;
        cout << "Price    : " << price << endl;
    }
};

int main()
{
    cout << "----- Creating Laptop Object -----" << endl;
    Laptop l1;

    cout << "\n----- Displaying Laptop Details -----" << endl;
    l1.display();

    cout << "\n----- End of main() -----" << endl;

    return 0;
}