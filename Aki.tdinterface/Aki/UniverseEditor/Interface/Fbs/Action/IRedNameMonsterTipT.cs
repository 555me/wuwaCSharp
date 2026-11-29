namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRedNameMonsterTipT
{
	public ECommonTipType Type { get; set; }

	public int MonsterId { get; set; }

	public float Duration { get; set; }

	public IRedNameMonsterTipT()
	{
		Type = ECommonTipType.ChallengeCondition;
		MonsterId = 0;
		Duration = 0f;
	}
}
