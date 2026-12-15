using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MissionPlanner.Utilities.Tests
{
    [TestClass]
    public class SitlWindTests
    {
        [TestMethod]
        public void ParametersInOrder()
        {
            var wind = new SitlWind(5, 270, 2);
            Assert.AreEqual(3, wind.Parameters.Count);
            Assert.AreEqual("SIM_WIND_SPD", wind.Parameters[0].Key);
            Assert.AreEqual(5.0, wind.Parameters[0].Value);
            Assert.AreEqual("SIM_WIND_DIR", wind.Parameters[1].Key);
            Assert.AreEqual(270.0, wind.Parameters[1].Value);
            Assert.AreEqual("SIM_WIND_TURB", wind.Parameters[2].Key);
            Assert.AreEqual(2.0, wind.Parameters[2].Value);
        }

        [TestMethod]
        public void ValuesKeptInRange()
        {
            var wind = new SitlWind(-3, -90, 99);
            Assert.AreEqual(0, wind.Speed);
            Assert.AreEqual(270, wind.Direction);
            Assert.AreEqual(SitlWind.MaxGust, wind.Gust);
            Assert.AreEqual(0, new SitlWind(5, 360, 0).Direction);
            Assert.AreEqual(SitlWind.MaxSpeed, new SitlWind(100, 0, 0).Speed);
        }

        [TestMethod]
        public void ParamFileForSitlDefaults()
        {
            // SITL reads "NAME value" lines; '#' starts a comment
            var lines = new SitlWind(7, 45, 3).ToParamFile().Split('\n');
            Assert.IsTrue(lines[0].StartsWith("#"));
            Assert.AreEqual("SIM_WIND_SPD 7", lines[1]);
            Assert.AreEqual("SIM_WIND_DIR 45", lines[2]);
            Assert.AreEqual("SIM_WIND_TURB 3", lines[3]);
        }
    }
}
