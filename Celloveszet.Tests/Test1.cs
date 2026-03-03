using celloveszetCLI;

namespace Celloveszet.Tests
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        [DataRow("Test1;22;29;12;23", 29)]
        [DataRow("Test2;16;45;87;33", 87)]
        [DataRow("Test3;96;49;67;45", 96)]
        [DataRow("Test4;44;3;12;77", 77)]
        public void LegnagyobbTests(string sor, int eredmeny)
        {
            Cellovo cellovo = new(sor);
            Assert.AreEqual(eredmeny, cellovo.Legnagyobb());
        }
    }
}
