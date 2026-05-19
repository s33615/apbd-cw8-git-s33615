using ComputerApi.Data;
using ComputerApi.DTOs;
using ComputerApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ComputerApi.Services
{
    public class PCService : IPCService
    {
        private readonly AppDbContext _context;

        public PCService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PCGetDTO>> GetAllPCsAsync()
        {
            return await _context.PCs
                .Select(pc => new PCGetDTO
                {
                    Id = pc.Id,
                    Name = pc.Name,
                    Weight = pc.Weight,
                    Warranty = pc.Warranty,
                    CreatedAt = pc.CreatedAt,
                    Stock = pc.Stock
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<PCComponentGetDTO>?> GetPCComponentsAsync(int pcId)
        {
            var pcExists = await _context.PCs.AnyAsync(p => p.Id == pcId);
            if (!pcExists) return null; // Zwracamy null, co później kontroler zamieni na 404 Not Found

            return await _context.PCComponents
                .Include(pcc => pcc.Component)
                .Where(pcc => pcc.PCId == pcId)
                .Select(pcc => new PCComponentGetDTO
                {
                    ComponentCode = pcc.ComponentCode,
                    ComponentName = pcc.Component.Name,
                    Amount = pcc.Amount
                })
                .ToListAsync();
        }

        public async Task<PCGetDTO> AddPCAsync(PCPostDTO pcPostDto)
        {
            var newPc = new PC
            {
                Name = pcPostDto.Name,
                Weight = pcPostDto.Weight,
                Warranty = pcPostDto.Warranty,
                CreatedAt = pcPostDto.CreatedAt,
                Stock = pcPostDto.Stock
            };

            _context.PCs.Add(newPc);
            await _context.SaveChangesAsync();

            return new PCGetDTO
            {
                Id = newPc.Id,
                Name = newPc.Name,
                Weight = newPc.Weight,
                Warranty = newPc.Warranty,
                CreatedAt = newPc.CreatedAt,
                Stock = newPc.Stock
            };
        }

        public async Task<bool> UpdatePCAsync(int id, PCPutDTO pcPutDto)
        {
            var pcToUpdate = await _context.PCs.FindAsync(id);
            if (pcToUpdate == null) return false;

            pcToUpdate.Name = pcPutDto.Name;
            pcToUpdate.Weight = pcPutDto.Weight;
            pcToUpdate.Warranty = pcPutDto.Warranty;
            pcToUpdate.CreatedAt = pcPutDto.CreatedAt;
            pcToUpdate.Stock = pcPutDto.Stock;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeletePCAsync(int id)
        {
            var pcToDelete = await _context.PCs.FindAsync(id);
            if (pcToDelete == null) return false;

            _context.PCs.Remove(pcToDelete);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}