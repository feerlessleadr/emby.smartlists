using Emby.Plugin.SmartLists.Core.Models;
using Emby.Plugin.SmartLists.Core.QueryEngine;
using Emby.Plugin.SmartLists.Services.Shared;

namespace Emby.Plugin.SmartLists.Tests.Services.Shared;

public class AutoRefreshFavoriteActorsTests
{
    private static List<ExpressionSet> Sets(params Expression[] expressions)
        => [new ExpressionSet { Expressions = [.. expressions] }];

    [Fact]
    public void UsesFavoriteActors_RecognisesRule()
    {
        Assert.True(AutoRefreshService.UsesFavoriteActors(
            Sets(new Expression("FavoriteActors", "Equal", "true"))));
    }

    [Fact]
    public void UsesFavoriteActors_RecognisesUnfavouritedRule()
    {
        Assert.True(AutoRefreshService.UsesFavoriteActors(
            Sets(new Expression("FavoriteActors", "Equal", "false"))));
    }

    [Fact]
    public void UsesFavoriteActors_IgnoresOtherRules()
    {
        Assert.False(AutoRefreshService.UsesFavoriteActors(
            Sets(new Expression("Actors", "Contains", "Sample Actor"))));

        Assert.False(AutoRefreshService.UsesFavoriteActors(
            Sets(new Expression("IsFavorite", "Equal", "true"))));
    }

    [Fact]
    public void UsesFavoriteActors_FindsRuleInSecondGroup()
    {
        List<ExpressionSet> sets =
        [
            new ExpressionSet
            {
                Expressions = [new Expression("Name", "Contains", "Test")]
            },
            new ExpressionSet
            {
                Expressions = [new Expression("FavoriteActors", "Equal", "true")]
            }
        ];

        Assert.True(AutoRefreshService.UsesFavoriteActors(sets));
    }

    [Fact]
    public void UsesFavoriteActors_HandlesEmptyRules()
    {
        Assert.False(AutoRefreshService.UsesFavoriteActors(null));
        Assert.False(AutoRefreshService.UsesFavoriteActors([]));
        Assert.False(AutoRefreshService.UsesFavoriteActors(
            [new ExpressionSet()]));
    }
}
