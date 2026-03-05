using System;


namespace Impiccato

{

    internal class Program

    {

        

        static string ScegliParola(string[] parole)

        {

            Random rnd = new Random();

            int posizione = rnd.Next(parole.Length);

            return parole[posizione];

        }


        

        static void MostraParola(char[] parola)

        {

            for (int i = 0; i < parola.Length; i++)

            {

                Console.Write(parola[i] + " ");

            }

            Console.WriteLine();

        }


        

        static void Gioca(string parolaSegreta)

        {

            int tentativi = 7;
            int indizi = 2;


            char[] parolaIndovinata = new char[parolaSegreta.Length];


            for (int i = 0; i < parolaIndovinata.Length; i++)

            {

                parolaIndovinata[i] = '_';

            }


            string lettereUsate = "";


            while (tentativi > 0)

            {

                Console.WriteLine("Parola da indovinare:");

                MostraParola(parolaIndovinata);


                Console.WriteLine("Lettere già provate: " + lettereUsate);

                Console.WriteLine("Tentativi rimasti: " + tentativi);

                Console.WriteLine("Indizi rimasti: " + indizi);

                Console.WriteLine("  +---+");
                Console.WriteLine("  |   |");

                if (tentativi <= 6)
                {
                    Console.WriteLine("  O   |");      
                }

                if (tentativi <= 5)
                {
                    Console.WriteLine("  O   |");
                    Console.WriteLine("  |   |");       
                }

                if (tentativi <= 4)
                {
                    Console.WriteLine("  O   |");
                    Console.WriteLine("  |   |");
                    Console.WriteLine(" /|   |");       
                }

                if (tentativi <= 3)
                {

                    Console.WriteLine("  O   |");
                    Console.WriteLine("  |   |");
                    Console.WriteLine(" /|   |");
                    Console.WriteLine(" /|\\  |");      
                }

                if (tentativi <= 2)
                {

                    Console.WriteLine("  O   |");
                    Console.WriteLine("  |   |");
                    Console.WriteLine(" /|   |");
                    Console.WriteLine(" /|\\  |");
                    Console.WriteLine(" /    |");       
                }

                if (tentativi <= 1)
                {
                    Console.WriteLine("  O   |");
                    Console.WriteLine("  |   |");
                    Console.WriteLine(" /|   |");
                    Console.WriteLine(" /|\\  |");
                    Console.WriteLine(" /    |");
                    Console.WriteLine(" / \\  |");      
                }

                

                if (indizi > 0)
                {
                    Console.Write("Vuoi usare un indizio? (s/n): ");
                    string risposta = Console.ReadLine();
                    if (risposta == "s")
                    {
                        Random rnd = new Random();
                        int pos = rnd.Next(parolaSegreta.Length);
                        parolaIndovinata[pos] = parolaSegreta[pos];
                        indizi--;
                        Console.WriteLine("Indizio usato!");
                        MostraParola(parolaIndovinata);
                    }
                }


                Console.Write("Inserisci una lettera: ");

                char lettera = Convert.ToChar(Console.ReadLine());


                if (lettereUsate.Contains(lettera))

                {

                    Console.WriteLine("Hai già provato questa lettera!");

                }

                else

                {

                    lettereUsate = lettereUsate + lettera;


                    if (parolaSegreta.Contains(lettera))

                    {

                        for (int i = 0; i < parolaSegreta.Length; i++)

                        {

                            if (parolaSegreta[i] == lettera)

                            {

                                parolaIndovinata[i] = lettera;

                            }

                        }

                    }

                    else

                    {

                        tentativi--;

                        Console.WriteLine("Lettera sbagliata!");

                    }

                }

                string parolaCorrente = new string(parolaIndovinata);

                if (parolaCorrente == parolaSegreta)
                {
                    Console.WriteLine("Complimenti! Hai indovinato la parola!");
                    return;
                }

            }


            Console.WriteLine("Hai finito i tentativi!");

            Console.WriteLine("La parola era: " + parolaSegreta);

        }


        static void Main(string[] args)

        {

            string[] Sportfacile = { "calcio", "basket", "rugby", "tennis", "boxe" };

            string[] Sportmedio = { "badminton", "pallanuoto", "arrampicata", "scherma", "equitazione" };

            string[] Sportdifficile = { "curling", "pallamano", "skateboard", "kickboxing", "motocross" };


            string[] Animalifacile = { "cane", "gatto", "leone", "lupo", "orso" };

            string[] Animalimedio = { "ghepardo", "canguro", "ippopotamo", "pinguino", "scoiattolo" };

            string[] Animalidifficile = { "ornitorinco", "axolotl", "carpa", "civetta", "lemure" };


            string[] Filmfacili = { "titanic", "jumanji", "frozen", "avatar", "gladiatore" };

            string[] Filmmedio = { "shrek", "coco", "thor", "skyfall", "inception" };

            string[] Filmdifficile = { "zodiac", "moonlight", "interstellar", "birdman", "thetrumanshow" };


            Console.WriteLine("Benvenuto nel gioco dell'impiccato!");


            Console.WriteLine("Scegli la categoria:");

            Console.WriteLine("1 - Sport");

            Console.WriteLine("2 - Animali");

            Console.WriteLine("3 - Film");

            int scelta = Convert.ToInt32(Console.ReadLine());


            Console.WriteLine("Scegli la difficoltà:");

            Console.WriteLine("1 - Facile");

            Console.WriteLine("2 - Medio");

            Console.WriteLine("3 - Difficile");

            int difficolta = Convert.ToInt32(Console.ReadLine());


            

            string[] parole = new string[0];


            if (scelta == 1) // Sport

            {

                if (difficolta == 1)

                    parole = Sportfacile;

                else if (difficolta == 2)

                    parole = Sportmedio;

                else

                    parole = Sportdifficile;

            }

            else if (scelta == 2) // Animali

            {

                if (difficolta == 1)

                    parole = Animalifacile;

                else if (difficolta == 2)

                    parole = Animalimedio;

                else

                    parole = Animalidifficile;

            }

            else if (scelta == 3) // Film

            {

                if (difficolta == 1)

                    parole = Filmfacili;

                else if (difficolta == 2)

                    parole = Filmmedio;

                else

                    parole = Filmdifficile;

            }


            string parolaSegreta = ScegliParola(parole);


            Gioca(parolaSegreta);

        }

    }

}

