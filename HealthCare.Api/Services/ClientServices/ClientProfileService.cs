using HealthCare.Api.DTOs.ClientDTo;
using HealthCare.Api.Interfaces;

namespace HealthCare.Api.Services.ClientServices
{
    public class ClientProfileService : IClientProfileService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ClientProfileService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // جلب بيانات العميل
        public async Task<ClientProfileDto> GetByUserIdAsync(string userId)
        {
            var client = await _unitOfWork.ClientProfiles.GetByUserIdAsync(userId);
            if (client == null) throw new Exception("Client profile not found");

            return new ClientProfileDto
            {
                Id = client.Id,
                UserId = client.UserId,
                FullName = client.FullName,
                PhoneNumber = client.PhoneNumber,
                Address = client.Address,
                ProfileImageUrl = client.ProfileImagePath ?? string.Empty,
                CreatedAt = client.CreatedAt,
                UpdatedAt = client.UpdatedAt
            };
        }

        // تعديل بيانات العميل
        public async Task<ClientProfileDto> UpdateProfileAsync(string userId, UpdateClientProfileDto dto)
        {
            var client = await _unitOfWork.ClientProfiles.GetByUserIdAsync(userId);
            if (client == null) throw new Exception("Client profile not found");

            client.FullName = dto.FullName;
            client.PhoneNumber = dto.PhoneNumber;
            client.Address = dto.Address;
            client.ProfileImagePath = dto.ProfileImageUrl ?? client.ProfileImagePath;
            client.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.ClientProfiles.Update(client);
            await _unitOfWork.CommitAsync();

            return await GetByUserIdAsync(userId);
        }
    }
}
