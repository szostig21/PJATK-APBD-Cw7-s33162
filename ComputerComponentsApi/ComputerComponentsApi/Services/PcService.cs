using ComputerComponentsApi.Data;
using ComputerComponentsApi.DTOs;
using ComputerComponentsApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ComputerComponentsApi.Services;

public class PcService : IPcService
{
    private readonly AppDbContext _context;

    public PcService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<PcListDto>> GetAllAsync()
    {
        return await _context.Pcs
            .AsNoTracking()
            .OrderBy(pc => pc.Id)
            .Select(pc => new PcListDto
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

    public async Task<PcDetailsDto?> GetWithComponentsAsync(int id)
    {
        return await _context.Pcs
            .AsNoTracking()
            .Where(pc => pc.Id == id)
            .Select(pc => new PcDetailsDto
            {
                Id = pc.Id,
                Name = pc.Name,
                Weight = pc.Weight,
                Warranty = pc.Warranty,
                CreatedAt = pc.CreatedAt,
                Stock = pc.Stock,
                Components = pc.PcComponents
                    .OrderBy(pcComponent => pcComponent.Component.Code)
                    .Select(pcComponent => new PcComponentDto
                    {
                        Amount = pcComponent.Amount,
                        Component = new ComponentDto
                        {
                            Code = pcComponent.Component.Code,
                            Name = pcComponent.Component.Name,
                            Description = pcComponent.Component.Description,
                            Manufacturer = new ComponentManufacturerDto
                            {
                                Id = pcComponent.Component.Manufacturer.Id,
                                Abbreviation = pcComponent.Component.Manufacturer.Abbreviation,
                                FullName = pcComponent.Component.Manufacturer.FullName,
                                FoundationDate = pcComponent.Component.Manufacturer.FoundationDate
                            },
                            Type = new ComponentTypeDto
                            {
                                Id = pcComponent.Component.Type.Id,
                                Abbreviation = pcComponent.Component.Type.Abbreviation,
                                Name = pcComponent.Component.Type.Name
                            }
                        }
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<PcListDto> CreateAsync(PcCreateDto dto)
    {
        var pc = new Pc
        {
            Name = dto.Name,
            Weight = dto.Weight,
            Warranty = dto.Warranty,
            CreatedAt = dto.CreatedAt,
            Stock = dto.Stock
        };

        _context.Pcs.Add(pc);
        await _context.SaveChangesAsync();

        return new PcListDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
    }

    public async Task<bool> UpdateAsync(int id, PcUpdateDto dto)
    {
        var pc = await _context.Pcs.FirstOrDefaultAsync(pc => pc.Id == id);

        if (pc is null)
        {
            return false;
        }

        pc.Name = dto.Name;
        pc.Weight = dto.Weight;
        pc.Warranty = dto.Warranty;
        pc.CreatedAt = dto.CreatedAt;
        pc.Stock = dto.Stock;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var pc = await _context.Pcs.FirstOrDefaultAsync(pc => pc.Id == id);

        if (pc is null)
        {
            return false;
        }

        _context.Pcs.Remove(pc);
        await _context.SaveChangesAsync();

        return true;
    }
}