///ETML 
///Auteur : Juliana Mendes Baptista
///Date : 11.11.2026
///Description : Cette classe va faire la convertion d'un texte normal en code morse
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Couteau_Suisse
{
    internal class ConvertisseurMorse
    {
        string phraseAConvertir;    // Pour la phrase a convertir

        /// <summary>
        /// Méthode que prend l'entrée de l'utilisateur, la transforme tout en majuscule et les accents en sans accents
        /// </summary>
        public void ConvertirEnMorse()
        {
            do
            {
                Console.Write("Entrez le texte que vous voulez convertir : ");
                string entreeDUtilisateur = Console.ReadLine();
                // Le prochaines deux lignes font la convertion du texte avec accents en texte sans accents.
                entreeDUtilisateur = entreeDUtilisateur.Normalize(NormalizationForm.FormD);
                var texteNormal = entreeDUtilisateur.Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark).ToArray();
                // Cette fonction va mettre tout le texte en majuscule.
                string texteMajuscule = new string(texteNormal).Normalize(NormalizationForm.FormC).ToUpper();
                string convertirPhrase = AjouterCodeMorse(texteMajuscule);
                if (entreeDUtilisateur == "")
                {
                    Console.WriteLine("Entrée invalide! Vous devez entrer une valeur, pas de vide! \n");
                }
                else
                {
                    Console.WriteLine($"\nRésultat de la conversion en code morse :\n{phraseAConvertir}");
                    ContinuerProgram();
                }
            }
            while (true);
        }

        /// <summary>
        /// Méthode qui va prendre l'entrée de l'utilisateur, comparer chaque lettre, la convertir, la retourner pour l'afficher
        /// </summary>
        /// <param name="entreeUtilisateur"></param>
        /// <returns></returns>
        public string AjouterCodeMorse(string entreeUtilisateur)
        {
            foreach (var letter in entreeUtilisateur)
            {
                switch (letter)
                {
                    case 'A':
                        phraseAConvertir += ".-";
                        break;
                    case 'B':
                        phraseAConvertir += "-...";
                        break;
                    case 'C':
                        phraseAConvertir += "-.-.";
                        break;
                    case 'D':
                        phraseAConvertir += "-..";
                        break;
                    case 'E':
                        phraseAConvertir += ".";
                        break;
                    case 'F':
                        phraseAConvertir += "..-.";
                        break;
                    case 'G':
                        phraseAConvertir += "--.";
                        break;
                    case 'H':
                        phraseAConvertir += "....";
                        break;
                    case 'I':
                        phraseAConvertir += "..";
                        break;
                    case 'J':
                        phraseAConvertir += ".---";
                        break;
                    case 'K':
                        phraseAConvertir += "-.-";
                        break;
                    case 'L':
                        phraseAConvertir += ".-..";
                        break;
                    case 'M':
                        phraseAConvertir += "--";
                        break;
                    case 'N':
                        phraseAConvertir += "-.";
                        break;
                    case 'O':
                        phraseAConvertir += "---";
                        break;
                    case 'P':
                        phraseAConvertir += ".--.";
                        break;
                    case 'Q':
                        phraseAConvertir += "--.-";
                        break;
                    case 'R':
                        phraseAConvertir += ".-.";
                        break;
                    case 'S':
                        phraseAConvertir += "...";
                        break;
                    case 'T':
                        phraseAConvertir += "-";
                        break;
                    case 'U':
                        phraseAConvertir += "..-";
                        break;
                    case 'V':
                        phraseAConvertir += "...-";
                        break;
                    case 'W':
                        phraseAConvertir += ".--";
                        break;
                    case 'X':
                        phraseAConvertir += "-..-";
                        break;
                    case 'Y':
                        phraseAConvertir += "-.--";
                        break;
                    case 'Z':
                        phraseAConvertir += "--..";
                        break;
                    case '0':
                        phraseAConvertir += "-----";
                        break;
                    case '1':
                        phraseAConvertir += ".----";
                        break;
                    case '2':
                        phraseAConvertir += "..---";
                        break;
                    case '3':
                        phraseAConvertir += "...--";
                        break;
                    case '4':
                        phraseAConvertir += "....-";
                        break;
                    case '5':
                        phraseAConvertir += ".....";
                        break;
                    case '6':
                        phraseAConvertir += "-....";
                        break;
                    case '7':
                        phraseAConvertir += "--...";
                        break;
                    case '8':
                        phraseAConvertir += "---..";
                        break;
                    case '9':
                        phraseAConvertir += "----.";
                        break;
                    case ' ':
                        phraseAConvertir += "/";
                        break;
                    default:
                        break;
                }
                phraseAConvertir += " ";
            }
            return phraseAConvertir;
        }

        /// <summary>
        /// Méthode qui demande à l'utilisateur s'il veut continuer le program, et si oui, s'il veut faire d'autre type de conversions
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
                                    phraseAConvertir = "";
                                    ConvertirEnMorse();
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
