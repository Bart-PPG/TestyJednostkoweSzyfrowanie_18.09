using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Szyfr
    {
        public static string szyfrowaniePrzestawieniowe(string SlowoDozaszyfrowania)
        {
            string zaszyfrowaneSlowo = "";

            for (int i = 0; i < SlowoDozaszyfrowania.Length-1; i = i+2)
            {
                zaszyfrowaneSlowo = zaszyfrowaneSlowo + SlowoDozaszyfrowania[i+1] +SlowoDozaszyfrowania[i];
            }
            if(SlowoDozaszyfrowania.Length%2 == 1)
            {
                zaszyfrowaneSlowo = zaszyfrowaneSlowo + SlowoDozaszyfrowania[SlowoDozaszyfrowania.Length - 1];
            }

            return zaszyfrowaneSlowo;

        }
        public static string szyfrowanieGaderypoluping(string slowoDoSzyfrowania,string klucz)
        {
            string zaszyfrowaneSlowo = "";

            for (int i = 0;i< slowoDoSzyfrowania.Length; i++)
            {
                if(klucz.Length == 0)
                {
                    return slowoDoSzyfrowania;
                }
                char literka = slowoDoSzyfrowania[i];
                int indeksWKluczu = klucz.IndexOf(literka);
                if(indeksWKluczu == -1)
                {
                    zaszyfrowaneSlowo += literka;
                }
                else if(indeksWKluczu%2 == 0)
                {
                    zaszyfrowaneSlowo += klucz[indeksWKluczu + 1];
                }
                else
                {
                    zaszyfrowaneSlowo += klucz[indeksWKluczu - 1];
                }
            }

            return zaszyfrowaneSlowo;
        }

    }
}
