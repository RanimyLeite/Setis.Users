using FluentAssertions;
using Moq;
using Setis.Users.Application.DTOs;
using Setis.Users.Application.Interfaces;
using Setis.Users.Application.Services;
using Setis.Users.Application.Validators;
using Setis.Users.Domain.Entities;
using Setis.Users.Domain.Exceptions;

namespace Setis.Users.Tests.Services;

/// <summary>
/// Testes unitários do <see cref="UserService"/>.
/// O repositório é mockado (Moq) para isolar a camada de aplicação do banco de dados.
/// Os validators reais são usados para garantir que as regras de negócio se comportam como em produção.
/// </summary>
public class UserServiceTests
{
    private readonly Mock<IUserRepository> _repositoryMock = new();
    private readonly CreateUserRequestValidator _createValidator;
    private readonly UpdateUserRequestValidator _updateValidator;

    /// <summary>Sistema sob teste (Service + dependências injetadas no construtor).</summary>
    private readonly UserService _sut;

    public UserServiceTests()
    {
        // Validators recebem o mesmo mock do repositório para simular consultas (ex.: e-mail duplicado).
        _createValidator = new CreateUserRequestValidator(_repositoryMock.Object);
        _updateValidator = new UpdateUserRequestValidator(_repositoryMock.Object);
        _sut = new UserService(
            _repositoryMock.Object,
            _createValidator,
            _updateValidator);
    }

    [Fact]
    public async Task CreateAsync_ShouldCreateUser_WhenRequestIsValid()
    {
        // Arrange — requisição válida e banco sem conflito de e-mail
        var request = new CreateUserRequest("John Doe", "john@example.com", new DateOnly(1990, 1, 1));

        _repositoryMock
            .Setup(r => r.ExistsByEmailAsync(request.Email, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Simula o repositório persistindo e atribuindo o Id gerado pelo banco
        _repositoryMock
            .Setup(r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((User user, CancellationToken _) =>
            {
                user.Id = 1;
                return user;
            });

        // Act — executa o fluxo completo: validar → montar entidade → salvar → retornar DTO
        var result = await _sut.CreateAsync(request);

        // Assert — DTO reflete os dados normalizados (e-mail em minúsculas) e datas de auditoria
        result.Name.Should().Be("John Doe");
        result.Email.Should().Be("john@example.com");
        result.Id.Should().Be(1);
        result.CreatedAt.Should().Be(DateOnly.FromDateTime(DateTime.UtcNow));
        result.UpdatedAt.Should().Be(result.CreatedAt);

        _repositoryMock.Verify(r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowValidationException_WhenEmailIsDuplicate()
    {
        // Arrange — validator consulta o repositório e encontra e-mail já cadastrado
        var request = new CreateUserRequest("John Doe", "john@example.com", new DateOnly(1990, 1, 1));

        _repositoryMock
            .Setup(r => r.ExistsByEmailAsync(request.Email, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act & Assert — validação falha antes de chamar AddAsync; exceção de domínio com mensagem da regra
        var act = async () => await _sut.CreateAsync(request);

        await act.Should().ThrowAsync<Setis.Users.Domain.Exceptions.ValidationException>()
            .WithMessage("*Email is already registered*");
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowValidationException_WhenBirthDateIsInFuture()
    {
        // Arrange — data de nascimento inválida (regra síncrona, sem consulta ao repositório)
        var futureDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1));
        var request = new CreateUserRequest("John Doe", "john@example.com", futureDate);

        _repositoryMock
            .Setup(r => r.ExistsByEmailAsync(request.Email, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var act = async () => await _sut.CreateAsync(request);

        await act.Should().ThrowAsync<Setis.Users.Domain.Exceptions.ValidationException>()
            .WithMessage("*Birth date cannot be in the future*");
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateUser_WhenRequestIsValid()
    {
        // Arrange — usuário existente no "banco" e novo e-mail disponível para o mesmo Id
        var existingUser = new User
        {
            Id = 1,
            Name = "Old Name",
            Email = "old@example.com",
            BirthDate = new DateOnly(1990, 1, 1),
            CreatedAt = new DateOnly(2024, 1, 1),
            UpdatedAt = new DateOnly(2024, 1, 1)
        };

        var request = new UpdateUserRequest("New Name", "new@example.com", new DateOnly(1991, 2, 2));

        _repositoryMock.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(existingUser);
        _repositoryMock
            .Setup(r => r.ExistsByEmailAsync(request.Email, 1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _repositoryMock
            .Setup(r => r.UpdateAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act — busca por Id → SetUserId no validator → valida → atualiza campos → persiste
        var result = await _sut.UpdateAsync(1, request);

        // Assert — entidade mutada in-place e UpdatedAt recalculado para hoje (UTC)
        result.Name.Should().Be("New Name");
        result.Email.Should().Be("new@example.com");
        result.BirthDate.Should().Be(request.BirthDate);
        result.UpdatedAt.Should().Be(DateOnly.FromDateTime(DateTime.UtcNow));

        _repositoryMock.Verify(r => r.UpdateAsync(existingUser, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ShouldDeleteUser_WhenUserExists()
    {
        // Arrange — GetByIdAsync retorna o usuário; DeleteAsync apenas precisa ser invocado
        var user = new User
        {
            Id = 1,
            Name = "John",
            Email = "john@example.com",
            BirthDate = new DateOnly(1990, 1, 1),
            CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow),
            UpdatedAt = DateOnly.FromDateTime(DateTime.UtcNow)
        };

        _repositoryMock.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _repositoryMock
            .Setup(r => r.DeleteAsync(user, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        await _sut.DeleteAsync(1);

        // Assert — confirma que a exclusão foi delegada ao repositório com a entidade correta
        _repositoryMock.Verify(r => r.DeleteAsync(user, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnUser_WhenUserExists()
    {
        // Arrange — repositório devolve a entidade de domínio
        var user = new User
        {
            Id = 10,
            Name = "Jane",
            Email = "jane@example.com",
            BirthDate = new DateOnly(1992, 3, 3),
            CreatedAt = new DateOnly(2024, 5, 1),
            UpdatedAt = new DateOnly(2024, 5, 2)
        };

        _repositoryMock.Setup(r => r.GetByIdAsync(10, It.IsAny<CancellationToken>())).ReturnsAsync(user);

        // Act — mapeia entidade → UserDto via extensão ToDto()
        var result = await _sut.GetByIdAsync(10);

        // Assert
        result.Id.Should().Be(10);
        result.Name.Should().Be("Jane");
        result.Email.Should().Be("jane@example.com");
    }

    [Fact]
    public async Task GetByIdAsync_ShouldThrowNotFoundException_WhenUserDoesNotExist()
    {
        // Arrange — Id inexistente: repositório retorna null
        _repositoryMock.Setup(r => r.GetByIdAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync((User?)null);

        // Act & Assert — serviço converte ausência em NotFoundException (tratada na API como 404)
        var act = async () => await _sut.GetByIdAsync(99);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
