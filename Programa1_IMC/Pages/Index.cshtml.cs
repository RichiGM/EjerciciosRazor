using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Programa1_IMC.Pages
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        public double Peso { get; set; }

        [BindProperty]
        public double Altura { get; set; }

        public double IMC { get; set; }
        public string Clasificacion { get; set; } = "";
        public string Recomendacion { get; set; } = "";
        public string AlertaClase { get; set; } = "";
        public bool Calculado { get; set; } = false;

        public void OnGet() { }

        public void OnPost()
        {
            if (Altura <= 0) return;

            IMC = Peso / (Altura * Altura);
            Calculado = true;

            if (IMC < 18)
            {
                Clasificacion = "Peso Bajo";
                Recomendacion = "Tu peso está por debajo del rango saludable. Consulta a un nutriólogo para aumentar tu ingesta calórica de forma balanceada.";
                AlertaClase = "alert-warning";
            }
            else if (IMC < 25)
            {
                Clasificacion = "Peso Normal";
                Recomendacion = "¡Excelente! Tu peso está en el rango saludable. Mantén una dieta equilibrada y ejercicio regular.";
                AlertaClase = "alert-success";
            }
            else if (IMC < 27)
            {
                Clasificacion = "Sobrepeso";
                Recomendacion = "Tienes un ligero sobrepeso. Se recomienda incrementar la actividad física y reducir el consumo de alimentos procesados.";
                AlertaClase = "alert-warning";
            }
            else if (IMC < 30)
            {
                Clasificacion = "Obesidad Grado I";
                Recomendacion = "Se recomienda acudir con un médico y nutriólogo. Incrementa el ejercicio aeróbico y mejora tu alimentación.";
                AlertaClase = "alert-danger";
            }
            else if (IMC < 40)
            {
                Clasificacion = "Obesidad Grado II";
                Recomendacion = "Es importante consultar a un médico de inmediato. Considera un plan de alimentación supervisado y actividad física gradual.";
                AlertaClase = "alert-danger";
            }
            else
            {
                Clasificacion = "Obesidad Grado III";
                Recomendacion = "Situación de riesgo alto. Es urgente la atención médica especializada. No realices dietas sin supervisión profesional.";
                AlertaClase = "alert-danger";
            }
        }
    }
}