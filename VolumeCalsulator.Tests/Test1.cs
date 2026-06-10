using Microsoft.VisualStudio.TestTools.UnitTesting;
using VolumeCalculator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VolumeCalsulator.Tests
{
    [TestClass]
    public class VolumeTests
    {
        [TestMethod]
        public void VerboseTest()
        {
            var length = new Volume(10, MeasureType.m3);
            Assert.AreEqual("10 м.3", length.Verbose());

            length = new Volume(38, MeasureType.ml);
            Assert.AreEqual("38 мл.", length.Verbose());

            length = new Volume(38, MeasureType.l);
            Assert.AreEqual("38 л.", length.Verbose());

            length = new Volume(38, MeasureType.ba);
            Assert.AreEqual("38 баррелей", length.Verbose());
        }

        [TestMethod()]
        public void AddNumberTest()
        {
            var volume = new Volume(1, MeasureType.m3);
            volume = volume + 4.25;
            Assert.AreEqual("5.25 м.3", volume.Verbose());
        }

        [TestMethod()]
        public void SubNumberTest()
        {
            var volume = new Volume(3, MeasureType.m3);
            volume = volume - 1.75;
            Assert.AreEqual("1.25 м.3", volume.Verbose());
        }

        [TestMethod()]
        public void MulByNumberTest()
        {
            var volume = new Volume(3, MeasureType.m3);
            volume = volume * 3;
            Assert.AreEqual("9 м.3", volume.Verbose());
        }

        [TestMethod()]
        public void DivByNumberTest()
        {
            var volume = new Volume(3, MeasureType.m3);
            volume = volume / 3;
            Assert.AreEqual("1 м.3", volume.Verbose());
        }

        [TestMethod()]
        public void MeterToAnyTest()
        {
            Volume volume;

            volume = new Volume(1, MeasureType.m3);
            Assert.AreEqual("1000000 мл.", volume.To(MeasureType.ml).Verbose());

            volume = new Volume(1, MeasureType.m3);
            Assert.AreEqual("1000 л.", volume.To(MeasureType.l).Verbose());

            volume = new Volume(1, MeasureType.m3);
            Assert.AreEqual("6.289822438312567 баррелей", volume.To(MeasureType.ba).Verbose());
        }

        [TestMethod()]
        public void AnyToMeterTest()
        {
            Volume volume;

            volume = new Volume(1, MeasureType.ml);
            Assert.AreEqual("1E-06 м.3", volume.To(MeasureType.m3).Verbose());

            volume = new Volume(1_000, MeasureType.l);
            Assert.AreEqual("1 м.3", volume.To(MeasureType.m3).Verbose());

            volume = new Volume(6.289822, MeasureType.ba);
            var result = volume.To(MeasureType.m3);
            Assert.AreEqual(1.0, result.Value, 0.000001, "Конвертация баррелей в м³ должна давать ~1");
        }

        [TestMethod()]
        public void AddSubKmMetersTest()
        {
            var m3 = new Volume(2, MeasureType.m3);
            var ml = new Volume(1_000_000, MeasureType.ml);

            Assert.AreEqual("3 м.3", (m3 + ml).Verbose());
            Assert.AreEqual("3000000 мл.", (ml + m3).Verbose());

            Assert.AreEqual("-1000000 мл.", (ml - m3).Verbose());
            Assert.AreEqual("1 м.3", (m3 - ml).Verbose());
        }
    }
}
