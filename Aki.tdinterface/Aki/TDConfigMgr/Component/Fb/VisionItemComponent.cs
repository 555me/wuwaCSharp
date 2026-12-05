using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class VisionItemComponent : IComponentBase
{
	private IVisionItemComponent Instance;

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

	public static VisionItemComponent Create(IVisionItemComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new VisionItemComponent
		{
			Instance = instance.Value
		};
	}
}
