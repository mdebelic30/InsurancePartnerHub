using InsurancePartnerHub.Models;

namespace InsurancePartnerHub.Data
{
    public interface IPartnerRepository
    {
        Task<IEnumerable<PartnerListViewModel>> GetAllPartnersAsync();
        Task<Partner?> GetPartnerByIdAsync(int id);
        Task<PartnerDetailsViewModel?> GetPartnerDetailsAsync(int id);
        Task<int> CreatePartnerAsync(Partner partner);
        Task<bool> PartnerNumberExistsAsync(string partnerNumber, int? excludeId = null);
        Task<bool> ExternalCodeExistsAsync(string? externalCode, int? excludeId = null);
        Task<bool> CroatianPINExistsAsync(string? croatianPIN, int? excludeId = null);
        Task DeletePartnerAsync(int id);

        
    }
}