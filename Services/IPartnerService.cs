using InsurancePartnerHub.Models;

namespace InsurancePartnerHub.Services
{
    public interface IPartnerService
    {
        Task<IEnumerable<PartnerListViewModel>> GetAllPartnersAsync();
        Task<Partner?> GetPartnerByIdAsync(int id);
        Task<PartnerDetailsViewModel?> GetPartnerDetailsAsync(int id);
        Task<(bool Success, int PartnerId, List<string> Errors)> CreatePartnerAsync(Partner partner);
        Task<bool> ValidateOIBAsync(string? oib);

        Task<(bool Success, IEnumerable<string> Errors)> DeletePartnerAsync(int id);


    }
}