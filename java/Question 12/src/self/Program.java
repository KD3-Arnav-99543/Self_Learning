package self;

import java.util.Comparator;

public class Program {

    static <T> void selectionSort(T[] arr, Comparator<T> c) {

        for (int i = 0; i < arr.length - 1; i++) {

            for (int j = i + 1; j < arr.length; j++) {

                if (c.compare(arr[i], arr[j]) > 0) {

                    T temp = arr[i];
                    arr[i] = arr[j];
                    arr[j] = temp;
                }
            }
        }
    }

    public static void main(String[] args) {

        Integer[] arr = {40, 10, 30, 20, 50};

        selectionSort(arr, (a, b) -> a.compareTo(b));

        System.out.println("Sorted Array:");

        for (Integer x : arr) {
            System.out.print(x + " ");
        }
    }
}