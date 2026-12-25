using ECommerce.Model.Dto.Request;
using ECommerce.Model.Dto.Response;
using ECommerce.Model.Entity;
using Riok.Mapperly.Abstractions;

namespace ECommerce.Mappers;

[Mapper]
public partial class UserMapper
{
    [MapperIgnoreTarget(nameof(User.UserId))]
    [MapperIgnoreTarget(nameof(User.FirstName))]
    [MapperIgnoreTarget(nameof(User.MiddleName))]
    [MapperIgnoreTarget(nameof(User.LastName))]
    [MapperIgnoreTarget(nameof(User.PhoneNumber))]
    [MapperIgnoreTarget(nameof(User.CreatedAt))]
    [MapperIgnoreTarget(nameof(User.HasChosenRole))]
    [MapperIgnoreTarget(nameof(User.HasCompletedProfile))]
    public partial User ToEntity(CreateUserRequest request);

    [MapperIgnoreSource(nameof(UpdateUserRequest.UserId))]
    [MapperIgnoreTarget(nameof(User.UserId))]
    [MapperIgnoreTarget(nameof(User.FirstName))]
    [MapperIgnoreTarget(nameof(User.MiddleName))]
    [MapperIgnoreTarget(nameof(User.LastName))]
    [MapperIgnoreTarget(nameof(User.PhoneNumber))]
    [MapperIgnoreTarget(nameof(User.CreatedAt))]
    [MapperIgnoreTarget(nameof(User.HasChosenRole))]
    [MapperIgnoreTarget(nameof(User.HasCompletedProfile))]
    public partial void UpdateEntity(UpdateUserRequest request, User user);

    [MapperIgnoreTarget(nameof(User.FullName))]
    [MapperIgnoreTarget(nameof(User.Email))]
    [MapperIgnoreTarget(nameof(User.UserId))]
    [MapperIgnoreTarget(nameof(User.Role))]
    [MapperIgnoreTarget(nameof(User.CreatedAt))]
    [MapperIgnoreTarget(nameof(User.HasChosenRole))]
    [MapperIgnoreTarget(nameof(User.HasCompletedProfile))]
    [MapperIgnoreSource(nameof(CompleteProfileRequest.Street))]
    [MapperIgnoreSource(nameof(CompleteProfileRequest.City))]
    [MapperIgnoreSource(nameof(CompleteProfileRequest.State))]
    [MapperIgnoreSource(nameof(CompleteProfileRequest.PostalCode))]
    [MapperIgnoreSource(nameof(CompleteProfileRequest.Country))]
    public partial void UpdateProfile(CompleteProfileRequest request, User user);

    [MapperIgnoreSource(nameof(User.FirstName))]
    [MapperIgnoreSource(nameof(User.MiddleName))]
    [MapperIgnoreSource(nameof(User.LastName))]
    [MapperIgnoreSource(nameof(User.PhoneNumber))]
    [MapperIgnoreSource(nameof(User.HasChosenRole))]
    [MapperIgnoreSource(nameof(User.HasCompletedProfile))]
    public partial UserResponse ToDto(User user);
}
