package self;

public class Test {

    public static void main(String[] args) {

        Shape2D c = new Circle(5);
        Shape2D r = new Rectangle(10, 5);

        Shape3D s = new Sphere(5);
        Shape3D cu = new Cube(5);

        System.out.println("Circle Area = " + c.area());
        System.out.println("Rectangle Area = " + r.area());

        System.out.println("Sphere Area = " + s.area());
        System.out.println("Sphere Volume = " + s.volume());

        System.out.println("Cube Area = " + cu.area());
        System.out.println("Cube Volume = " + cu.volume());
    }
}