using System;
using System.Collections.Generic;
using System.Text;

namespace OOPCsharp
{
    public class Koolihaldus
    {
        private List<Isik> inimesed = new List<Isik>();
        public void LisaInimene(Isik isik)
        {
            inimesed.Add(isik);
        }
        public void KuvaKõik()
        {
            Console.WriteLine("kooli nimekiri");
            foreach (var isik in inimesed)
            {
                isik.Kirjelda();
            }
        }
    }


}
