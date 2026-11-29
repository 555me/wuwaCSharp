namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFrequencyDetectionTipT
{
	public ECommonTipType Type { get; set; }

	public ICommonTalkMessageT Content { get; set; }

	public IFrequencyDetectionTipT()
	{
		Type = ECommonTipType.ChallengeCondition;
		Content = null;
	}
}
