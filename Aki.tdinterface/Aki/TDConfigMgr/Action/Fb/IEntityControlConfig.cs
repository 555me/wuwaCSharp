using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IEntityControlConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IEntityControlConfig Instance;

	public virtual bool? IsControlPlayer
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsControlPlayer;
		}
	}

	public virtual bool? HideSkipButton
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.HideSkipButton;
		}
	}

	public virtual EEntityControlCameraMode? CameraMode
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return (EEntityControlCameraMode)Instance.CameraMode;
		}
	}

	public static IEntityControlConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IEntityControlConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEntityControlConfig
		{
			Instance = instance.Value
		};
	}
}
