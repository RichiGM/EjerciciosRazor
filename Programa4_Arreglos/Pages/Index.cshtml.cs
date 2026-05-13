using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Programa4_Arreglos.Pages
{
    public class IndexModel : PageModel
    {
        public int[] Numeros { get; set; } = Array.Empty<int>();
        public int[] Ordenado { get; set; } = Array.Empty<int>();
        public int Suma { get; set; }
        public double Promedio { get; set; }
        public List<int> Modas { get; set; } = new();
        public double Mediana { get; set; }
        public int IdxMediana1 { get; set; } = -1;
        public int IdxMediana2 { get; set; } = -1;

        public void OnGet() { }

        public void OnPost()
        {
            var rnd = new Random();
            Numeros = Enumerable.Range(0, 20)
                                .Select(_ => rnd.Next(0, 101))
                                .ToArray();

            Suma = Numeros.Sum();
            Promedio = Suma / 20.0;

            Ordenado = (int[])Numeros.Clone();
            Array.Sort(Ordenado);

            // Mediana (20 elementos → índices 9 y 10)
            IdxMediana1 = 9;
            IdxMediana2 = 10;
            Mediana = (Ordenado[9] + Ordenado[10]) / 2.0;

            // Moda
            var frecuencias = Ordenado.GroupBy(n => n)
                                      .ToDictionary(g => g.Key, g => g.Count());
            int maxFreq = frecuencias.Values.Max();
            Modas = frecuencias.Where(kv => kv.Value == maxFreq)
                               .Select(kv => kv.Key)
                               .ToList();
        }
    }
}