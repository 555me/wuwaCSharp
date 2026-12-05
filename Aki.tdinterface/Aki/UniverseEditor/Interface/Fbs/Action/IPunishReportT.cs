namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPunishReportT
{
	public ECommonTipType Type { get; set; }

	public string MainText { get; set; }

	public string SubText { get; set; }

	public EPunishReportShowType ShowType { get; set; }

	public byte NullMask { get; set; }

	public IPunishReportT()
	{
		Type = ECommonTipType.ChallengeCondition;
		MainText = null;
		SubText = null;
		ShowType = EPunishReportShowType.Default;
		NullMask = 0;
	}
}
