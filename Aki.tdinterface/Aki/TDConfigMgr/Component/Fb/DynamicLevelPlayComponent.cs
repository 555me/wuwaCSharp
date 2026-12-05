using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class DynamicLevelPlayComponent : IComponentBase
{
	private IDynamicLevelPlayComponent Instance;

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

	public virtual int DynamicLevelPlayId => Instance.DynamicLevelPlayId;

	public static DynamicLevelPlayComponent Create(IDynamicLevelPlayComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new DynamicLevelPlayComponent
		{
			Instance = instance.Value
		};
	}
}
