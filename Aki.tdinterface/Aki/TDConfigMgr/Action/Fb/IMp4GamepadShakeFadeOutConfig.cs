using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMp4GamepadShakeFadeOutConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMp4GamepadShakeFadeOutConfig Instance;

	public virtual float? FadeOutTime
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.FadeOutTime;
		}
	}

	public virtual EMp4GamepadShakeCurve? FadeOutCurve
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return (EMp4GamepadShakeCurve)Instance.FadeOutCurve;
		}
	}

	public static IMp4GamepadShakeFadeOutConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IMp4GamepadShakeFadeOutConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMp4GamepadShakeFadeOutConfig
		{
			Instance = instance.Value
		};
	}
}
