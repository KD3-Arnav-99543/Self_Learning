package com.sunbeam;


public class Student {

    private int roll;
    private String name;
    private Address address;

    // Constructor 1
    public Student() {
        this.roll = 0;
        this.name = "Unknown";
        this.address = new Address("Unknown");
    }

    // Constructor 2
    public Student(int roll, String name) {
        this.roll = roll;
        this.name = name;
        this.address = new Address("Unknown");
    }

    // Constructor 3
    public Student(int roll, String name, Address address) {
        this.roll = roll;
        this.name = name;
        this.address = address;
    }

    // Shallow Copy Constructor
    public Student(Student s) {
        this.roll = s.roll;
        this.name = s.name;
        this.address = s.address;
    }

    // Deep Copy Constructor
    public Student(Student s, boolean deepCopy) {
        this.roll = s.roll;
        this.name = s.name;
        this.address = new Address(s.address.toString());
    }

    public void changeCity(String city) {
        address.setCity(city);
    }

    @Override
    public String toString() {
        return "Roll = " + roll +
               ", Name = " + name +
               ", City = " + address;
    }
}