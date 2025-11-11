using InsurancePartnerHub.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace InsurancePartnerHub.Services
{
    public interface IPolicyService
    {
        Task<(bool Success, int PolicyId, IEnumerable<string> Errors)> CreatePolicyAsync(Policy policy);
        Task<IEnumerable<Policy>> GetPoliciesByPartnerIdAsync(int partnerId);
        Task<Policy?> GetPolicyByIdAsync(int id);
    }
}
