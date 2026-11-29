namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class INightmareSpawnPointTipT
{
	public ECommonTipType Type { get; set; }

	public string TidMainText { get; set; }

	public string TidSubText { get; set; }

	public INightmareSpawnPointTipT()
	{
		Type = ECommonTipType.ChallengeCondition;
		TidMainText = null;
		TidSubText = null;
	}
}
