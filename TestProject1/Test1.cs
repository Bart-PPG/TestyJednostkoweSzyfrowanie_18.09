using ConsoleApp1;

namespace TestProject1
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestMetodySzyfrujJezeliPusteSlowo()
        {
            Assert.AreEqual("", Szyfr.szyfrowaniePrzestawieniowe(""));
        }

        [TestMethod]
        public void TestMetodySzyfrujJezeliSlowoODlugosciParzystej()
        {
            Assert.AreEqual("badc", Szyfr.szyfrowaniePrzestawieniowe("abcd"));
        }

        [TestMethod]
        public void TestMetodySzyfrujJezeliDlugoscNieParzysta()
        {
            Assert.AreEqual("badce", Szyfr.szyfrowaniePrzestawieniowe("abcde"));
        }

        [TestMethod]
        public void TestMetodySzyfruGaderypolupingJezeliPuste()
        {
            Assert.AreEqual("", Szyfr.szyfrowanieGaderypoluping("","abc"));
        }

        [TestMethod]
        public void TestMetodySzyfruGaderypolupingJezeliPustyklucz()
        {
            Assert.AreEqual("abc", Szyfr.szyfrowanieGaderypoluping("abc", ""));
        }

        [TestMethod]
        public void TestMetodySzyfruGaderypolupingJezeliNiePusteSlowo2znakiKlucz()
        {
            Assert.AreEqual("bacdefgba", Szyfr.szyfrowanieGaderypoluping("abcdefgab", "ab"));
        }


        [TestMethod]
        public void TestMetodySzyfruGaderypolupingJezeliNiePusteSlowoWiecejznakowWKlucz()
        {
            Assert.AreEqual("badcfegbah", Szyfr.szyfrowanieGaderypoluping("abcdefgabh", "abcdef"));
        }

    }
}
