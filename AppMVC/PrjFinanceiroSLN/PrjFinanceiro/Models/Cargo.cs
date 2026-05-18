using Microsoft.EntityFrameworkCore;

namespace PrjFinanceiro.Models
{
    public class Cargo
    {
      
        public int Codigo  { get; set;}

        public string Descricao { get; set;}

        public string Abreviacao { get; set;}
    }
}
