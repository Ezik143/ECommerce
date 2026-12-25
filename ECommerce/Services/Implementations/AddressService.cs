using ECommerce.Data;
using ECommerce.Mappers;
using ECommerce.Model.Dto.Request;
using ECommerce.Model.Dto.Response;
using ECommerce.Model.Entity;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Services;

public class AddressService : IAddressService
{
    private readonly ApplicationDbContext _context;
    private readonly AddressMapper _addressMapper;

    public AddressService(ApplicationDbContext context, AddressMapper addressMapper)
    {
        _context = context;
        _addressMapper = addressMapper;
    }

    public async Task<IEnumerable<AddressResponse>> GetAddressesByUserIdAsync(int userId)
    {
        var addresses = await _context.Addresses
            .Where(a => a.UserId == userId)
            .ToListAsync();

        return addresses.Select(_addressMapper.ToDto).ToList();
    }

    public async Task<AddressResponse> CreateAddressAsync(CreateAddressRequest request, int? userId)
    {
        var entity = _addressMapper.ToEntity(request);
        entity.UserId = userId ?? 0;

        _context.Addresses.Add(entity);
        await _context.SaveChangesAsync();

        return _addressMapper.ToDto(entity);
    }

    public async Task<AddressResponse?> UpdateAddressAsync(int id, UpdateAddressRequest request)
    {
        var entity = await _context.Addresses.FindAsync(id);
        if (entity == null)
            return null;

        _addressMapper.UpdateEntity(request, entity);
        await _context.SaveChangesAsync();

        return _addressMapper.ToDto(entity);
    }

    public async Task<bool> DeleteAddressAsync(int id)
    {
        var entity = await _context.Addresses.FindAsync(id);
        if (entity == null)
            return false;

        _context.Addresses.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}