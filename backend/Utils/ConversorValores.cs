using System.Globalization;
using System.Text.RegularExpressions;

namespace backend.Utils
{
    /// <summary>
    /// Converte textos no formato brasileiro ("R$ 350.000", "80m²", "5 ou mais") em números.
    /// </summary>
    public static partial class ConversorValores
    {
        public static decimal? ParaDecimal(string? texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return null;

            var limpo = SomenteNumeros().Replace(texto, "");
            if (limpo.Length == 0) return null;

            // Formato brasileiro: ponto = milhar, vírgula = decimal
            if (limpo.Contains(','))
                limpo = limpo.Replace(".", "").Replace(',', '.');
            else if (Regex.IsMatch(limpo, @"\.\d{3}($|\.)"))
                limpo = limpo.Replace(".", "");

            return decimal.TryParse(limpo, NumberStyles.Number, CultureInfo.InvariantCulture, out var valor)
                ? valor
                : null;
        }

        public static int? ParaInteiro(string? texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return null;
            var m = PrimeiroInteiro().Match(texto);
            return m.Success && int.TryParse(m.Value, out var v) ? v : null;
        }

        [GeneratedRegex(@"[^\d,\.]")]
        private static partial Regex SomenteNumeros();

        [GeneratedRegex(@"\d+")]
        private static partial Regex PrimeiroInteiro();
    }
}
