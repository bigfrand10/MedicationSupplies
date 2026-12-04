using MedicationSupplies.Data;
using MedicationSupplies.Models;
using System.Collections.Generic;
using System.Linq;

namespace MedicationSupplies.Services
{
    public class MedicalSupplyService : IMedicalSupplyService
    {
        private readonly ApplicationDbContext _context;

        // Inject the database context
        public MedicalSupplyService(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<MedicalSupply> GetAllSupplies() => _context.MedicalSupplies.ToList();

        public void AddSupply(MedicalSupply supply)
        {
            _context.MedicalSupplies.Add(supply);
            _context.SaveChanges();
        }

        public MedicalSupply GetSupplyById(int id) => _context.MedicalSupplies.FirstOrDefault(s => s.Id == id);

        public IEnumerable<DeployedItem> GetActiveItems() => _context.DeployedItems.Where(d => d.IsActive).ToList();

        public void DeployItem(int supplyId, DeployedItem item)
        {
            var supply = GetSupplyById(supplyId);
            if (supply != null && supply.Quantity > 0)
            {
                supply.Quantity -= 1;

                item.Id = 0;

                item.UserId = "Guest_User_Temp";

                item.OriginalSupplyId = supply.Id;
                item.ItemName = supply.Name;
                item.IsActive = true;

                _context.DeployedItems.Add(item);
                _context.MedicalSupplies.Update(supply);
                _context.SaveChanges();
            }
        }

        public DeployedItem GetDeployedItemById(int id) => _context.DeployedItems.FirstOrDefault(d => d.Id == id);

        public void DeactivateItem(int id, bool lastedFullLife, string errorMessage, string cgmAccuracy, double? totalInsulin)
        {
            var item = GetDeployedItemById(id);
            if (item != null)
            {
                item.IsActive = false;
                item.LastedFullLife = lastedFullLife;
                item.ErrorMessage = errorMessage;

                item.CgmAccuracyNotes = cgmAccuracy;
                item.TotalInsulinUsed = totalInsulin;

                _context.DeployedItems.Update(item);
                _context.SaveChanges();
            }
        }

        public IEnumerable<DeployedItem> GetDeviceHistory() => _context.DeployedItems.Where(d => !d.IsActive).ToList();
    }
}