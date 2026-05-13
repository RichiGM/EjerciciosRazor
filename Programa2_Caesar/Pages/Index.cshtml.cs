using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Programa2_Caesar.Pages
{
    public class IndexModel : PageModel
    {
        private static readonly char[] Alfabeto =
            { 'A','B','C','D','E','F','G','H','I','J','K','L','M',
              'N','O','P','Q','R','S','T','U','V','X','Y','Z' };

        [BindProperty] public string Mensaje { get; set; } = "";
        [BindProperty] public int N { get; set; } = 3;
        [BindProperty] public string Operacion { get; set; } = "cifrar";
        public string Resultado { get; set; } = "";

        public void OnGet() { }

        public void OnPost()
        {
            Resultado = ProcesarMensaje(Mensaje.ToUpper(), Operacion == "cifrar" ? N : -N);
        }

        private string ProcesarMensaje(string texto, int desplazamiento)
        {
            var resultado = new System.Text.StringBuilder();
            int longitud = Alfabeto.Length;

            foreach (char c in texto)
            {
                int idx = Array.IndexOf(Alfabeto, c);
                if (idx >= 0)
                {
                    int nuevoIdx = ((idx + desplazamiento) % longitud + longitud) % longitud;
                    resultado.Append(Alfabeto[nuevoIdx]);
                }
                else
                {
                    resultado.Append(c); 
                }
            }
            return resultado.ToString();
        }
    }
}