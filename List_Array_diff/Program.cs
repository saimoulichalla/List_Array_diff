namespace List_Array_diff
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> list = new List<int>();
            Console.WriteLine("List default elements:");   //no elements
            foreach(int i in list) 
                Console.WriteLine(i);
            Console.ReadKey();
            int[] a = new int[5];
            Console.WriteLine("Array default elements :");  //0 is the default element
            for(int i=0; i<a.Length; i++)
            {
                Console.WriteLine(a[i]);
            }
        }
    }
}
