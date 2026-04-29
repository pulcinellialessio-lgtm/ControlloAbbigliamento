namespace ControlloAbbigliamento
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<double> prezzo = new List<double>();
            List<string> nome = new List<string>();
            List<string> categorieTot = new List<string>();

            string[] file = File.ReadAllLines("prodotti_abbigliamento.csv");

            for (int i = 1; i < file.Length; i++)
            {
                string[] riga = file[i].Split(",");
                riga[3] = riga[3].Replace(".", ",");
                prezzo.Add(Convert.ToDouble(riga[3]));

                nome.Add(riga[1]);
                categorieTot.Add(riga[2]);
            }

            double media = 0, somma = 0;

            foreach(double i  in prezzo)
            {
                somma = somma + i;
                Console.WriteLine(i);
            }

            media = somma / prezzo.Count;
            Console.WriteLine(media);




            Console.WriteLine();
            List<string> disponibilità = new List<string>();

            for (int i = 1; i < file.Length; i++)
            {
                string[] riga = file[i].Split(",");
                disponibilità.Add(riga[4]);
            }

            int nonDisponibili = 0;

            foreach(string i in disponibilità)
            {
                if(i == "Non disponibile")
                {
                    nonDisponibili++;
                }
            }

            Console.WriteLine("Prodotti non disponibili: " + nonDisponibili);




            Console.WriteLine();
            List<string> categorie = new List<string>();
            bool trovato = false;

            for (int i = 1; i < file.Length; i++)
            {
                string[] riga = file[i].Split(",");
                trovato = false;

                for(int j = 0; j < categorie.Count; j++)
                {
                    if (riga[2] == categorie[j])
                    {
                        trovato = true;
                    }
                }

                if(trovato == false)
                {
                    categorie.Add(riga[2]);
                }
            }

            Console.WriteLine("Ci sono " + categorie.Count + " categorie");



            Console.WriteLine();
            List<double> inflazione = new List<double>();

            for (int i = 1; i < file.Length; i++)
            {
                string[] riga = file[i].Split(",");
                riga[3] = riga[3].Replace(".", ",");
                inflazione.Add(Convert.ToDouble(riga[3]));
            }

            double perc = 0;

            for(int i = inflazione.Count - 1; i>= 0; i--)
            {
                perc = 0;
                perc = (inflazione[i] * 10) / 100;
                inflazione[i] = inflazione[i] + perc;
            }

            foreach(double i in inflazione)
            {
                Console.WriteLine(i);
            }

            using (StreamWriter sw = new StreamWriter("prodotti_abbligliamento_aggiornati"))
            {
                sw.WriteLine("ID,Nome,Categoria,Prezzo,Disponibilita");

                for(int i = 0; i < prezzo.Count; i++)
                {
                    sw.WriteLine((i + 1) + "," + nome[i] + "," + categorieTot[i] + "," + inflazione[i] + "," + disponibilità[i]);
                }
            }

            foreach(string c in categorie)
            {
                using (StreamWriter sw = new StreamWriter(c + ".txt"))
                {
                        sw.WriteLine(categorie);
                }
            }


        }
    }
}
