namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDynamicSettlementConfigT
{
	public EDynamicSettlementType Type { get; set; }

	public IDynamicSettlementConfigT()
	{
		Type = EDynamicSettlementType.Battle;
	}
}
