///ETML 
///Auteur : Juliana Mendes Baptista
///Date : 11.11.2026
///Description : Cette classe va faire la steganographie, de encoder et decoder les données des utilisateurs
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Couteau_Suisse
{
    internal class Steganographie
    {
        ConvertisseurMorse morseConvert = new ConvertisseurMorse();

        string porteur;                 // Message qui sera montré dans le fichier
        string message;                 // Message avant de le cacher
        string messageCache = "";       // Message après être caché
        string text;                    // Texte à dechiffrer
        string dechiffre;               // Message dechiffré
        string fichier;                 // Fichier à lire
        string morse;                   // Message en morse
        string entreeUtilisateur;       // Entrée de l'utilisateur

        /// <summary>
        /// Méthode qui permet a l'utilisateur de choisir entre les deux options
        /// </summary>
        public void ChoisirType()
        {
            Console.WriteLine("=== Stéganographie ===");
            Console.WriteLine("1. Encoder (Cacher un message)");
            Console.WriteLine("2. Décoder (Extraire un message caché)");
            do
            {
                Console.Write("\nVeuillez entrer votre choix : ");
                string entreeUtilisateur = Console.ReadLine();

                if (Regex.IsMatch(entreeUtilisateur, "[^1-2]"))
                {
                    Console.WriteLine("Entrée invalide! Vous devez choisir une option entre 1 et 2.\n");
                }
                else
                {
                    switch (entreeUtilisateur)
                    {
                        case "1":
                            Console.Clear();
                            EncoderTexte();
                            break;
                        case "2":
                            Console.Clear();
                            DecoderTexte();
                            break;
                    }
                }
            }
            while (true);
        }

        /// <summary>
        /// Cette méthode va encoder le texte fourni par l'utilisateur
        /// </summary>
        public void EncoderTexte()
        {
            do
            {
                // Récupérer le chemin de User\Document
                string path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

                // Récupérer message porteur et message à cacher
                Console.WriteLine("Texte porteur (ce que l'on verra) :");
                porteur = Console.ReadLine();
                Console.WriteLine("Message secret à cacher (A-Z et espace) :");
                message = Console.ReadLine();

                // Si le message porteur est trop petit mettre un message d'erreur
                if (porteur.Length < message.Length)
                {
                    Console.WriteLine("Le texte porteur est trop court, veuillez réessayer");
                }
                else
                {
                    morse = morseConvert.AjouterCodeMorse(message.ToUpper());

                    messageCache = MorseSecret(morse) + porteur;

                    using (StreamWriter outputFile = new StreamWriter(Path.Combine(path, "stegano.txt")))
                    {
                        outputFile.WriteLine(messageCache);
                    }

                    Console.WriteLine("Le texte avec stéganographie a été sauvegardé dans le fichier stegano.txt");
                    Console.WriteLine(path);
                }
                ContinuerProgram();
            }
            while (true);
        }

        /// <summary>
        /// Cette méthode va decoder la donnée fourni par l'utilisateur
        /// </summary>
        public void DecoderTexte()
        {
            do
            {
                // Récupérer le chemin de User\Document
                string path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

                Console.WriteLine("Après avoir mis le fichier dans le bon dossier, insérer le nom du fichier:");

                fichier = Console.ReadLine();

                StreamReader reader = new StreamReader(Path.Combine(path, fichier));

                text = reader.ReadToEnd();

                dechiffre = FormerPhrase(Decoder(text));

                Console.WriteLine(dechiffre);
                ContinuerProgram();
            }
            while (true);
        }

        /// <summary>
        /// Transforme le morse normal en morse caché
        /// </summary>
        /// <param name="morse">message à cacher en morse</param>
        /// <returns>message caché</returns>
        public static string MorseSecret(string morse)
        {
            string phrase = "";

            foreach (char letter in morse)
            {
                switch (letter)
                {
                    case '.':
                        phrase += "\u200B";
                        break;
                    case '-':
                        phrase += "\u200C";
                        break;
                    case ' ':
                        phrase += "\u200D";
                        break;
                    case '/':
                        phrase += "\u2060";
                        break;
                    default:
                        phrase += "";
                        break;
                }
            }

            return phrase;
        }

        /// <summary>
        /// Transforme le morse caché en morse normal
        /// </summary>
        /// <param name="morse">message caché</param>
        /// <returns>le message caché en morse normal</returns>
        public static string Decoder(string morse)
        {
            string phrase = "";

            foreach (char letter in morse)
            {
                switch (letter)
                {
                    case '\u200B':
                        phrase += ".";
                        break;
                    case '\u200C':
                        phrase += "-";
                        break;
                    case '\u200D':
                        phrase += " ";
                        break;
                    case '\u2060':
                        phrase += "/";
                        break;
                    default:
                        phrase += "";
                        break;
                }
            }

            return phrase;
        }

        /// <summary>
        /// Transforme un message en morse en un message en lettres majuscules
        /// </summary>
        /// <param name="valueUser">message en morse</param>
        /// <returns>La phrase parfaitement reconstitué</returns>
        static string FormerPhrase(string valueUser)
        {
            string phrase = "";
            string phrasetrad = "";

            foreach (char letter in valueUser)
            {
                switch (letter)
                {
                    case ' ':
                        phrasetrad += Demorser(phrase);
                        phrase = "";
                        break;
                    case '/':
                        phrasetrad += " ";
                        phrase = "";
                        break;
                    default:
                        phrase += letter;
                        break;
                }
            }

            phrasetrad += Demorser(phrase);
            phrase = "";

            if (phrasetrad == "")
            {
                phrasetrad = "Valeur vide, rien n'est caché.";
            }

            return phrasetrad;
        }

        /// <summary>
        /// transforme le morse en lettres
        /// </summary>
        /// <param name="valueUser">partie du message en morse</param>
        /// <returns>la partie du message choisi en lettres</returns>
        static string Demorser(string valueUser)
        {
            string mot = "";

            switch (valueUser)
            {
                case ".-":
                    mot += "A";
                    break;
                case "-...":
                    mot += "B";
                    break;
                case "-.-.":
                    mot += "C";
                    break;
                case "-..":
                    mot += "D";
                    break;
                case ".":
                    mot += "E";
                    break;
                case "..-.":
                    mot += "F";
                    break;
                case "--.":
                    mot += "G";
                    break;
                case "....":
                    mot += "H";
                    break;
                case "..":
                    mot += "I";
                    break;
                case ".---":
                    mot += "J";
                    break;
                case "-.-":
                    mot += "K";
                    break;
                case ".-..":
                    mot += "L";
                    break;
                case "--":
                    mot += "M";
                    break;
                case "-.":
                    mot += "N";
                    break;
                case "---":
                    mot += "O";
                    break;
                case ".--.":
                    mot += "P";
                    break;
                case "--.-":
                    mot += "Q";
                    break;
                case ".-.":
                    mot += "R";
                    break;
                case "...":
                    mot += "S";
                    break;
                case "-":
                    mot += "T";
                    break;
                case "..-":
                    mot += "U";
                    break;
                case "...-":
                    mot += "V";
                    break;
                case ".--":
                    mot += "W";
                    break;
                case "-..-":
                    mot += "X";
                    break;
                case "-.--":
                    mot += "Y";
                    break;
                case "--..":
                    mot += "Z";
                    break;
                case "/":
                    mot += " ";
                    break;
                default:
                    mot += "";
                    break;
            }

            return mot;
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
                                    ChoisirType();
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
