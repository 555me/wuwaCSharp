using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISetBattleTagConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISetBattleTagConfig Instance;

	public virtual int EntityId => Instance.EntityId;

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

	public static ISetBattleTagConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ISetBattleTagConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISetBattleTagConfig
		{
			Instance = instance.Value
		};
	}
}
