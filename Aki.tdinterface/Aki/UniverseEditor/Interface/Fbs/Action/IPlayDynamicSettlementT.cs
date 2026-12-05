namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlayDynamicSettlementT
{
	public TDynamicSettlementConfigUnion DynamicSettlementConfig { get; set; }

	public IPlayDynamicSettlementT()
	{
		DynamicSettlementConfig = null;
	}
}
