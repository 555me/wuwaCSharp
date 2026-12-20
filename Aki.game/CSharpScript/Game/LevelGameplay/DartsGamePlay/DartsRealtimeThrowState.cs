using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay;

internal sealed class DartsRealtimeThrowState
{
	public DartsAimState Aim { get; }

	public DartsQteState Qte { get; }

	public DartsResolvedDartConfig DartConfig { get; }

	public DartsRealtimeThrowState(DartsAimState aim, DartsQteState qte, in DartsResolvedDartConfig dartConfig)
	{
		Aim = aim;
		Qte = qte;
		DartConfig = dartConfig;
	}
}
