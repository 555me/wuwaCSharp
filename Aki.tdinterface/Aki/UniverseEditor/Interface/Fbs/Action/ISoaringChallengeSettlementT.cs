namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISoaringChallengeSettlementT
{
	public EDynamicSettlementType Type { get; set; }

	public ISoaringChallengeSettlementT()
	{
		Type = EDynamicSettlementType.Battle;
	}
}
