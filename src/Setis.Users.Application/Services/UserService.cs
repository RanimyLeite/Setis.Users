using FluentValidation;
using Setis.Users.Application.Common;
using Setis.Users.Application.DTOs;
using Setis.Users.Application.Extensions;
using Setis.Users.Application.Interfaces;
using Setis.Users.Application.Validators;
using Setis.Users.Domain.Entities;
using DomainValidationException = Setis.Users.Domain.Exceptions.ValidationException;
using Setis.Users.Domain.Exceptions;

namespace Setis.Users.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IValidator<CreateUserRequest> _createValidator;
    private readonly UpdateUserRequestValidator _updateValidator;

    public UserService(
        IUserRepository userRepository,
        IValidator<CreateUserRequest> createValidator,
        UpdateUserRequestValidator updateValidator)
    {
        _userRepository = userRepository;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    public async Task<UserDto> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken = default)
    {
        await ValidateAsync(_createValidator, request, cancellationToken);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var user = new User
        {
            Name = request.Name.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            BirthDate = request.BirthDate,
            CreatedAt = today,
            UpdatedAt = today
        };

        var created = await _userRepository.AddAsync(user, cancellationToken);
        return created.ToDto();
    }

    public async Task<UserDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"User with id {id} was not found.");

        return user.ToDto();
    }

    public async Task<UserDto> UpdateAsync(int id, UpdateUserRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"User with id {id} was not found.");

        _updateValidator.SetUserId(id);
        await ValidateAsync(_updateValidator, request, cancellationToken);

        user.Name = request.Name.Trim();
        user.Email = request.Email.Trim().ToLowerInvariant();
        user.BirthDate = request.BirthDate;
        user.UpdatedAt = DateOnly.FromDateTime(DateTime.UtcNow);

        await _userRepository.UpdateAsync(user, cancellationToken);
        return user.ToDto();
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"User with id {id} was not found.");

        await _userRepository.DeleteAsync(user, cancellationToken);
    }

    public async Task<PagedResult<UserDto>> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var pagination = new PaginationParams { Page = page, PageSize = pageSize };
        var result = await _userRepository.GetPagedAsync(
            pagination.NormalizedPage,
            pagination.NormalizedPageSize,
            cancellationToken);

        return new PagedResult<UserDto>
        {
            Items = result.Items.ToDtoList().ToList(),
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        };
    }

    private static async Task ValidateAsync<T>(IValidator<T> validator, T instance, CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(instance, cancellationToken);
        if (!validationResult.IsValid)
        {
            var message = string.Join(" ", validationResult.Errors.Select(e => e.ErrorMessage));
            throw new DomainValidationException(message);
        }
    }
}
