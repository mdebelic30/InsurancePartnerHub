using Dapper;
using InsurancePartnerHub.Models;
using System.Data;

namespace InsurancePartnerHub.Data{
    public class PartnerRepository : IPartnerRepository
    {
        private readonly IDbConnection _connection;

        public PartnerRepository(IDbConnection connection)
        {
            _connection = connection;
        }

        public async Task<IEnumerable<PartnerListViewModel>> GetAllPartnersAsync()
        {
            const string sql = @"
                SELECT 
                    Id,
                    FullName,
                    PartnerNumber,
                    CroatianPIN,
                    PartnerTypeId,
                    PartnerTypeName,
                    CreatedAtUtc,
                    IsForeign,
                    Gender,
                    PolicyCount,
                    TotalPolicyAmount,
                    IsHighRisk
                FROM vw_PartnerList
                ORDER BY CreatedAtUtc DESC";

            return await _connection.QueryAsync<PartnerListViewModel>(sql);
        }

        public async Task<Partner?> GetPartnerByIdAsync(int id)
        {
            const string sql = @"
                SELECT 
                    p.Id,
                    p.FirstName,
                    p.LastName,
                    p.Address,
                    p.PartnerNumber,
                    p.CroatianPIN,
                    p.PartnerTypeId,
                    pt.Name as PartnerTypeName,
                    p.CreatedAtUtc,
                    p.CreateByUser,
                    p.IsForeign,
                    p.ExternalCode,
                    p.Gender
                FROM Partners p
                INNER JOIN PartnerTypes pt ON p.PartnerTypeId = pt.Id
                WHERE p.Id = @Id";

            return await _connection.QueryFirstOrDefaultAsync<Partner>(sql, new { Id = id });
        }

        public async Task<PartnerDetailsViewModel?> GetPartnerDetailsAsync(int id)
        {
            const string sql = @"
                SELECT 
                    p.Id,
                    (p.FirstName + ' ' + p.LastName) AS FullName,
                    p.Address,
                    p.PartnerNumber,
                    p.CroatianPIN,
                    pt.Name as PartnerTypeName,
                    p.CreatedAtUtc,
                    p.CreateByUser,
                    p.IsForeign,
                    p.ExternalCode,
                    p.Gender,
                    CASE p.Gender 
                        WHEN 'M' THEN 'Muško'
                        WHEN 'F' THEN 'Žensko'
                        WHEN 'N' THEN 'Nije primjenjivo'
                    END as GenderDisplay,
                    ISNULL(pol.PolicyCount, 0) AS PolicyCount,
                    ISNULL(pol.TotalPolicyAmount, 0) AS TotalPolicyAmount
                FROM Partners p
                INNER JOIN PartnerTypes pt ON p.PartnerTypeId = pt.Id
                LEFT JOIN (
                    SELECT PartnerId, COUNT(*) AS PolicyCount, SUM(PolicyAmount) AS TotalPolicyAmount
                    FROM Policies
                    GROUP BY PartnerId
                ) pol ON p.Id = pol.PartnerId
                WHERE p.Id = @Id";

            const string policySql = @"
                SELECT Id, PartnerId, PolicyNumber, PolicyAmount, CreatedAtUtc
                FROM Policies
                WHERE PartnerId = @PartnerId
                ORDER BY CreatedAtUtc DESC";

            var partner = await _connection.QueryFirstOrDefaultAsync<PartnerDetailsViewModel>(sql, new { Id = id });
            
            if (partner != null)
            {
                partner.Policies = (await _connection.QueryAsync<Policy>(policySql, new { PartnerId = id })).ToList();
            }

            return partner;
        }

        public async Task<int> CreatePartnerAsync(Partner partner)
        {
            const string sql = @"
                INSERT INTO Partners 
                (FirstName, LastName, Address, PartnerNumber, CroatianPIN, PartnerTypeId, 
                 CreatedAtUtc, CreateByUser, IsForeign, ExternalCode, Gender)
                VALUES 
                (@FirstName, @LastName, @Address, @PartnerNumber, @CroatianPIN, @PartnerTypeId, 
                 @CreatedAtUtc, @CreateByUser, @IsForeign, @ExternalCode, @Gender);
                SELECT CAST(SCOPE_IDENTITY() as int);";

            partner.CreatedAtUtc = DateTime.UtcNow;
            return await _connection.ExecuteScalarAsync<int>(sql, partner);
        }

        public async Task<bool> PartnerNumberExistsAsync(string partnerNumber, int? excludeId = null)
        {
            const string sql = @"
                SELECT COUNT(1) 
                FROM Partners 
                WHERE PartnerNumber = @PartnerNumber 
                AND (@ExcludeId IS NULL OR Id != @ExcludeId)";

            var count = await _connection.ExecuteScalarAsync<int>(sql, new { PartnerNumber = partnerNumber, ExcludeId = excludeId });
            return count > 0;
        }

        public async Task<bool> ExternalCodeExistsAsync(string? externalCode, int? excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(externalCode))
                return false;

            const string sql = @"
                SELECT COUNT(1) 
                FROM Partners 
                WHERE ExternalCode = @ExternalCode 
                AND (@ExcludeId IS NULL OR Id != @ExcludeId)";

            var count = await _connection.ExecuteScalarAsync<int>(sql, new { ExternalCode = externalCode, ExcludeId = excludeId });
            return count > 0;
        }

        public async Task<bool> CroatianPINExistsAsync(string? croatianPIN, int? excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(croatianPIN))
                return false;

            const string sql = @"
                SELECT COUNT(1) 
                FROM Partners 
                WHERE CroatianPIN = @CroatianPIN 
                AND (@ExcludeId IS NULL OR Id != @ExcludeId)";

            var count = await _connection.ExecuteScalarAsync<int>(sql, new { CroatianPIN = croatianPIN, ExcludeId = excludeId });
            return count > 0;
        }
        public async Task DeletePartnerAsync(int id){

            const string sql = "DELETE FROM Partners WHERE Id = @Id";
            await _connection.ExecuteAsync(sql, new { Id = id });
        }

        
    }
}