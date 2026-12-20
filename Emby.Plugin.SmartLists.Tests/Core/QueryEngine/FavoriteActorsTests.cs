using Emby.Plugin.SmartLists.Core.QueryEngine;
using System;

namespace Emby.Plugin.SmartLists.Tests.Core.QueryEngine;

/// <summary>
/// Tests the user-specific Favourite Actors rule.
/// These tests exercise the rule evaluator without a live Emby server.
/// </summary>
public class FavoriteActorsTests
{
    private const string UserIdDashed = "3fa85f64-5717-4562-b3fc-2c963f66afa6";
    private const string OtherUserIdDashed = "8e95fce0-89bb-423a-9c2f-718fc8f7b190";

    private static string UserIdN => Guid.Parse(UserIdDashed).ToString("N");
    private static string OtherUserIdN => Guid.Parse(OtherUserIdDashed).ToString("N");

    private static Func<Operand, bool> Compile(
        string op,
        string target,
        string? userId = UserIdDashed)
    {
        return Engine.CompileRule<Operand>(
            new Expression("FavoriteActors", op, target)
            {
                UserId = userId
            },
            string.Empty);
    }

    [Theory]
    [InlineData(true, "Equal", "true", true)]
    [InlineData(true, "Equal", "false", false)]
    [InlineData(false, "Equal", "true", false)]
    [InlineData(false, "Equal", "false", true)]
    [InlineData(true, "NotEqual", "true", false)]
    [InlineData(false, "NotEqual", "true", true)]
    public void FavoriteActors_EvaluatesBooleanRules(
        bool isFavorite,
        string op,
        string target,
        bool expected)
    {
        var operand = new Operand("Test Video");
        operand.FavoriteActorsByUser[UserIdN] = isFavorite;

        Assert.Equal(expected, Compile(op, target)(operand));
    }

    [Fact]
    public void FavoriteActors_MissingUserDataDefaultsToFalse()
    {
        var operand = new Operand("Test Video");

        Assert.False(Compile("Equal", "true")(operand));
        Assert.True(Compile("Equal", "false")(operand));
    }

    [Fact]
    public void FavoriteActors_IsSpecificToSelectedUser()
    {
        var operand = new Operand("Test Video");

        operand.FavoriteActorsByUser[UserIdN] = true;
        operand.FavoriteActorsByUser[OtherUserIdN] = false;

        Assert.True(Compile("Equal", "true", UserIdDashed)(operand));
        Assert.False(Compile("Equal", "true", OtherUserIdDashed)(operand));
    }

    [Fact]
    public void FavoriteActors_NormalizesUserIds()
    {
        var operand = new Operand("Test Video");
        operand.FavoriteActorsByUser[UserIdN] = true;

        Assert.True(Compile("Equal", "true", UserIdDashed)(operand));
        Assert.True(Compile("Equal", "true", UserIdN)(operand));
    }

    [Fact]
    public void FavoriteActors_UsesPlaylistOwnerWhenUserIdIsMissing()
    {
        var operand = new Operand("Test Video");
        operand.FavoriteActorsByUser[UserIdN] = true;

        var rule = Engine.CompileRule<Operand>(
            new Expression("FavoriteActors", "Equal", "true"),
            UserIdDashed);

        Assert.True(rule(operand));
    }

    [Fact]
    public void FavoriteActors_RequiresAUserId()
    {
        Assert.Throws<ArgumentException>(() =>
            Engine.CompileRule<Operand>(
                new Expression("FavoriteActors", "Equal", "true"),
                string.Empty));
    }

    [Theory]
    [InlineData("Contains")]
    [InlineData("GreaterThan")]
    public void FavoriteActors_RejectsUnsupportedOperators(string op)
    {
        Assert.Throws<ArgumentException>(() =>
            Compile(op, "true"));
    }
}