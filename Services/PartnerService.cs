using InsurancePartnerHub.Data;
using InsurancePartnerHub.Models;

namespace InsurancePartnerHub.Services
{
    public class PartnerService : IPartnerService
    {
        private readonly IPartnerRepository _partnerRepository;

        public PartnerService(IPartnerRepository partnerRepository)
        {
            _partnerRepository = partnerRepository;
        }

        public async Task<IEnumerable<PartnerListViewModel>> GetAllPartnersAsync()
        {
            return await _partnerRepository.GetAllPartnersAsync();
        }

        public async Task<Partner?> GetPartnerByIdAsync(int id)
        {
            return await _partnerRepository.GetPartnerByIdAsync(id);
        }

        public async Task<PartnerDetailsViewModel?> GetPartnerDetailsAsync(int id)
        {
            return await _partnerRepository.GetPartnerDetailsAsync(id);
        }

        public async Task<(bool Success, int PartnerId, List<string> Errors)> CreatePartnerAsync(Partner partner)
        {
            var errors = new List<string>();

            // Validate unique constraints
            if (await _partnerRepository.PartnerNumberExistsAsync(partner.PartnerNumber))
            {
                errors.Add("Broj partnera već postoji u sustavu");
            }

            if (!string.IsNullOrWhiteSpace(partner.ExternalCode) && 
                await _partnerRepository.ExternalCodeExistsAsync(partner.ExternalCode))
            {
                errors.Add("Eksterni kod već postoji u sustavu");
            }

            if (!string.IsNullOrWhiteSpace(partner.CroatianPIN))
            {
                if (await _partnerRepository.CroatianPINExistsAsync(partner.CroatianPIN))
                {
                    errors.Add("OIB već postoji u sustavu");
                }

                if (!await ValidateOIBAsync(partner.CroatianPIN))
                {
                    errors.Add("OIB nije validan");
                }
            }

            if (errors.Any())
            {
                return (false, 0, errors);
            }

            try
            {
                var partnerId = await _partnerRepository.CreatePartnerAsync(partner);
                return (true, partnerId, errors);
            }
            catch (Exception ex)
            {
                errors.Add($"Greška pri spremanju partnera: {ex.Message}");
                return (false, 0, errors);
            }
        }

        public async Task<bool> ValidateOIBAsync(string? oib)
        {
            if (string.IsNullOrWhiteSpace(oib) || oib.Length != 11)
                return false;

            if (!oib.All(char.IsDigit))
                return false;


            int controlSum = 10;
            for (int i = 0; i < 10; i++)
            {
                controlSum += int.Parse(oib[i].ToString());
                controlSum %= 10;
                if (controlSum == 0)
                    controlSum = 10;
                controlSum *= 2;
                controlSum %= 11;
            }

            int controlDigit = 11 - controlSum;
            if (controlDigit == 10)
                controlDigit = 0;

            return controlDigit == int.Parse(oib[10].ToString());
        }

        public async Task<(bool Success, IEnumerable<string> Errors)> DeletePartnerAsync(int id){
            try
            {
                await _partnerRepository.DeletePartnerAsync(id);
                return (true, Array.Empty<string>());
            }
            catch (Exception ex)
            {
                return (false, new[] { ex.Message });
            }
}


        
        

    }
}