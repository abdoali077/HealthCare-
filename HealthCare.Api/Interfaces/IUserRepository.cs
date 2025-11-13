using HealthCare.Api.Models.User;

namespace HealthCare.Api.Interfaces
{
    // واجهة مخصصة للـ User repository لإضافة وظائف محددة للمستخدمين
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User> GetByEmailAsync(string email);
    }
}
