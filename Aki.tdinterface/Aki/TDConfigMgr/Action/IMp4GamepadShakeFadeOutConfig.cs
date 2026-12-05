using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMp4GamepadShakeFadeOutConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IMp4GamepadShakeFadeOutConfig? FbInstance;

	protected IMp4GamepadShakeFadeOutConfig_SetValue? PocoInterface;

	public virtual float? FadeOutTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FadeOutTime;
			}
			return PocoInterface?.FadeOutTime;
		}
		set
		{
			GetOrCreatePoco().FadeOutTime = value;
		}
	}

	public virtual EMp4GamepadShakeCurve? FadeOutCurve
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FadeOutCurve;
			}
			return PocoInterface?.FadeOutCurve;
		}
		set
		{
			GetOrCreatePoco().FadeOutCurve = value;
		}
	}

	private IMp4GamepadShakeFadeOutConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMp4GamepadShakeFadeOutConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMp4GamepadShakeFadeOutConfig_SetValue());
	}

	public static IMp4GamepadShakeFadeOutConfig Create(Aki.TDConfigMgr.Action.Fb.IMp4GamepadShakeFadeOutConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMp4GamepadShakeFadeOutConfig
		{
			FbInstance = instance
		};
	}

	public static IMp4GamepadShakeFadeOutConfig CreateFromSetValue(IMp4GamepadShakeFadeOutConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMp4GamepadShakeFadeOutConfig
		{
			PocoInterface = value
		};
	}

	public IMp4GamepadShakeFadeOutConfig_SetValue ToSetValue()
	{
		return new IMp4GamepadShakeFadeOutConfig_SetValue
		{
			FadeOutTime = FadeOutTime,
			FadeOutCurve = FadeOutCurve
		};
	}
}
