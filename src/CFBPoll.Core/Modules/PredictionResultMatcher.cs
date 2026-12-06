using CFBPoll.Core.Models;

namespace CFBPoll.Core.Modules;

/// <summary>
/// Finds the final score of a predicted game among a set of played games. Matches by GameID when both sides
/// have one, otherwise by the two teams in either home/away order, since CFBD can swap which team is home
/// after predictions are generated (mostly at neutral sites). The score is returned in the prediction's own
/// home/away order, which is the order its spread and picks were written in.
/// </summary>
internal sealed class PredictionResultMatcher
{
    private readonly Dictionary<long, Game> _gamesByGameID;
    private readonly Dictionary<string, Game> _gamesByKey;

    /// <summary>
    /// Indexes the given games. Games missing either team or either score are ignored.
    /// </summary>
    public PredictionResultMatcher(IEnumerable<Game> games)
    {
        ArgumentNullException.ThrowIfNull(games);

        var playedGames = games
            .Where(g => g.HomeTeam is not null && g.AwayTeam is not null && g.HomePoints.HasValue && g.AwayPoints.HasValue)
            .ToList();

        _gamesByGameID = playedGames
            .Where(g => g.GameID.HasValue)
            .GroupBy(g => g.GameID!.Value)
            .ToDictionary(g => g.Key, g => g.First());
        _gamesByKey = playedGames
            .GroupBy(g => PredictionGrader.BuildMatchKey(g.HomeTeam!, g.AwayTeam!))
            .ToDictionary(g => g.Key, g => g.First());
    }

    /// <summary>
    /// Returns the matched game's final score in the prediction's home/away order, or null when no game matches.
    /// </summary>
    public (int HomeScore, int AwayScore)? FindFinalScore(GamePrediction prediction)
    {
        ArgumentNullException.ThrowIfNull(prediction);

        if (prediction.GameID.HasValue && _gamesByGameID.TryGetValue(prediction.GameID.Value, out var byGameID))
            return ToPredictionOrder(prediction, byGameID);

        if (_gamesByKey.TryGetValue(PredictionGrader.BuildMatchKey(prediction.HomeTeam, prediction.AwayTeam), out var exact))
            return (exact.HomePoints!.Value, exact.AwayPoints!.Value);

        if (_gamesByKey.TryGetValue(PredictionGrader.BuildMatchKey(prediction.AwayTeam, prediction.HomeTeam), out var reversed))
            return (reversed.AwayPoints!.Value, reversed.HomePoints!.Value);

        return null;
    }

    private (int HomeScore, int AwayScore) ToPredictionOrder(GamePrediction prediction, Game game)
    {
        var scoic = StringComparison.OrdinalIgnoreCase;
        var isReversed = string.Equals(game.HomeTeam, prediction.AwayTeam, scoic)
            && string.Equals(game.AwayTeam, prediction.HomeTeam, scoic);

        return isReversed
            ? (game.AwayPoints!.Value, game.HomePoints!.Value)
            : (game.HomePoints!.Value, game.AwayPoints!.Value);
    }
}
