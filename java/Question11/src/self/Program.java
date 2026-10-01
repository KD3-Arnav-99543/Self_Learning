package self;

public class Program {

    static <T extends Number> double findMin(T[] arr) {

        double min = arr[0].doubleValue();

        for (int i = 1; i < arr.length; i++) {

            if (arr[i].doubleValue() < min) {
                min = arr[i].doubleValue();
            }
        }

        return min;
    }

    public static void main(String[] args) {

        Integer[] arr = {40, 20, 50, 10, 30};

        double min = findMin(arr);

        System.out.println("Minimum = " + min);
    }
}