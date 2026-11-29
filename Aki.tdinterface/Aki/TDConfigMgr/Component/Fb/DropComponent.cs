using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class DropComponent : IComponentBase
{
	private IDropComponent Instance;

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

	public static DropComponent Create(IDropComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new DropComponent
		{
			Instance = instance.Value
		};
	}
}
