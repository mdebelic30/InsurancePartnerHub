using InsurancePartnerHub.Models;
using InsurancePartnerHub.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace InsurancePartnerHub.Controllers
{
    public class PartnerController : Controller
    {
        private readonly IPartnerService _partnerService;
        private readonly IPolicyService _policyService;

        public PartnerController(IPartnerService partnerService, IPolicyService policyService)
        {
            _partnerService = partnerService;
            _policyService = policyService;
        }

        public async Task<IActionResult> Index(int? newPartnerId)
        {
            var partners = await _partnerService.GetAllPartnersAsync();
            ViewBag.NewPartnerId = newPartnerId;
            return View(partners);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Partner partner)
        {
            partner.CreatedAtUtc = DateTime.UtcNow;

            partner.CroatianPIN = string.IsNullOrWhiteSpace(partner.CroatianPIN) ? null : partner.CroatianPIN;
            partner.ExternalCode = string.IsNullOrWhiteSpace(partner.ExternalCode) ? null : partner.ExternalCode;
            partner.Address = string.IsNullOrWhiteSpace(partner.Address) ? null : partner.Address;

            if (!ModelState.IsValid)
                return View(partner);

            var result = await _partnerService.CreatePartnerAsync(partner);

            if (!result.Success)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error);
                return View(partner);
            }

            TempData["SuccessMessage"] = "Partner uspješno dodan!";
            return RedirectToAction(nameof(Index), new { newPartnerId = result.PartnerId });
        }

        public async Task<IActionResult> Details(int id)
        {
            var partner = await _partnerService.GetPartnerDetailsAsync(id);
            if (partner == null)
                return NotFound();

            return PartialView("_PartnerDetailsModal", partner);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePolicy(CreatePolicyViewModel model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });

            var policy = new Policy
            {
                PartnerId = model.PartnerId,
                PolicyNumber = model.PolicyNumber,
                PolicyAmount = model.PolicyAmount
            };

            var result = await _policyService.CreatePolicyAsync(policy);

            if (!result.Success)
                return Json(new { success = false, errors = result.Errors });

            return Json(new { success = true, message = "Polica uspješno dodana!" });
        }

        public async Task<IActionResult> GetPartnerForPolicy(int id)
        {
            var partner = await _partnerService.GetPartnerByIdAsync(id);

            if (partner == null)
                return Json(new { success = false, error = "Partner nije pronađen" });

            return Json(new
            {
                success = true,
                partnerId = partner.Id,
                partnerFullName = $"{partner.FirstName} {partner.LastName}"
            });
        }

        [HttpPost]
        public async Task<IActionResult> DeletePartner(int id){
            var result = await _partnerService.DeletePartnerAsync(id);

            if (!result.Success)
            return Json(new { success = false, errors = result.Errors });

        return Json(new { success = true });
        }

    }
}
