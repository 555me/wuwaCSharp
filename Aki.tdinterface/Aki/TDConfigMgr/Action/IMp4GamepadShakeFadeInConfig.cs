using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMp4GamepadShakeFadeInConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IMp4GamepadShakeFadeInConfig? FbInstance;

	protected IMp4GamepadShakeFadeInConfig_SetValue? PocoInterface;

	public virtual float? FadeInTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FadeInTime;
			}
			return PocoInterface?.FadeInTime;
		}
		set
		{
			GetOrCreatePoco().FadeInTime = value;
		}
	}

	public virtual EMp4GamepadShakeCurve? FadeInCurve
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FadeInCurve;
			}
			return PocoInterface?.FadeInCurve;
		}
		set
		{
			GetOrCreatePoco().FadeInCurve = value;
		}
	}

	private IMp4GamepadShakeFadeInConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMp4GamepadShakeFadeInConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMp4GamepadShakeFadeInConfig_SetValue());
	}

	public static IMp4GamepadShakeFadeInConfig Create(Aki.TDConfigMgr.Action.Fb.IMp4GamepadShakeFadeInConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMp4GamepadShakeFadeInConfig
		{
			FbInstance = instance
		};
	}

	public static IMp4GamepadShakeFadeInConfig CreateFromSetValue(IMp4GamepadShakeFadeInConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMp4GamepadShakeFadeInConfig
		{
			PocoInterface = value
		};
	}

	public IMp4GamepadShakeFadeInConfig_SetValue ToSetValue()
	{
		return new IMp4GamepadShakeFadeInConfig_SetValue
		{
			FadeInTime = FadeInTime,
			FadeInCurve = FadeInCurve
		};
	}
}
