///ETML 
///Auteur : Juliana Mendes Baptista
///Date : 11.11.2026
///Description : Cette classe va tout simplement prendre la donnée de l'utilisateur pour l'envoyer sur le type de convertion qu'il veut faire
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
        /// <summary>
        /// Méthode main du code qui appelle la méthode de choisir le type de convertion
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            ChoisirConvertisseur();
        }

        /// <summary>
        /// Cette méthode demande à l'utilisateur quelle convertion il veut faire, et le renvoie sur la bonne classe pour la convertion
        /// </summary>
        public static void ChoisirConvertisseur()
        {
            ConvertisseurMorse morse = new ConvertisseurMorse();    // Pour avoir accèss aux méthodes de la classe
            ConversionBases bases = new ConversionBases();          //
            Steganographie steganographie = new Steganographie();   //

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
                    Console.WriteLine("Entrée invalide! La valeur doit être une des options de 1 à 3.\n");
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
