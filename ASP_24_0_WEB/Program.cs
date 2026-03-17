using Microsoft.AspNetCore.Mvc;
using ASP_24_0_WEB;
using System.Collections;
namespace ASP_24_0_WEB
{
    
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var app = builder.Build();

            app.MapBooksEndpoints();

            app.Run();
        }
    }
}
