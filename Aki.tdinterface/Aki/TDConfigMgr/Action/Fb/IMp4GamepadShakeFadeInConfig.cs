using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMp4GamepadShakeFadeInConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMp4GamepadShakeFadeInConfig Instance;

	public virtual float? FadeInTime
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.FadeInTime;
		}
	}

	public virtual EMp4GamepadShakeCurve? FadeInCurve
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return (EMp4GamepadShakeCurve)Instance.FadeInCurve;
		}
	}

	public static IMp4GamepadShakeFadeInConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IMp4GamepadShakeFadeInConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMp4GamepadShakeFadeInConfig
		{
			Instance = instance.Value
		};
	}
}
