using ComputerApi.DTOs;

namespace ComputerApi.Services
{
    public interface IPCService
    {
        Task<IEnumerable<PCGetDTO>> GetAllPCsAsync();
        Task<IEnumerable<PCComponentGetDTO>?> GetPCComponentsAsync(int pcId);
        Task<PCGetDTO> AddPCAsync(PCPostDTO pcPostDto);
        Task<bool> UpdatePCAsync(int id, PCPutDTO pcPutDto);
        Task<bool> DeletePCAsync(int id);
    }
}