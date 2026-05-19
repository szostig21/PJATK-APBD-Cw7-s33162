using ComputerComponentsApi.DTOs;

namespace ComputerComponentsApi.Services;

public interface IPcService
{
    Task<List<PcListDto>> GetAllAsync();

    Task<PcDetailsDto?> GetWithComponentsAsync(int id);

    Task<PcListDto> CreateAsync(PcCreateDto dto);

    Task<bool> UpdateAsync(int id, PcUpdateDto dto);

    Task<bool> DeleteAsync(int id);
}