using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Couteau_Suisse
{
    internal class Test
    {
        ConvertisseurMorse morseConvert = new ConvertisseurMorse();
        string porteur;                 //message qui sera montré dans le fichier

        string message;                 //message avant de le cacher

        string messageCache = "";       //message après être caché

        string text;                    //texte à dechiffrer

        string dechiffre;               //message dechiffré

        string file;                    //fichier à lire

        string morse;                   //message en morse

        string entreeUtilisateur;

        public void ChoisirType()
        {
            Console.WriteLine("=== Stéganographie ===");
            Console.WriteLine("1. Encoder (Cacher un message)");
            Console.WriteLine("2. Décoder (Extraire un message caché)");
            do
            {
                Console.Write("\nVeuillez entrer votre choix : ");
                entreeUtilisateur = Console.ReadLine();

                if (Regex.IsMatch(entreeUtilisateur, "[^1-2]"))
                {
                    Console.WriteLine("Entrée invalide! Ressayer.\n");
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


            

            /*//envoyer à l'endroit choisi
            switch (choixuser)
            {
                case 1:
                    
                    break;
                case 2:
                    break;
            }*/
        }

        public void EncoderTexte()
        {
            do
            {
                //récupérer le chemin de User\Document
                string path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

                //récupérer message porteur et message à cacher
                Console.WriteLine("Texte porteur (ce que l'on verra) :");
                porteur = Console.ReadLine();
                Console.WriteLine("Message secret à cacher (A-Z et espace) :");
                message = Console.ReadLine();

                //si le message porteur est trop petit mettre un message d'erreur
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
            }
            while (true);
        }

        public void DecoderTexte()
        {
            do
            {
                //récupérer le chemin de User\Document
                string path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

                Console.WriteLine("Après avoir mis le fichier dans le bon dossier, insérer le nom du fichier:");

                file = Console.ReadLine();

                StreamReader reader = new StreamReader(Path.Combine(path, file));

                text = reader.ReadToEnd();

                dechiffre = FormerPhrase(Decoder(text));

                Console.WriteLine(dechiffre);
            }
            while(true);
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
    }
}
