namespace TaskOne
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            Console.WriteLine("What Is the number of large per you would to clean?");
            int B=int.Parse(Console.ReadLine());
            Console.WriteLine("What Is the number of small per you would to clean?");
            int S = int.Parse(Console.ReadLine());
            Console.WriteLine("Price per large : $35");
            Console.WriteLine("Price per small : $25");
            Console.WriteLine(" Sales tax rate is 6%");
            float Cost;
            float Tax;
             Cost =  (B*35) + (S*25);
            Tax = Cost * 6/100;
            float estimate;
            estimate = Cost + Tax;
            Console.WriteLine("Total cost =" + Cost);
            Console.WriteLine("Total Tax  =" + Tax);
            Console.WriteLine("Total estimate  =" + estimate);
            Console.WriteLine("This estimate is valid for 30 days") ;
 




        }
    }
}
