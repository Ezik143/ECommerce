using ECommerce.Model.Dto.Request;
using ECommerce.Model.Dto.Response;
using ECommerce.Model.Entity;
using Riok.Mapperly.Abstractions;

namespace ECommerce.Mappers;

[Mapper]
public partial class AddressMapper
{
    public partial AddressResponse ToDto(Address address);

    [MapperIgnoreTarget(nameof(Address.AddressId))]
    [MapperIgnoreTarget(nameof(Address.UserId))]
    public partial Address ToEntity(CreateAddressRequest request);

    [MapperIgnoreTarget(nameof(Address.AddressId))]
    [MapperIgnoreTarget(nameof(Address.UserId))]
    [MapperIgnoreSource(nameof(UpdateAddressRequest.AddressId))]
    public partial void UpdateEntity(UpdateAddressRequest request, Address address);

    [MapperIgnoreTarget(nameof(Address.AddressId))]
    [MapperIgnoreTarget(nameof(Address.UserId))]
    [MapperIgnoreTarget(nameof(Address.IsDefault))]
    [MapperIgnoreSource(nameof(CompleteProfileRequest.FirstName))]
    [MapperIgnoreSource(nameof(CompleteProfileRequest.MiddleName))]
    [MapperIgnoreSource(nameof(CompleteProfileRequest.LastName))]
    [MapperIgnoreSource(nameof(CompleteProfileRequest.PhoneNumber))]
    public partial Address ToEntity(CompleteProfileRequest request);
}
