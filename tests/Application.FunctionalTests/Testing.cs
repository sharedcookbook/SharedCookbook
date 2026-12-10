using System.Linq.Expressions;
using SharedCookbook.Infrastructure.Data;
using SharedCookbook.Infrastructure.Identity;
using SharedCookbook.Application.Common.Mediator;
using SharedCookbook.Application.Images.Commands.CreateImages;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SharedCookbook.Application.Common.Exceptions;
using SharedCookbook.Application.Common.Extensions;
using SharedCookbook.Application.Cookbooks.Commands.CreateCookbook;
using SharedCookbook.Application.Recipes.Commands.CreateRecipe;
using SharedCookbook.Tests.Shared;

namespace SharedCookbook.Application.FunctionalTests;

[SetUpFixture]
public class Testing
{
    private static ITestDatabase _database = null!;
    private static CustomWebApplicationFactory _factory = null!;
    private static IServiceScopeFactory _scopeFactory = null!;
    private static string? _userId;

    [OneTimeSetUp]
    public async Task RunBeforeAnyTests()
    {
        _database = await TestDatabaseFactory.CreateAsync();

        _factory = new CustomWebApplicationFactory(_database.GetConnection());

        _scopeFactory = _factory.Services.GetRequiredService<IServiceScopeFactory>();
    }

    [OneTimeTearDown]
    public async Task RunAfterAnyTests()
    {
        await _database.DisposeAsync();
        await _factory.DisposeAsync();
    }

    internal static async Task<TResponse> SendAsync<TResponse>(IRequest<TResponse> request)
    {
        using var scope = _scopeFactory.CreateScope();

        var mediator = scope.ServiceProvider.GetRequiredService<ISender>();

        return await mediator.Send(request);
    }

    internal static async Task AssertStatusAsync(IRequest<IResult> request, int statusCode)
    {
        try
        {
            var result = await SendAsync(request);
            if (statusCode == StatusCodes.Status403Forbidden && result.GetType().Name == "ForbidHttpResult")
                return;

            Assert.That((result as IStatusCodeHttpResult)?.StatusCode, Is.EqualTo(statusCode));
        }
        catch (NotFoundException) when (statusCode == StatusCodes.Status404NotFound)
        {
            Assert.Pass();
        }
        catch (ForbiddenAccessException) when (statusCode == StatusCodes.Status403Forbidden)
        {
            Assert.Pass();
        }
    }

    internal static async Task<T> OkValueAsync<T>(IRequest<IResult> request)
    {
        var result = await SendAsync(request);
        if (result is IValueHttpResult<T> valueResult && valueResult.Value is not null)
            return valueResult.Value;

        throw new InvalidOperationException($"Expected a {typeof(T).Name} result, got {result.GetType().Name}.");
    }

    internal static async Task SendAsync(IBaseRequest request)
    {
        using var scope = _scopeFactory.CreateScope();

        var mediator = scope.ServiceProvider.GetRequiredService<ISender>();

        await mediator.Send(request);
    }

    internal static string? GetUserId()
    {
        return _userId;
    }

    internal static async Task<string> RunAsDefaultUserAsync()
    {
        return await RunAsUserAsync("test@local", "Testing1234!", Array.Empty<string>());
    }

    internal static async Task<bool> AnyAsync<TEntity>(
        Expression<Func<TEntity, bool>>? predicate = null,
        CancellationToken ct = default)
        where TEntity : class
    {
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var set = context.Set<TEntity>().AsNoTracking();

        return predicate is null
            ? await set.AnyAsync(ct)
            : await set.AnyAsync(predicate, ct);
    }

    internal static async Task<TEntity> SingleAsync<TEntity>(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken ct = default)
        where TEntity : class
    {
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        return await context.Set<TEntity>()
            .AsNoTracking()
            .SingleAsync(predicate, ct);
    }

    internal static async Task<string> RunAsUserAsync(string userName, string password, string[] roles)
    {
        using var scope = _scopeFactory.CreateScope();

        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        var user = new ApplicationUser { UserName = userName, Email = userName };

        var result = await userManager.CreateAsync(user, password);

        if (roles.IsNotEmpty())
        {
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            foreach (var role in roles)
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }

            await userManager.AddToRolesAsync(user, roles);
        }

        if (result.Succeeded)
        {
            _userId = user.Id;

            return _userId;
        }

        var errors = string.Join(Environment.NewLine, result.ToApplicationResult().Errors);

        throw new Exception($"Unable to create {userName}.{Environment.NewLine}{errors}");
    }

    internal static async Task<string> RunAsExistingUserAsync(string email)
    {
        using var scope = _scopeFactory.CreateScope();

        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        var user = await userManager.FindByEmailAsync(email)
            ?? throw new InvalidOperationException($"User {email} was not found.");

        _userId = user.Id;

        return user.Id;
    }

    internal static async Task ResetState()
    {
        try { await _database.ResetAsync(); }
        catch (Exception)
        {
            /* Ignore */
        }

        _userId = null;
    }

    internal static async Task<TResult> UseServiceAsync<TService, TResult>(Func<TService, Task<TResult>> action)
        where TService : notnull
    {
        using var scope = _scopeFactory.CreateScope();

        return await action(scope.ServiceProvider.GetRequiredService<TService>());
    }

    internal static async Task<TEntity?> FindAsync<TEntity>(params object[] keyValues) where TEntity : class
    {
        using var scope = _scopeFactory.CreateScope();

        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        return await context.FindAsync<TEntity>(keyValues);
    }

    internal static async Task<TEntity?> FirstOrDefaultAsync<TEntity>(Expression<Func<TEntity, bool>> predicate) where TEntity : class
    {
        using var scope = _scopeFactory.CreateScope();

        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        return await context.Set<TEntity>().AsNoTracking().FirstOrDefaultAsync(predicate);
    }

    internal static async Task<List<TEntity>> ListAsync<TEntity>() where TEntity : class
    {
        using var scope = _scopeFactory.CreateScope();

        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        return await context.Set<TEntity>().AsNoTracking().ToListAsync();
    }

    internal static async Task AddAsync<TEntity>(TEntity entity) where TEntity : class
    {
        using var scope = _scopeFactory.CreateScope();

        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        context.Add(entity);

        await context.SaveChangesAsync();
    }
    
    internal readonly record struct CreatedRecipe(Guid CookbookId, Guid RecipeId);

    internal static async Task<CreatedRecipe> CreateSimpleRecipe()
    {
        Guid cookbookId = await OkValueAsync<Guid>(new CreateCookbookCommand(Title: TestData.AnyNonEmptyString));

        var command = new CreateRecipeCommand
        {
            CookbookId = cookbookId,
            Recipe = RecipeTestData.GetSimpleCreateRecipeDto(),
        };

        return new CreatedRecipe(cookbookId, await OkValueAsync<Guid>(command));
    }

    internal static string  GetImageBaseUrl()
    {
        using var scope = _scopeFactory.CreateScope();
        
        var imageUploadOptions = scope.ServiceProvider.GetRequiredService<IOptions<ImageUploadOptions>>();
        
        return imageUploadOptions.Value.ImageBaseUrl;
    }
}
