using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IBattleSettlement : IDynamicSettlementConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IBattleSettlement Instance;

	public override EDynamicSettlementType Type => (EDynamicSettlementType)Instance.Type;

	public virtual int? GamePlayCue
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.GamePlayCue;
		}
	}

	public virtual EBattleSettlementBgmType? BgmType
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return (EBattleSettlementBgmType)Instance.BgmType;
		}
	}

	public static IBattleSettlement Create(Aki.UniverseEditor.Interface.Fbs.Action.IBattleSettlement? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBattleSettlement
		{
			Instance = instance.Value
		};
	}
}
