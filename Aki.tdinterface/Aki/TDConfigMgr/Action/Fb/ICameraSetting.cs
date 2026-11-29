using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICameraSetting
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICameraSetting Instance;

	public virtual float Aperture => Instance.Aperture;

	public virtual float FocalLength => Instance.FocalLength;

	public virtual float FocusDistance => Instance.FocusDistance;

	public virtual float FocalRegion => Instance.FocalRegion;

	public virtual float? Fov
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Fov;
		}
	}

	public static ICameraSetting Create(Aki.UniverseEditor.Interface.Fbs.Action.ICameraSetting? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICameraSetting
		{
			Instance = instance.Value
		};
	}
}
