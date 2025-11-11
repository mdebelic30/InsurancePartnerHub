using Dapper;
using InsurancePartnerHub.Models;
using System.Data;

namespace InsurancePartnerHub.Data
{
    public class PolicyRepository : IPolicyRepository
    {
        private readonly IDbConnection _connection;

        public PolicyRepository(IDbConnection connection)
        {
            _connection = connection;
        }

        public async Task<IEnumerable<Policy>> GetPoliciesByPartnerIdAsync(int partnerId)
        {
            const string sql = @"
                SELECT Id, PartnerId, PolicyNumber, PolicyAmount, CreatedAtUtc
                FROM Policies
                WHERE PartnerId = @PartnerId
                ORDER BY CreatedAtUtc DESC";

            return await _connection.QueryAsync<Policy>(sql, new { PartnerId = partnerId });
        }

        public async Task<int> CreatePolicyAsync(Policy policy)
        {
            const string sql = @"
                INSERT INTO Policies (PartnerId, PolicyNumber, PolicyAmount, CreatedAtUtc)
                VALUES (@PartnerId, @PolicyNumber, @PolicyAmount, @CreatedAtUtc);
                SELECT CAST(SCOPE_IDENTITY() as int);";

            policy.CreatedAtUtc = DateTime.UtcNow;
            return await _connection.ExecuteScalarAsync<int>(sql, policy);
        }

        public async Task<Policy?> GetPolicyByIdAsync(int id)
        {
            const string sql = @"
                SELECT Id, PartnerId, PolicyNumber, PolicyAmount, CreatedAtUtc
                FROM Policies
                WHERE Id = @Id";

            return await _connection.QueryFirstOrDefaultAsync<Policy>(sql, new { Id = id });
        }
    }
}
