using Assigment01_EFCore.DatabaseContext;

namespace Assigment01_EFCore
{
    internal class Program
    {
        static void Main(string[] args)
        {
           using itiDbContext dbContext = new itiDbContext();

           using AirLineDbContext airlineDbContext = new AirLineDbContext();
        }
    }
}
