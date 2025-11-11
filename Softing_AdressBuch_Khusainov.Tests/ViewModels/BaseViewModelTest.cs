using NUnit.Framework.Internal;
using Softing_AdressBuch_Khusainov.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Softing_AdressBuch_Khusainov.Tests.ViewModels
{
    internal class BaseViewModelTest
    {
        private class TestViewModel : BaseViewModel
        {
            private string _test = "";
            public bool? SetPropertyReturned = null; 
            public string Test
            {
                get => _test;
                set => SetPropertyReturned = SetProperty(ref _test, value);
            }     
        }

        [Test]
        public void Check_SetProperty_RaisesEvent_ForNewText()
        {
            bool raised = false;
            string propertyName = "";
            TestViewModel viewModel = new TestViewModel();

            viewModel.PropertyChanged += (_, eventArgs) => { raised = true; propertyName = eventArgs.PropertyName; };
            viewModel.Test = "ABC";

            Assert.That(raised, Is.True);
            Assert.That(viewModel.Test, Is.EqualTo("ABC"));
            Assert.That(propertyName, Is.EqualTo("Test"));
            Assert.That(viewModel.SetPropertyReturned, Is.True);
        }

        [Test]
        public void Check_SetProperty_NotRaisesEvent_ForSameText()
        {
            bool raised = false;
            TestViewModel viewModel = new TestViewModel();
            viewModel.Test = "ABC";

            viewModel.PropertyChanged += (_, eventArgs) => raised = true;
            viewModel.Test = "ABC";

            Assert.That(raised, Is.False);
            Assert.That(viewModel.Test, Is.EqualTo("ABC"));
            Assert.That(viewModel.SetPropertyReturned, Is.False);
        }
    }
}
