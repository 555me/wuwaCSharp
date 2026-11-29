using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class LifePointCenterComponent : IComponentBase
{
	private ILifePointCenterComponent Instance;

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

	public static LifePointCenterComponent Create(ILifePointCenterComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new LifePointCenterComponent
		{
			Instance = instance.Value
		};
	}
}
