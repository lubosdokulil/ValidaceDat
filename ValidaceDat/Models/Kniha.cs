using System.ComponentModel.DataAnnotations;

namespace ValidaceDat.Models
{
    public class Kniha
    {
        [Required(ErrorMessage = "Název knihy musí být vyplněn.")]
        public string Nazev { get; set; } = "";

        [Required(ErrorMessage = "Zadejte jméno autora (minimálně 3 znaky).")]
        [MinLength(3, ErrorMessage = "Zadejte jméno autora (minimálně 3 znaky).")]
        public string Autor { get; set; } = "";

        // Poznámka: Atribut [Range] vyžaduje konstantní hodnoty.
        // Pro zjednodušení v rámci tohoto úkolu používáme pevný horní limit (např. aktuální rok 2026).
        [Range(1440, 2026, ErrorMessage = "Rok vydání musí být reálný letopočet (1440 - současnost).")]
        public int RokVydani { get; set; }

        // Počet stran musí být minimálně 1. Horní limit můžeme nastavit na maximální hodnotu datového typu int.
        [Range(1, int.MaxValue, ErrorMessage = "Kniha musí mít alespoň jednu stranu.")]
        public int PocetStran { get; set; }
    }
}
