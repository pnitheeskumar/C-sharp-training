public class Bird
    {
        String BirdName;

        public Bird()
        {
            Console.WriteLine("Bird class constructor called");
            BirdName = "Peacock";
        }
        public String BirdSound()
        {
            return "Coo-coo";
        }
    }
  class Parrot:Bird
    {
		String BirdName;
        public Parrot()
        {
            Console.WriteLine("Parrot class constructor called");
            BirdName = "Parrot";
        }
        public String BirdSound()
        {
            return "chirp chirp";
        }
        
    }
     class Sparrow:Bird
    {
	String BirdName;
        public Sparrow()
        {
            Console.WriteLine("Sparrow class constructor called");
            BirdName = "Sparrow";
        }
        public String BirdSound()
        {
            return "Chirp";
        }
    }
public class Program
{
  
    public static void Main(String[] args)
    {
        Bird b = new Bird();
        Console.WriteLine("Bird name:" + b.BirdSound());
        Parrot p = new Parrot();
        Console.WriteLine("Parrot sound:" + p.BirdSound());
        Sparrow s = new Sparrow();
        Console.WriteLine("Sparrow sound:"+ s.BirdSound());
    }
}