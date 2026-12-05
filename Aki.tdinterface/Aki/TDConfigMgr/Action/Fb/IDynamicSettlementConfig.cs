using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDynamicSettlementConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDynamicSettlementConfig Instance;

	public virtual EDynamicSettlementType Type => (EDynamicSettlementType)Instance.Type;

	public static IDynamicSettlementConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IDynamicSettlementConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDynamicSettlementConfig
		{
			Instance = instance.Value
		};
	}
}
