using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class AdviseItemComponent : IComponentBase
{
	private IAdviseItemComponent Instance;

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

	public static AdviseItemComponent Create(IAdviseItemComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new AdviseItemComponent
		{
			Instance = instance.Value
		};
	}
}
