using Softing_AdressBuch_Khusainov.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Softing_AdressBuch_Khusainov.Tests.Core
{
    internal class DelegateCommandTest
    {

        [Test]
        public void ExecuteWithCanExecuteTrue_ShouldExecute()
        {
            bool executed = false;
            ICommand delegateCommand = new DelegateCommand(x => executed = true, x => true);
            Assert.That(delegateCommand.CanExecute(null), Is.True);
            if (delegateCommand.CanExecute(null)) 
                delegateCommand.Execute(null);

            Assert.That(executed, Is.True);
        }


        [Test]
        public void ExecuteWithCanExecuteFalse_ShouldNotExecute()
        {
            bool executed = false;
            ICommand delegateCommand = new DelegateCommand(x => executed = true, x => false);
            if(delegateCommand.CanExecute(null))
                delegateCommand.Execute(null);
            
            Assert.That(executed, Is.False);
        }

        [Test]
        public void ExecuteWithNoCanExecute_ShouldExecute()
        {
            bool executed = false;
            ICommand delegateCommand = new DelegateCommand(x => executed = true);
            Assert.That(delegateCommand.CanExecute(null), Is.True);
            if (delegateCommand.CanExecute(null)) 
                delegateCommand.Execute(null);

            Assert.That(executed, Is.True);
        }

        [Test]
        public void EventRaise_Check()
        {
            bool executed = false;
            bool eventRaised = false;
            DelegateCommand delegateCommand = new DelegateCommand(x => executed = true);

            delegateCommand.CanExecuteChanged += ((_,_) => eventRaised = true);
            delegateCommand.RaiseCanExecuteChanged();

            Assert.That(delegateCommand.CanExecute(null), Is.True);
            Assert.That(executed, Is.False);
            Assert.That(eventRaised, Is.True);
        }
    }
}
