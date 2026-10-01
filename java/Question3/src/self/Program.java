package self;

public class Program {

    public static void main(String[] args) {

        Dog dog = new Dog("Tommy");
        Cat cat = new Cat("Kitty");

        Zoo zoo1 = new Zoo(dog);
        Zoo zoo2 = new Zoo(cat);

        System.out.println("Zoo 1:");
        zoo1.displayAnimal();
        dog.sound();

        System.out.println();

        System.out.println("Zoo 2:");
        zoo2.displayAnimal();
        cat.sound();
    }
}