using Microsoft.AspNetCore.Mvc;
using MedicationSupplies.Models;
using MedicationSupplies.Services;
using Microsoft.AspNetCore.Authorization;

namespace SupplyTracker.Controllers
{
    [Authorize]
    public class SuppliesController : Controller
    {
        private readonly IMedicalSupplyService _supplyService;

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [HttpPost]
        public IActionResult Create(MedicalSupply supply)
        {
            if (!ModelState.IsValid)
            {
                return View(supply);
            }

            _supplyService.AddSupply(supply);
            return RedirectToAction("Index");
        }

        public SuppliesController(IMedicalSupplyService supplyService)
        {
            _supplyService = supplyService;
        }

        public IActionResult Index()
        {
            var supplies = _supplyService.GetAllSupplies();
            return View(supplies);
        }

        public IActionResult Deploy(int id)
        {
            var supply = _supplyService.GetSupplyById(id);
            if (supply == null) return NotFound();

            ViewBag.SupplyId = supply.Id;
            ViewBag.SupplyName = supply.Name;

            return View();
        }

        [HttpPost]
        public IActionResult Deploy(int OriginalSupplyId, DeployedItem item)
        {
            if (!ModelState.IsValid)
            {
                var supply = _supplyService.GetSupplyById(OriginalSupplyId);
                ViewBag.SupplyId = OriginalSupplyId;
                ViewBag.SupplyName = supply?.Name ?? "Unknown Device";

                return View(item);
            }

            _supplyService.DeployItem(OriginalSupplyId, item);
            return RedirectToAction("Index");
        }

        public IActionResult ActiveDevices()
        {
            var activeItems = _supplyService.GetActiveItems();
            return View(activeItems);
        }

        public IActionResult Report(int id)
        {
            var item = _supplyService.GetDeployedItemById(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        public IActionResult Report(int id, bool LastedFullLife, string ErrorMessage, string CgmAccuracyNotes, double? TotalInsulinUsed)
        {
            _supplyService.DeactivateItem(id, LastedFullLife, ErrorMessage, CgmAccuracyNotes, TotalInsulinUsed);
            return RedirectToAction("ActiveDevices");
        }

        [Authorize(Roles = "Admin")]
        public IActionResult History()
        {
            var historyLog = _supplyService.GetDeviceHistory();
            return View(historyLog);
        }
    }
}