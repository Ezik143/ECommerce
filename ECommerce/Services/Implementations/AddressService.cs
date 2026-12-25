using ECommerce.Data;
using ECommerce.Model.Dto.Request;
using ECommerce.Model.Dto.Response;
using ECommerce.Model.Entity;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Services;

public class AddressService : IAddressService
{
    private readonly ApplicationDbContext _context;
    public AddressService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<AddressResponse>> GetAddressesByUserIdAsync(int userId)
    {
        var addresses = await _context.Addresses
            .Where(a => a.UserId == userId)
            .ToListAsync();

        return addresses.Select(ToResponse).ToList();
    }

    public async Task<AddressResponse> CreateAddressAsync(CreateAddressRequest request, int? userId)
    {
        var entity = new Address
        {
            UserId = userId ?? 0,
            Street = request.Street,
            City = request.City,
            State = request.State,
            PostalCode = request.PostalCode,
            Country = request.Country,
            IsDefault = request.IsDefault
        };

        _context.Addresses.Add(entity);
        await _context.SaveChangesAsync();

        return ToResponse(entity);
    }

    public async Task<AddressResponse?> UpdateAddressAsync(int id, UpdateAddressRequest request)
    {
        var entity = await _context.Addresses.FindAsync(id);
        if (entity == null)
            return null;

        entity.AddressId = request.AddressId;
        entity.Street = request.Street;
        entity.City = request.City;
        entity.State = request.State;
        entity.PostalCode = request.PostalCode;
        entity.Country = request.Country;
        entity.IsDefault = request.IsDefault;
        await _context.SaveChangesAsync();

        return ToResponse(entity);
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

    private static AddressResponse ToResponse(Address address) => new()
    {
        AddressId = address.AddressId,
        UserId = address.UserId,
        Street = address.Street,
        City = address.City,
        State = address.State,
        PostalCode = address.PostalCode,
        Country = address.Country,
        IsDefault = address.IsDefault
    };
}