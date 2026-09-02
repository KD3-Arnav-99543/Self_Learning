#include <iostream>
#include <cstring>
using namespace std;

class Payment
{
public:
    virtual void makePayment(double amount) = 0;   
    virtual ~Payment() {}                           
};

class CreditCard : public Payment
{
public:
    void makePayment(double amount) override
    {
        cout << "Paid Rs. " << amount << " using Credit Card." << endl;
        cout << "Processing... OTP verification... Payment Successful!" << endl;
    }
};

class UPI : public Payment
{
public:
    void makePayment(double amount) override
    {
        cout << "Paid Rs. " << amount << " using UPI." << endl;
        cout << "Processing... UPI PIN verification... Payment Successful!" << endl;
    }
};

class Cash : public Payment
{
public:
    void makePayment(double amount) override
    {
        cout << "Paid Rs. " << amount << " in Cash." << endl;
        cout << "Cash received and counted. Payment Successful!" << endl;
    }
};

class PaymentFactory
{
public:
    static Payment* create(char *mode)
    {
        if (strcmp(mode, "creditcard") == 0)
        {
            return new CreditCard();
        }
        else if (strcmp(mode, "upi") == 0)
        {
            return new UPI();
        }
        else if (strcmp(mode, "cash") == 0)
        {
            return new Cash();
        }
        else
        {
            cout << "Invalid payment mode!" << endl;
            return NULL;
        }
    }
};

int main()
{
    char mode[20];
    double amount;

    cout << "Enter payment mode (creditcard/upi/cash): ";
    cin >> mode;

    cout << "Enter amount: ";
    cin >> amount;

    Payment *p = PaymentFactory::create(mode);

    if (p != NULL)
    {
        p->makePayment(amount);
        delete p;   // safe because destructor is virtual
    }

    return 0;
}