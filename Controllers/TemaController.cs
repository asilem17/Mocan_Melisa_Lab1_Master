using Microsoft.AspNetCore.Mvc;

namespace Mocan_Melisa_Lab1_Master.Controllers
{
    public class TemaController : Controller
    {
        public string Index()
        {
            return "Salutare!";
        }
        public string Mesaj()
        {
               return "Salutare cititorule!";
        }
        public string AfisareNumeAni(string nume, int ani)
        {
            nume="Melisa";
            ani=22;
            return "Salutare " + nume + "!"+ " Ai frumoasa varsta de "+ ani + " ani!";
        }
    }
}
