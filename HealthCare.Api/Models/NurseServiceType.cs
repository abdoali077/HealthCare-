using System.ComponentModel.DataAnnotations.Schema;

namespace HealthCare.Api.Models
{
    /// <summary>
    /// جدول الربط بين NurseProfile و ServiceType
    /// يحتوي أيضاً Price خاص بهذه الممرضة للخدمة إن أردنا.
    /// </summary>
    public class NurseServiceType
    {
        public int Id { get; set; }
        public int NurseProfileId { get; set; }
        public NurseProfile NurseProfile { get; set; }

        public int ServiceTypeId { get; set; }
        public ServiceType ServiceType { get; set; }

        // سعر هذه الممرضة لتلك الخدمة (يمكن العرض عند البحث)
        [Column(TypeName = "decimal(18,2)")]
        public decimal? Price { get; set; }
    }
}
