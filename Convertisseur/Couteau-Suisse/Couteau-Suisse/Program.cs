using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Couteau_Suisse
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ChoisirConvertisseur();
        }

        public static void ChoisirConvertisseur()
        {
            ConvertisseurMorse morse = new ConvertisseurMorse();
            ConversionBases bases = new ConversionBases();
            Steganographie steganographie = new Steganographie();

            Console.WriteLine("=== Couteau Suisse – Utilitaires ===");
            Console.WriteLine("1. Convertir du texte en code Morse");
            Console.WriteLine("2. Convertir des nombres entre différentes bases (Décimal <> Binaire <> Octal)");
            Console.WriteLine("3. Stéganographie");
            do
            {
                Console.Write("Veuillez entrer votre choix : ");
                string entreeUtilisateur = Console.ReadLine();

                if (Regex.IsMatch(entreeUtilisateur, "[^1-3]"))
                {
                    Console.WriteLine("Entrée invalide! Ressayer.\n");
                }

                switch (entreeUtilisateur)
                {
                    case "1":
                        Console.Clear();
                        morse.ConvertirEnMorse();
                        break;
                    case "2":
                        Console.Clear();
                        bases.ChoisirTypeConversion();
                        break;
                    case "3":
                        Console.Clear();
                        steganographie.ChoisirType();
                        break;
                }
            }
            while (true);
        }
    }
}
