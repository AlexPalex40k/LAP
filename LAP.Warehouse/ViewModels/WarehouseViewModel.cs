using System.Collections.ObjectModel;
using LAP.Resources;
using LAP.Contracts;
using LAP.Contracts.Modules.LAP.Warehouse;
using LAP.Warehouse.Models;

namespace LAP.Warehouse.ViewModels
{
    public class WarehouseViewModel : BaseViewModel, IWarehouseViewModel
    {
        public WarehouseViewModel()
        {
            DictionaryModuleHeader = "WarehouseTab";
            ModuleIcon = "📦";

            TestData.LoadFromFileAsync(ProductionItems, TestData.WarehouseProductionFile).ConfigureAwait(true);
            TestData.LoadFromFileAsync(ProcurementItems, TestData.WarehouseProcurementFile).ConfigureAwait(true);
        }

        public string DictionaryModuleHeader { get; set; }
        public string ModuleIcon { get; set; }

        public ObservableCollection<WarehouseItem> ProductionItems { get; } = new();
        public ObservableCollection<WarehouseItem> ProcurementItems { get; } = new();
    }
}
