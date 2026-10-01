package com.sunbeam;



public class Program {

    public static void main(String[] args) {

        Address address = new Address("Delhi");

        // Original object
        Student s1 = new Student(1, "Arnav", address);

        // Shallow copy
        Student s2 = new Student(s1);

        // Deep copy
        Student s3 = new Student(s1, true);

        System.out.println("Before change:");

        System.out.println("Original : " + s1);
        System.out.println("Shallow  : " + s2);
        System.out.println("Deep     : " + s3);

        // Change address of original
        s1.changeCity("Mumbai");

        System.out.println("\nAfter changing original city:");

        System.out.println("Original : " + s1);
        System.out.println("Shallow  : " + s2);
        System.out.println("Deep     : " + s3);
    }
}