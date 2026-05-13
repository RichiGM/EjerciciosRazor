using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Programa3_Binomio.Pages
{
    public class IndexModel : PageModel
    {
        [BindProperty] public double A { get; set; } = 1;
        [BindProperty] public double B { get; set; } = 1;
        [BindProperty] public double X { get; set; } = 1;
        [BindProperty] public double Y { get; set; } = 1;
        [BindProperty] public int Nn { get; set; } = 2;

        public bool Calculado { get; set; } = false;
        public string ExpansionSimbolica { get; set; } = "";
        public double ResultadoNumerico { get; set; }

        public void OnGet() { }

        public void OnPost()
        {
            Calculado = true;
            var terminos = new List<string>();
            double resultado = 0;

            for (int k = 0; k <= Nn; k++)
            {
                long comb = Combinacion(Nn, k);
                int expAX = Nn - k;
                int expBY = k;

                double baseAX = A * X;
                double baseBY = B * Y;
                double termVal = comb * Math.Pow(baseAX, expAX) * Math.Pow(baseBY, expBY);
                resultado += termVal;

                string parte = $"C({Nn},{k})";
                if (expAX == 1) parte += $"({A}x·{X})";
                else if (expAX > 1) parte += $"({A}·{X})<sup>{expAX}</sup>";
                if (expBY == 1) parte += $"({B}y·{Y})";
                else if (expBY > 1) parte += $"({B}·{Y})<sup>{expBY}</sup>";
                parte += $" = <strong>{termVal}</strong>";

                terminos.Add(parte);
            }

            ExpansionSimbolica = string.Join(" &nbsp;+&nbsp; ", terminos);
            ResultadoNumerico = resultado;
        }

        private long Combinacion(int n, int k)
        {
            return Factorial(n) / (Factorial(k) * Factorial(n - k));
        }

        private long Factorial(int n)
        {
            if (n <= 1) return 1;
            long resultado = 1;
            for (int i = 2; i <= n; i++) resultado *= i;
            return resultado;
        }
    }
}