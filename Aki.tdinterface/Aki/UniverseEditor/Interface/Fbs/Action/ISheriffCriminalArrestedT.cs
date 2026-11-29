namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISheriffCriminalArrestedT
{
	public ECommonTipType Type { get; set; }

	public int Id { get; set; }

	public ISheriffCriminalArrestedT()
	{
		Type = ECommonTipType.ChallengeCondition;
		Id = 0;
	}
}
