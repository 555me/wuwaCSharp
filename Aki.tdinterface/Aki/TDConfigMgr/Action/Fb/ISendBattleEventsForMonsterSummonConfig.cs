using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISendBattleEventsForMonsterSummonConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISendBattleEventsForMonsterSummonConfig Instance;

	public virtual int TagConfigId => Instance.TagConfigId;

	public virtual int? DelayTime
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.DelayTime;
		}
	}

	public static ISendBattleEventsForMonsterSummonConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ISendBattleEventsForMonsterSummonConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISendBattleEventsForMonsterSummonConfig
		{
			Instance = instance.Value
		};
	}
}
