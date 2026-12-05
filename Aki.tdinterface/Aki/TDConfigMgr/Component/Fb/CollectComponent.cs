using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class CollectComponent : IComponentBase
{
	private ICollectComponent Instance;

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

	public virtual bool? IsDisableOneClickCollection
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.IsDisableOneClickCollection;
		}
	}

	public static CollectComponent Create(ICollectComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new CollectComponent
		{
			Instance = instance.Value
		};
	}
}
