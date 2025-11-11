using InsurancePartnerHub.Data;
using InsurancePartnerHub.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace InsurancePartnerHub.Services
{
    public class PolicyService : IPolicyService
    {
        private readonly IPolicyRepository _policyRepository;

        public PolicyService(IPolicyRepository policyRepository)
        {
            _policyRepository = policyRepository;
        }

        public async Task<(bool Success, int PolicyId, IEnumerable<string> Errors)> CreatePolicyAsync(Policy policy)
        {
            try
            {
                var id = await _policyRepository.CreatePolicyAsync(policy);
                return (true, id, Array.Empty<string>());
            }
            catch (Exception ex)
            {
                return (false, 0, new[] { ex.Message });
            }
        }

        public async Task<IEnumerable<Policy>> GetPoliciesByPartnerIdAsync(int partnerId)
        {
            return await _policyRepository.GetPoliciesByPartnerIdAsync(partnerId);
        }

        public async Task<Policy?> GetPolicyByIdAsync(int id)
        {
            return await _policyRepository.GetPolicyByIdAsync(id);
        }
    }
}
