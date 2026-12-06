using CFBPoll.Core.Models;
using CFBPoll.Core.Modules;
using Xunit;

namespace CFBPoll.Core.Tests.Modules;

public class PredictionResultMatcherTests
{
    [Fact]
    public void Constructor_NullGames_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new PredictionResultMatcher(null!));
    }

    [Fact]
    public void FindFinalScore_ExactTeamMatch_ReturnsScoreAsIs()
    {
        var matcher = new PredictionResultMatcher([BuildGame("Team A", "Team B", homePoints: 24, awayPoints: 17)]);

        var finalScore = matcher.FindFinalScore(BuildPrediction("Team A", "Team B"));

        Assert.Equal((24, 17), finalScore);
    }

    [Fact]
    public void FindFinalScore_GameIDMatchesFlippedGame_ReturnsScoreInPredictionOrder()
    {
        var matcher = new PredictionResultMatcher([BuildGame("Team B", "Team A", homePoints: 10, awayPoints: 31, gameID: 501)]);

        var finalScore = matcher.FindFinalScore(BuildPrediction("Team A", "Team B", gameID: 501));

        Assert.Equal((31, 10), finalScore);
    }

    [Fact]
    public void FindFinalScore_GameIDTakesPriorityOverTeamMatch_UsesGameIDGame()
    {
        var matcher = new PredictionResultMatcher(
        [
            BuildGame("Team A", "Team B", homePoints: 7, awayPoints: 3, gameID: 502),
            BuildGame("Team A", "Team B", homePoints: 35, awayPoints: 14, gameID: 503)
        ]);

        var finalScore = matcher.FindFinalScore(BuildPrediction("Team A", "Team B", gameID: 503));

        Assert.Equal((35, 14), finalScore);
    }

    [Fact]
    public void FindFinalScore_GameMissingScore_ReturnsNull()
    {
        var matcher = new PredictionResultMatcher([new Game { AwayTeam = "Team B", HomePoints = 21, HomeTeam = "Team A" }]);

        var finalScore = matcher.FindFinalScore(BuildPrediction("Team A", "Team B"));

        Assert.Null(finalScore);
    }

    [Fact]
    public void FindFinalScore_NoMatchingGame_ReturnsNull()
    {
        var matcher = new PredictionResultMatcher([BuildGame("Team C", "Team D", homePoints: 20, awayPoints: 13, gameID: 504)]);

        var finalScore = matcher.FindFinalScore(BuildPrediction("Team A", "Team B", gameID: 505));

        Assert.Null(finalScore);
    }

    [Fact]
    public void FindFinalScore_NullPrediction_ThrowsArgumentNullException()
    {
        var matcher = new PredictionResultMatcher([]);

        Assert.Throws<ArgumentNullException>(() => matcher.FindFinalScore(null!));
    }

    [Fact]
    public void FindFinalScore_ReversedTeamsWithoutGameID_ReturnsScoreInPredictionOrder()
    {
        var matcher = new PredictionResultMatcher([BuildGame("Team B", "Team A", homePoints: 13, awayPoints: 27)]);

        var finalScore = matcher.FindFinalScore(BuildPrediction("Team A", "Team B"));

        Assert.Equal((27, 13), finalScore);
    }

    [Fact]
    public void FindFinalScore_UnknownGameID_FallsBackToTeams()
    {
        var matcher = new PredictionResultMatcher([BuildGame("Team B", "Team A", homePoints: 17, awayPoints: 20, gameID: 506)]);

        var finalScore = matcher.FindFinalScore(BuildPrediction("Team A", "Team B", gameID: 507));

        Assert.Equal((20, 17), finalScore);
    }

    private static Game BuildGame(string homeTeam, string awayTeam, int homePoints, int awayPoints, long? gameID = null) =>
        new()
        {
            AwayPoints = awayPoints,
            AwayTeam = awayTeam,
            GameID = gameID,
            HomePoints = homePoints,
            HomeTeam = homeTeam
        };

    private static GamePrediction BuildPrediction(string homeTeam, string awayTeam, long? gameID = null) =>
        new()
        {
            AwayTeam = awayTeam,
            GameID = gameID,
            HomeTeam = homeTeam
        };
}
