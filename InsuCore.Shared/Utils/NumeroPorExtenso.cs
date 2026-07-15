namespace InsuCore.Shared.Utils
{
    public static class NumeroPorExtenso
    {
        private static readonly string[] Units =
        {
        "", "um", "dois", "três", "quatro", "cinco",
        "seis", "sete", "oito", "nove", "dez",
        "onze", "doze", "treze", "catorze", "quinze",
        "dezasseis", "dezassete", "dezoito", "dezanove"
    };

        private static readonly string[] Tens =
        {
        "", "", "vinte", "trinta", "quarenta",
        "cinquenta", "sessenta", "setenta", "oitenta", "noventa"
    };

        private static readonly string[] Hundreds =
        {
        "", "cento", "duzentos", "trezentos", "quatrocentos",
        "quinhentos", "seiscentos", "setecentos", "oitocentos", "novecentos"
    };

        public static string Converter(decimal valor)
        {
            int meticais = (int)Math.Floor(valor);
            int centavos = (int)Math.Round((valor - meticais) * 100);

            string meticaisTexto = ConverterNumero(meticais);
            string moedaMetical = meticais == 1 ? "metical" : "meticais";

            if (centavos == 0)
                return $"{meticaisTexto} {moedaMetical}";

            string centavosTexto = ConverterNumero(centavos);
            string moedaCentavo = centavos == 1 ? "centavo" : "centavos";

            return $"{meticaisTexto} {moedaMetical} e {centavosTexto} {moedaCentavo}";
        }

        private static string ConverterNumero(int numero)
        {
            if (numero == 0)
                return "zero";

            if (numero == 100)
                return "cem";

            if (numero == 100000)
                return "cem mil";

            return ConverterInterno(numero);
        }

        private static string ConverterInterno(int numero)
        {
            if (numero < 20)
                return Units[numero];

            if (numero < 100)
            {
                int dezena = numero / 10;
                int unidade = numero % 10;

                return unidade == 0
                    ? Tens[dezena]
                    : $"{Tens[dezena]} e {Units[unidade]}";
            }

            if (numero < 1000)
            {
                if (numero == 100)
                    return "cem";

                int centena = numero / 100;
                int resto = numero % 100;

                return resto == 0
                    ? Hundreds[centena]
                    : $"{Hundreds[centena]} e {ConverterInterno(resto)}";
            }

            if (numero < 100000)
            {
                int milhares = numero / 1000;
                int resto = numero % 1000;

                string milParte = milhares == 1
                    ? "mil"
                    : $"{ConverterInterno(milhares)} mil";

                if (resto == 0)
                    return milParte;

                if (resto < 100)
                    return $"{milParte} e {ConverterInterno(resto)}";

                return $"{milParte} {ConverterInterno(resto)}";
            }

            return numero.ToString(); // fallback
        }
    }


}
