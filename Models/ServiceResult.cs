namespace InsurancePartnerHub.Models
{
    public class ServiceResult
    {
        public bool IsSuccess { get; set; }
        public int? PartnerId { get; set; }
        public List<string> Errors { get; set; } = new List<string>();

        public static ServiceResult Success(int? partnerId = null)
        {
            return new ServiceResult
            {
                IsSuccess = true,
                PartnerId = partnerId
            };
        }

        public static ServiceResult Failure(params string[] errors)
        {
            return new ServiceResult
            {
                IsSuccess = false,
                Errors = errors.ToList()
            };
        }
    }
}