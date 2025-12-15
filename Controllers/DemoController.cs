using Microsoft.AspNetCore.Mvc;

namespace Blaga_Alexia_Denisa_Lab1.Controllers
{
    public class DemoController : Controller
    {
        public string Index()
        {
            return "Bun venit în aplicația mea ASP.NET Core MVC!";
        }
        public string Buna()
        {
            return "Buna";
        }
        public string MesajPersonalizat(string nume, int varsta)
        {
            return $"Bună {nume}, am vârsta de {varsta} ani ";
        }
    }
}
