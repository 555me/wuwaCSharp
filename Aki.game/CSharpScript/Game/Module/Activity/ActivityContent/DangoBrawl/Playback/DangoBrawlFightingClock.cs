namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Playback;

public class DangoBrawlFightingClock
{
	private float ElapsedMs;

	private float FightingElapsedMs;

	public float Elapsed => ElapsedMs;

	public float FightingElapsed => FightingElapsedMs;

	public float Tick(float deltaMs)
	{
		ElapsedMs += deltaMs;
		DangoBrawlBattleReportPlayer dangoBrawlBattleReportPlayer = DangoBrawlModel.Instance.GetBattleManager(needCheck: false)?.BattleReportPlayer;
		if (dangoBrawlBattleReportPlayer == null || !dangoBrawlBattleReportPlayer.IsFightOver())
		{
			FightingElapsedMs = ElapsedMs;
		}
		return ElapsedMs;
	}
}
