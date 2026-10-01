package self;

public class Zoo {

    private Animal animal;

    public Zoo(Animal animal) {
        this.animal = animal;
    }

    public void displayAnimal() {
        animal.display();
    }
}