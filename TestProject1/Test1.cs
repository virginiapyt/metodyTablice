using metodyTablice;

namespace TestProject1
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestMethod1()
        {
            Assert.AreEqual(true, Liczby.CzyPierwsza(13));
            Assert.AreEqual(false, Liczby.CzyPierwsza(100));
        }

        [TestMethod]
        public void TestMethod2()
        {
            Assert.AreEqual(false, Liczby.CzyPierwsza(25));
            
        }
        [TestMethod]
        public void TestMethod3()
        {
            CollectionAssert.AreEqual(new int[] {1,5,25}, Liczby.Dzielniki(25));
            CollectionAssert.AreEqual(new int[] {1,29}, Liczby.Dzielniki(29));
            CollectionAssert.AreEqual(new int[] {2,2,2,2,2}, Liczby.Rozklad(32));
            CollectionAssert.AreEqual(new int[] {3,5,7}, Liczby.Rozklad(105));
            CollectionAssert.AreEqual(new int[] {29}, Liczby.Rozklad(29));

        }


    }
}

