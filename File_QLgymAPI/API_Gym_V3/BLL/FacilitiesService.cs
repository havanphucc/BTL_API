using DAL;
using Model;

namespace BLL
{
    public class FacilitiesService : IFacilitiesService
    {
        private readonly IFacilitiesRepository _facilitiesRepository;

        public FacilitiesService(IFacilitiesRepository facilitiesRepository)
        {
            _facilitiesRepository = facilitiesRepository;
        }

        public async Task<IEnumerable<Facilites>> GetAllAsync()
            => await _facilitiesRepository.GetAllAsync();

        public async Task<Facilites?> GetByIdAsync(string facilityId)
            => await _facilitiesRepository.GetByIdAsync(facilityId);

        public async Task<(bool Success, string? ErrorMessage, Facilites? Created)> CreateAsync(CreateFacilitesDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name_F))
                return (false, "Tên cơ sở không được để trống.", null);

            var facility = new Facilites
            {
                FacilityID = "F" + Guid.NewGuid().ToString("N")[..8].ToUpper(),
                Name_F = dto.Name_F,
                Address_F = dto.Address_F
            };

            var created = await _facilitiesRepository.CreateAsync(facility);
            return created ? (true, null, facility) : (false, "Tạo cơ sở thất bại.", null);
        }

        public async Task<(bool Success, string? ErrorMessage)> UpdateAsync(string facilityId, UpdateFacilitesDto dto)
        {
            var existing = await _facilitiesRepository.GetByIdAsync(facilityId);
            if (existing == null) return (false, "Không tìm thấy cơ sở.");

            if (string.IsNullOrWhiteSpace(dto.Name_F))
                return (false, "Tên cơ sở không được để trống.");

            existing.Name_F = dto.Name_F;
            existing.Address_F = dto.Address_F;

            var updated = await _facilitiesRepository.UpdateAsync(existing);
            return updated ? (true, null) : (false, "Cập nhật cơ sở thất bại.");
        }

        public async Task<(bool Success, string? ErrorMessage)> DeleteAsync(string facilityId)
        {
            var existing = await _facilitiesRepository.GetByIdAsync(facilityId);
            if (existing == null) return (false, "Không tìm thấy cơ sở.");

            try
            {
                var deleted = await _facilitiesRepository.DeleteAsync(facilityId);
                return deleted ? (true, null) : (false, "Xoá cơ sở thất bại.");
            }
            catch (Exception ex) when (DbErrorHelper.IsForeignKeyViolation(ex))
            {
                return (false, "Không thể xoá cơ sở này vì đang có lịch hẹn liên quan.");
            }
        }
    }
}