using Softing_AdressBuch_Khusainov.Converters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace Softing_AdressBuch_Khusainov.Tests.Converters
{
    internal class BoolToSortDirectionConverterTest
    {
        private IValueConverter _converter;
        [SetUp]
        public void Setup()
        {
            _converter = new BoolToSortDirectionConverter();
        }

        [Test]
        public void ConvertTrue_Successful()
        {
           var result = _converter.Convert(true, null, null, null);
            Assert.That(result, Is.Not.Null);
            Assert.That(result, Is.InstanceOf<string>());
            Assert.That(result, Is.EqualTo("Sort Richtung A-Z"));
        }

        [Test]
        public void ConvertFalse_Successful()
        {
            var result = _converter.Convert(false, null, null, null);
            Assert.That(result, Is.Not.Null);
            Assert.That(result, Is.InstanceOf<string>());
            Assert.That(result, Is.EqualTo("Sort Richtung Z-A"));
        }

        [Test]
        public void ConvertBack_WithException()
        {
            Assert.Catch(()=>_converter.ConvertBack(true, null, null, null));
        }
    }
}
