///ETML 
///Auteur : Juliana Mendes Baptista
///Date : 11.11.2026
///Description : Cette classe va prendre la donnée de l'utilisateur pour pouvoir convertir entre différentes bases (octal - decimal || decimal - binaire || etc...)
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization.Formatters;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Couteau_Suisse
{
    internal class ConversionBases
    {
        int intNombreUtilisateur;       // Reprend l'entrée de l'utilisateur pour le chiffre a convertir
        string strNombreUtilisateur;    // Même chose mais en string

        /// <summary>
        /// Méthode qui permet a l'utilisateur de choisir une conversion
        /// </summary>
        public void ChoisirTypeConversion()
        {
            Console.WriteLine("=== Convertisseur de bases ===");
            Console.WriteLine("1. Décimal > Binaire");
            Console.WriteLine("2. Binaire > Décimal ");
            Console.WriteLine("3. Binaire > Octal");
            Console.WriteLine("4. Octal > Binaire");
            Console.WriteLine("5. Décimal > Octal");
            Console.WriteLine("6. Octal > Décimal");
            do
            {
                Console.Write("\nVeuillez entrer votre choix : ");
                string entreeUtilisateur = Console.ReadLine();

                if (Regex.IsMatch(entreeUtilisateur, "[^1-6]"))
                {
                    Console.WriteLine("Entrée invalide! Le choix doit être entre 1 et 6.\n");
                }
                else
                {
                    switch (entreeUtilisateur)
                    {
                        case "1":
                            Console.Clear();
                            ConvertirDe10a2();
                            break;
                        case "2":
                            Console.Clear();
                            ConvertirDe2a10();
                            break;
                        case "3":
                            Console.Clear();
                            ConvertirDe2a8();
                            break;
                        case "4":
                            Console.Clear();
                            ConvertirDe8a2();
                            break;
                        case "5":
                            Console.Clear();
                            ConvertirDe10a8();
                            break;
                        case "6":
                            Console.Clear();
                            ConvertirDe8a10();
                            break;
                    }
                }
            }
            while (true);
        }

        /// <summary>
        /// Méthode qui fait la conversion décimal à binaire
        /// </summary>
        public void ConvertirDe10a2()
        {
            int binaire;                    // Déclaration de variables
            char[] binaireArray;            // Binaire en array
            string binaireResultat = "";    // Resultat binaire

            do
            {
                Console.Write("Entrez un nombre en décimal : ");
                strNombreUtilisateur = Console.ReadLine();
                if (Regex.IsMatch(Convert.ToString(strNombreUtilisateur), "[^0-9]"))
                {
                    Console.WriteLine("Entrée invalide! Une valeur décimal contient que des chiffres.\n");
                }
                else
                {
                    intNombreUtilisateur = Convert.ToInt32(strNombreUtilisateur);
                    while (intNombreUtilisateur > 0)
                    {
                        binaire = intNombreUtilisateur % 2;
                        binaireResultat += binaire;
                        intNombreUtilisateur = intNombreUtilisateur / 2;
                    }

                    // L'algorithm rend un binaire inversé, nous allons le remettre normal
                    // Il est stocker dans un Array pour l'inversé après
                    binaireArray = binaireResultat.ToCharArray();
                    Array.Reverse(binaireArray);
                    binaireResultat = new string(binaireArray);
                    Console.WriteLine($"Résultat en binaire : {binaireResultat}");
                    ContinuerProgram();
                }
            } while (true);
        }

        /// <summary>
        /// Méthode qui fait la conversion binaire à décimal
        /// </summary>
        public void ConvertirDe2a10()
        {
            int valeurDecimal = 0;  // Le résultat de la conversion
            do
            {
                Console.Write("Entrez un nombre en binaire : ");
                strNombreUtilisateur = Console.ReadLine();
                if (Regex.IsMatch(strNombreUtilisateur, "[^0-1]"))
                {
                    Console.WriteLine("Entrée invalide! Une valeur binaire contient seulement des bits de 0 et 1.\n");
                }
                else
                {
                    char[] array = strNombreUtilisateur.ToCharArray();
                    // Inverser puisque c'est 16-8-4-2-1 et pas 1-2-4-8-16
                    Array.Reverse(array);

                    for (int i = 0; i < array.Length; i++)
                    {
                        if (array[i] == '1')
                        {
                            if (i == 0)
                            {
                                valeurDecimal += 1;
                            }
                            else
                            {
                                valeurDecimal += (int)Math.Pow(2, i);
                            }
                        }
                    }
                    Console.WriteLine($"Résultat en décimal : {valeurDecimal}");
                    ContinuerProgram();
                }
            } while (true);
        }

        /// <summary>
        /// Méthode qui fait la conversion binaire à octal
        /// </summary>
        public void ConvertirDe2a8()
        {  
            int modulo;             // Déclaration de variables
            int division;           // Division a utiliser
            char[] nombreBinaire;   // Valeur binaire
            char[] nombreOctal;     // Valeur octal
            string valeurOctal;     // Résultat octal
            do
            {
                Console.Write("Entrez un nombre en binaire : ");
                strNombreUtilisateur = Console.ReadLine();

                if (Regex.IsMatch(strNombreUtilisateur, "[^0-1]"))
                {
                    Console.WriteLine("Entrée invalide! Une valeur binaire contient seulement des bits de 0 et 1.\n");
                }
                else
                {
                    modulo = strNombreUtilisateur.Length % 3;
                    strNombreUtilisateur = new string('0', 3 - modulo) + strNombreUtilisateur;

                    division = strNombreUtilisateur.Length / 3;
                    nombreBinaire = strNombreUtilisateur.ToCharArray();
                    nombreOctal = new char[division];
                    for (int i = 0; i < division; i++)
                    {
                        int digit = nombreBinaire.Skip(3 * i).Take(3).Aggregate(0,
                            (x, v) => (int)v - (int)'0' + 2 * x);

                        // x est la valeur d'accumulation 
                        // v c'est un char '0' ou '1' en bit, qui devient un int 0, 1
                        nombreOctal[i] = (char)(digit + (int)'0');
                        // Convertir int en char
                    }
                    valeurOctal = new string(nombreOctal);
                    Console.WriteLine($"Résultat en octal : {valeurOctal}");
                    ContinuerProgram();
                }
            }
            while (true);
        }

        /// <summary>
        /// Méthode qui fait la conversion octal à binaire
        /// </summary>
        public void ConvertirDe8a2()
        {
            int p = 1;                              // Déclaration de variables
            int valeurDecimal = 0, i = 1, j, d;     // Valeur decimal
            int binaire = 0;                        // Valeur binaire

            do
            {
                Console.Write("Entrez un nombre en octal : ");
                strNombreUtilisateur = Console.ReadLine();
                if (Regex.IsMatch(Convert.ToString(strNombreUtilisateur), "[^0-7]"))
                {
                    Console.WriteLine("Entrée invalide! Une valeur octal contient seulement des bits de 0 et 7.\n");
                }
                else
                {
                    intNombreUtilisateur = Convert.ToInt32(strNombreUtilisateur);

                    // Convertir octal en décimal
                    for (j = intNombreUtilisateur; j > 0; j = j / 10)
                    {
                        d = j % 10;
                        if (i == 1)
                            p = p * 1;
                        else
                            p = p * 8;

                        valeurDecimal = valeurDecimal + (d * p);
                        i++;
                    }

                    // Convertir decimal en binaire
                    i = 1;
                    for (j = valeurDecimal; j > 0; j = j / 2)
                    {
                        binaire = binaire + (valeurDecimal % 2) * i;
                        i = i * 10;
                        valeurDecimal = valeurDecimal / 2;
                    }
                    Console.WriteLine($"Résultat en binaire : {binaire}");
                    ContinuerProgram();
                }
            } while (true);
        }

        /// <summary>
        /// Méthode qui fait la conversion décimal à octal
        /// </summary>
        public void ConvertirDe10a8()
        {
            int octal;                    // Déclaration de variables
            char[] octalArray;            // Les octal en array
            string octalResultat = "";    // Et finalement le resultat de octal

            do
            {
                Console.Write("Entrez un nombre en décimal : ");
                strNombreUtilisateur = Console.ReadLine();
                if (Regex.IsMatch(Convert.ToString(strNombreUtilisateur), "[^0-9]"))
                {
                    Console.WriteLine("Entrée invalide! Une valeur décimal contient que des chiffres.\n");
                }
                else
                {
                    intNombreUtilisateur = Convert.ToInt32(strNombreUtilisateur);
                    while (intNombreUtilisateur > 0)
                    {
                        octal = intNombreUtilisateur % 8;
                        octalResultat += octal;
                        intNombreUtilisateur = intNombreUtilisateur / 8;
                    }

                    // L'algorithm rend un donnée inversé, nous allons le remettre normal
                    // Il est stocker dans un Array pour l'inversé après
                    octalArray = octalResultat.ToCharArray();
                    Array.Reverse(octalArray);
                    octalResultat = new string(octalArray);
                    Console.WriteLine($"Résultat en octal : {octalResultat}");
                    ContinuerProgram();
                }
            } while (true);
        }

        /// <summary>
        /// Méthode qui fait la conversion octal à décimal
        /// </summary>
        public void ConvertirDe8a10()
        {
            int p = 1;                              // Déclaration de variables
            int valeurDecimal = 0, i = 1, j, d;     // Les valeurs decimal

            do
            {
                Console.Write("Entrez un nombre en octal : ");
                strNombreUtilisateur = Console.ReadLine();
                if (Regex.IsMatch(Convert.ToString(strNombreUtilisateur), "[^0-7]"))
                {
                    Console.WriteLine("Entrée invalide! Une valeur octal contient seulement des bits de 0 et 7.\n");
                }
                else
                {
                    intNombreUtilisateur = Convert.ToInt32(strNombreUtilisateur);

                    // Convertir octal en décimal
                    for (j = intNombreUtilisateur; j > 0; j = j / 10)
                    {
                        d = j % 10;
                        if (i == 1)
                            p = p * 1;
                        else
                            p = p * 8;

                        valeurDecimal = valeurDecimal + (d * p);
                        i++;
                    }
                    Console.WriteLine($"Résultat en décimal : {valeurDecimal}");
                    ContinuerProgram();
                }
            } while (true);
        }

        /// <summary>
        /// Méthode qui demande à l'utilisateur s'il veut continuer le program, et si oui, s'il veut faire d'autre type de conversions.
        /// </summary>
        public void ContinuerProgram()
        {
            do
            {
                Console.WriteLine("\n\nVoulez vous continuer a convertir? (O/N) : ");
                string entreeUser = Console.ReadLine().ToUpper();

                switch (entreeUser)
                {
                    case "O":
                        do
                        {
                            Console.WriteLine("Voulez vous changer de type de conversion? (O/N) : ");
                            string entreeUtilisateur = Console.ReadLine().ToUpper();
                            switch (entreeUtilisateur)
                            {
                                case "O":
                                    Console.Clear();
                                    Program.ChoisirConvertisseur();
                                    break;
                                case "N":
                                    Console.Clear();
                                    ChoisirTypeConversion();
                                    break;
                            }
                        }
                        while (true);
                    case "N":
                        Environment.Exit(0);
                        break;
                }
            }
            while (true);
        }
    }
}
