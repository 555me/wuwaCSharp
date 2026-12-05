namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITeachAutoShowStartT
{
	public ECommonTipType Type { get; set; }

	public string TidMainText { get; set; }

	public ITeachAutoShowStartT()
	{
		Type = ECommonTipType.ChallengeCondition;
		TidMainText = null;
	}
}
