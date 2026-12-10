using SharedCookbook.Application.Common.Behaviours;
using SharedCookbook.Application.Common.Interfaces;
using SharedCookbook.Application.Common.Mediator;
using SharedCookbook.Application.Common.Security;
using SharedCookbook.Application.Cookbooks.Commands.CreateCookbook;
using SharedCookbook.Application.Cookbooks.Queries.GetCookbooksWithPagination;
using SharedCookbook.Application.InvitationTokens.Commands.CreateInvitationToken;
using SharedCookbook.Application.Invitations.Commands.CreateInvitation;

namespace SharedCookbook.Application.UnitTests.Common.Security;

public class WhenRequestIsOutsideACookbook
{
    [Test]
    public async Task ShouldSkipMembershipLookup()
    {
        var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);
        var behaviour = new CookbookAccessBehaviour<CreateCookbookCommand, int>(
            Mock.Of<IUser>(),
            context.Object,
            new CookbookContext());

        var actual = await behaviour.Handle(new CreateCookbookCommand(Title: "title"), _ => Task.FromResult(1));

        Assert.That(actual, Is.EqualTo(1));
    }
}

public class WhenCookbookScopedRequestsOptIn
{
    private static readonly HashSet<Type> Excluded =
    [
        typeof(CreateCookbookCommand),
        typeof(GetCookbooksWithPaginationQuery)
    ];

    [Test]
    public void RequestsInCookbookNamespacesImplementICookbookRequest()
    {
        var missing = CookbookRequestTypes()
            .Where(type => !Excluded.Contains(type))
            .Where(type => !typeof(ICookbookRequest).IsAssignableFrom(type))
            .Select(type => type.FullName)
            .ToArray();

        Assert.That(missing, Is.Empty);
    }

    [Test]
    public void CreateInvitationRequiresCookbookAccess() =>
        Assert.That(typeof(ICookbookRequest).IsAssignableFrom(typeof(CreateInvitationCommand)), Is.True);

    [Test]
    public void CreateInvitationTokenRequiresCookbookAccess() =>
        Assert.That(typeof(ICookbookRequest).IsAssignableFrom(typeof(CreateInvitationTokenCommand)), Is.True);

    private static IEnumerable<Type> CookbookRequestTypes() =>
        typeof(ICookbookRequest).Assembly.GetTypes()
            .Where(type => type is { IsAbstract: false, IsInterface: false })
            .Where(type => type.Namespace is not null && IsCookbookNamespace(type.Namespace))
            .Where(type => type.GetInterfaces().Any(implemented =>
                implemented.IsGenericType && implemented.GetGenericTypeDefinition() == typeof(IRequest<>)));

    private static bool IsCookbookNamespace(string typeNamespace) =>
        typeNamespace.Contains(".Cookbooks", StringComparison.Ordinal)
        || typeNamespace.Contains(".Recipes", StringComparison.Ordinal)
        || typeNamespace.Contains(".Memberships", StringComparison.Ordinal);
}
