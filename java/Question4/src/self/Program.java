package self;

public class Program {

    public static void main(String[] args) {

        Days day = Days.SATURDAY;

        System.out.println("Day: " + day);
        System.out.println("Is Weekend: " + day.isWeekend());
        System.out.println("Is Weekday: " + day.Weekday());
    }
}