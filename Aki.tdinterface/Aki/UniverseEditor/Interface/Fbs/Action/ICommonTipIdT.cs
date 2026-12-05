namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICommonTipIdT
{
	public ECommonTipType Type { get; set; }

	public int Id { get; set; }

	public ICommonTipIdT()
	{
		Type = ECommonTipType.ChallengeCondition;
		Id = 0;
	}
}
