namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITeachAutoShowEndT
{
	public ECommonTipType Type { get; set; }

	public string TidMainText { get; set; }

	public ITeachAutoShowEndT()
	{
		Type = ECommonTipType.ChallengeCondition;
		TidMainText = null;
	}
}
