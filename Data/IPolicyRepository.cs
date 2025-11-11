using InsurancePartnerHub.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace InsurancePartnerHub.Data
{
    public interface IPolicyRepository
    {
        Task<IEnumerable<Policy>> GetPoliciesByPartnerIdAsync(int partnerId);
        Task<int> CreatePolicyAsync(Policy policy);
        Task<Policy?> GetPolicyByIdAsync(int id);
    }
}
