using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class DynamicSpawnMonsterPointComponent : IComponentBase
{
	private IDynamicSpawnMonsterPointComponent Instance;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual int? TagId
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.TagId;
		}
	}

	public static DynamicSpawnMonsterPointComponent Create(IDynamicSpawnMonsterPointComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new DynamicSpawnMonsterPointComponent
		{
			Instance = instance.Value
		};
	}
}
