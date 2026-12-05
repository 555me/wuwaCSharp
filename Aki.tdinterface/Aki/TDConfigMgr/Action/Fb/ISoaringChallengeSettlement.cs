using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISoaringChallengeSettlement : IDynamicSettlementConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISoaringChallengeSettlement Instance;

	public override EDynamicSettlementType Type => (EDynamicSettlementType)Instance.Type;

	public static ISoaringChallengeSettlement Create(Aki.UniverseEditor.Interface.Fbs.Action.ISoaringChallengeSettlement? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISoaringChallengeSettlement
		{
			Instance = instance.Value
		};
	}
}
