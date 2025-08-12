namespace Assignment_Linq01
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region 1. Find all products that are out of stock.
            //var outOfStock = ListGenerator.ProductsList.Where(p => p.UnitsInStock == 0).ToList();

            //foreach (var unit in outOfStock)
            //{
            //    Console.WriteLine(unit);
            //    Console.WriteLine("-------------------------------");
            //} 
            #endregion
            //Console.WriteLine("\n\n\n");

            #region 2. Find all products that are in stock and cost more than 3.00 per unit.
            //var costMoreThan3 = ListGenerator.ProductsList.Where(p => p.UnitPrice > 3).ToList();

            //foreach (var unit in costMoreThan3)
            //{
            //    Console.WriteLine(unit);
            //    Console.WriteLine("-------------------------------");
            //} 
            #endregion

            //Console.WriteLine("\n\n\n");

            #region 3. Returns digits whose name is shorter than their value.

            //string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            //var nameShorterThanValue = Arr.Select((name, value) => new {Name = name , Value = value})
            //    .Where(e=> e.Name.Length < e.Value).ToList();

            //foreach(var element in nameShorterThanValue)
            //    Console.WriteLine(element.Value);
            #endregion



            #region ExtentionMethod
            int x = 12345;
            int y = x.Reverse();
            Console.WriteLine(y);
            #endregion
        }
    }
}
