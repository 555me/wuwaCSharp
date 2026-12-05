namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICommonTipGeneralFloatingTipT
{
	public ECommonTipType Type { get; set; }

	public string TidMainText { get; set; }

	public ICommonTipGeneralFloatingTipT()
	{
		Type = ECommonTipType.ChallengeCondition;
		TidMainText = null;
	}
}
