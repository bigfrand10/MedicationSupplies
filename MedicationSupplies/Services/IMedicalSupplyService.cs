using MedicationSupplies.Models;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace MedicationSupplies.Services
{
    public interface IMedicalSupplyService
    {
        IEnumerable<MedicalSupply> GetAllSupplies();
        void AddSupply(MedicalSupply supply);
        MedicalSupply GetSupplyById(int id);

        IEnumerable<DeployedItem> GetActiveItems();
        void DeployItem(int supplyId, DeployedItem item);

        DeployedItem GetDeployedItemById(int id);
        void DeactivateItem(int id, bool lastedFullLife, string errorMessage, string cgmAccuracy, double? totalInsulin);

        IEnumerable<DeployedItem> GetDeviceHistory();
    }
}