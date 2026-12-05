using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class PlayDynamicSettlement : ActionParams
{
	private IPlayDynamicSettlement Instance;

	private Aki.TDConfigMgr.Action.IDynamicSettlementConfig _DynamicSettlementConfigCache;

	private bool _DynamicSettlementConfigInited;

	public virtual Aki.TDConfigMgr.Action.IDynamicSettlementConfig DynamicSettlementConfig
	{
		get
		{
			if (_DynamicSettlementConfigInited)
			{
				return _DynamicSettlementConfigCache;
			}
			_DynamicSettlementConfigInited = true;
			_DynamicSettlementConfigCache = ActionReadHelper.ReadPlayDynamicSettlement_DynamicSettlementConfig(Instance);
			return _DynamicSettlementConfigCache;
		}
	}

	public static PlayDynamicSettlement Create(IPlayDynamicSettlement? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new PlayDynamicSettlement
		{
			Instance = instance.Value
		};
	}
}
