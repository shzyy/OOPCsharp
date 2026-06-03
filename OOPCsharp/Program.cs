using OOPCsharp;
using System.Net.WebSockets;
using System.Numerics;
using OOPCsharp;

namespace OOPCsharp
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Koolihaldus minuKool = new Koolihaldus();
            List<ITööline> palgasaajad = new List<ITööline>();
            Random rnd = new Random();
            ITööline[] toolised = new ITööline[2]
            {
                new Õpilane(),
                new Õpetaja()
            };
            string[] õpetajaNimed = { "Fartnajt", "Dzonatan", "TungTung", "Sahur", "Lobanov" };
            int[] õpetajaSünniaastad = { 1975, 1982, 1990, 1995, 1988 };
            string[] ained = { "programmeerimine", "matemaatika", "füüsika", "keemia", "eesti keel" };
            double[] tunnitasud = { 13.8, 15.0, 12.5, 14.2, 16.0 };
            int[] tunnidKuus = { 120, 130, 140, 150, 160 };

            string[] õpilasNimed = { "Yarik", "Lishaj", "Misterbist", "Kaicinat", "Bogatir" };
            int[] õpilasSünniaastad = { 2005, 2006, 2007, 2008, 2009 };
            string[] koolid = { "TTHK", "Ülikool", "Tallinna Reaalkool" };
            int[] klassid = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12 };

            int[] puudumised = { 0, 5, 10, 13, 20 };

            Õppevorm[] vormid = (Õppevorm[])Enum.GetValues(typeof(Õppevorm)); // teeb list

            for (int i = 0; i < 5; i++)
            {

                int randomIsik = rnd.Next(0, 2);
                var tooline = toolised[randomIsik];
                switch (tooline)
                {
                    case Õpilane:

                        Õpilane õpilane = new Õpilane();
                        õpilane.Nimi = õpilasNimed[rnd.Next(1, 5)];
                        õpilane.Sünniaasta = õpilasSünniaastad[rnd.Next(1, 5)];
                        õpilane.Kool = koolid[rnd.Next(1, 3)];
                        õpilane.Klass = klassid[rnd.Next(1, 12)];
                        õpilane.Keskminehinne = rnd.NextDouble() * 5;
                        õpilane.Puudumised = puudumised[rnd.Next(1, 5)];
                        õpilane.SotsiaalAmet = rnd.Next(2) == 0;
                        õpilane.Staatus = vormid[rnd.Next(vormid.Length)];

                        õpilane.Kirjelda();
                        õpilane.Õpi();
                        õpilane.ArvutaPalk();
                        minuKool.LisaInimene(õpilane);
                        palgasaajad.Add(õpilane);
                        break;


                    case Õpetaja:

                        Õpetaja õpetaja = new Õpetaja();
                        õpetaja.Nimi = õpetajaNimed[rnd.Next(1, 5)];
                        õpetaja.Sünniaasta = õpetajaSünniaastad[rnd.Next(1, 5)];
                        õpetaja.Aine = ained[rnd.Next(1, 5)];
                        õpetaja.Tunnitasu = tunnitasud[rnd.Next(1, 5)];
                        õpetaja.Tunnidkuus = tunnidKuus[rnd.Next(1, 5)];
                        palgasaajad.Add(õpetaja);
                        õpetaja.Kirjelda();
                        õpetaja.Õpeta();
                        minuKool.LisaInimene(õpetaja);
                        break;
                    default:
                        break;
                }




            }
            Console.WriteLine("VÄLJAMAKSED");
            foreach (ITööline isik in palgasaajad)
            {
                string tüüp = isik.VäljamakseTüüp.ToString();
                Console.WriteLine($"{tüüp}. summa: {isik.ArvutaPalk()} eurot. {((Isik)isik).Nimi}le");

            }

            Console.WriteLine("\nMINU KOOL");
            minuKool.KuvaKõik();
        }
    }
}