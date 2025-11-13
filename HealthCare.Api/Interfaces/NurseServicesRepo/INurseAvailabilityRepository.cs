using HealthCare.Api.Models;

namespace HealthCare.Api.Interfaces.NurseServicesRepo
{
    // واجهة repository خاصة بتوافر الممرضات، ترث من Generic Repository
    // يعني كل العمليات الأساسية CRUD موجودة بالفعل في IGenericRepository<NurseAvailability>
    public interface INurseAvailabilityRepository : IGenericRepository<NurseAvailability>
    {
        /// <summary>
        /// جلب جميع الفترات المتاحة لممرضة معينة حسب الـ NurseId
        /// </summary>
        /// <param name="nurseId">معرف الممرضة</param>
        /// <returns>قائمة بجميع التوافرات الخاصة بالممرضة</returns>
        Task<IEnumerable<NurseAvailability>> GetByNurseIdAsync(int nurseId);

        /// <summary>
        /// جلب الفترات المتاحة لممرضة معينة في تاريخ محدد
        /// تستخدم عادة لعرض المواعيد الممكن حجزها للـ client
        /// </summary>
        /// <param name="nurseId">معرف الممرضة</param>
        /// <param name="date">التاريخ المطلوب</param>
        /// <returns>قائمة بالفترات المتاحة في هذا التاريخ</returns>
        Task<IEnumerable<NurseAvailability>> GetAvailableSlotsAsync(int nurseId, DateTime date);

        /// <summary>
        /// التحقق إذا كان يوجد توافر محدد مسبقًا لنفس الممرضة في نفس اليوم / الفترة / التاريخ
        /// يستخدم لتجنب إضافة duplicate عند Create أو Update
        /// </summary>
        /// <param name="nurseId">معرف الممرضة</param>
        /// <param name="dayOfWeek">اليوم من الأسبوع</param>
        /// <param name="start">وقت البداية</param>
        /// <param name="end">وقت النهاية</param>
        /// <param name="specificDate">تاريخ محدد (اختياري) لتوافر خاص بتاريخ معين</param>
        /// <returns>true إذا وجد توافر مطابق، false إذا لم يوجد</returns>
        Task<bool> ExistsAsync(int nurseId, DayOfWeek dayOfWeek, TimeSpan start, TimeSpan end, DateOnly? specificDate);
        Task<NurseAvailability?> GetAvailableSlotAsync(string nurseId, DayOfWeek day, TimeSpan time, DateTime specificDate);

    }

}
