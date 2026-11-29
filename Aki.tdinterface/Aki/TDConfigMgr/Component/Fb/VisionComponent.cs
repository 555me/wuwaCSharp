using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class VisionComponent : IComponentBase
{
	private IVisionComponent Instance;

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

	public virtual int VisionId => Instance.VisionId;

	public static VisionComponent Create(IVisionComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new VisionComponent
		{
			Instance = instance.Value
		};
	}
}
