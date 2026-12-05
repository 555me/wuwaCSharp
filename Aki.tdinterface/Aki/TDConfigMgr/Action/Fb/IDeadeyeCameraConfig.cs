using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDeadeyeCameraConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDeadeyeCameraConfig Instance;

	public virtual int LookAtPointId => Instance.LookAtPointId;

	public virtual int? SubLensTag
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.SubLensTag;
		}
	}

	public virtual float TransitionTime => Instance.TransitionTime;

	public static IDeadeyeCameraConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IDeadeyeCameraConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDeadeyeCameraConfig
		{
			Instance = instance.Value
		};
	}
}
