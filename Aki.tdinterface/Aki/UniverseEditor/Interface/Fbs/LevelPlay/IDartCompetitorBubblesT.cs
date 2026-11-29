using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IDartCompetitorBubblesT
{
	public IBubbleIndexT PlayerRoundScoreOver150 { get; set; }

	public IBubbleIndexT CompetitorRoundScoreOver150 { get; set; }

	public IBubbleIndexT CompetitorRoundScore100To149 { get; set; }

	public IBubbleIndexT CompetitorHitZeroScore { get; set; }

	public IDartCompetitorBubblesT()
	{
		PlayerRoundScoreOver150 = null;
		CompetitorRoundScoreOver150 = null;
		CompetitorRoundScore100To149 = null;
		CompetitorHitZeroScore = null;
	}
}
