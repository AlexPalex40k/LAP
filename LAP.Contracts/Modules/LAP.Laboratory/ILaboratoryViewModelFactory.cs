using LAP.Contracts.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAP.Contracts.Modules.LAP.Laboratory
{
    public interface ILaboratoryViewModelFactory
    {
        UiBinding<IModuleViewModel> Create();
    }
}
