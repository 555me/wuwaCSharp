using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IPosRollbackConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IPosRollbackConfig Instance;

	public virtual int? RangeEntityId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.RangeEntityId;
		}
	}

	public virtual int PositionEntityId => Instance.PositionEntityId;

	public virtual bool? GravityFlip
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.GravityFlip;
		}
	}

	public static IPosRollbackConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.IPosRollbackConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPosRollbackConfig
		{
			Instance = instance.Value
		};
	}
}
