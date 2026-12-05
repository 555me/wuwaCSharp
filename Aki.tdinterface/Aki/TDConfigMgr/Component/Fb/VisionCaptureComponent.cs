using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class VisionCaptureComponent : IComponentBase
{
	private IVisionCaptureComponent Instance;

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

	public virtual int VisionCaptureId => Instance.VisionCaptureId;

	public virtual int? VisionCaptureProb
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.VisionCaptureProb;
		}
	}

	public static VisionCaptureComponent Create(IVisionCaptureComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new VisionCaptureComponent
		{
			Instance = instance.Value
		};
	}
}
