using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IResetFocusConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IResetFocusConfig? FbInstance;

	protected IResetFocusConfig_SetValue? PocoInterface;

	private IBaseCurve _FadeInCurveCache;

	private bool _FadeInCurveInited;

	public virtual float FadeInTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FadeInTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.FadeInTime;
		}
		set
		{
			GetOrCreatePoco().FadeInTime = value;
		}
	}

	public virtual IBaseCurve FadeInCurve
	{
		get
		{
			if (_FadeInCurveInited)
			{
				return _FadeInCurveCache;
			}
			_FadeInCurveInited = true;
			if (FbInstance != null)
			{
				_FadeInCurveCache = IBaseCurve.Create(FbInstance.FadeInCurve);
			}
			else
			{
				_FadeInCurveCache = PocoInterface?.FadeInCurve;
			}
			return _FadeInCurveCache;
		}
		set
		{
			GetOrCreatePoco().FadeInCurve = value;
			_FadeInCurveInited = false;
		}
	}

	private IResetFocusConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IResetFocusConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IResetFocusConfig_SetValue());
	}

	public static IResetFocusConfig Create(Aki.TDConfigMgr.Action.Fb.IResetFocusConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IResetFocusConfig
		{
			FbInstance = instance
		};
	}

	public static IResetFocusConfig CreateFromSetValue(IResetFocusConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IResetFocusConfig
		{
			PocoInterface = value
		};
	}

	public IResetFocusConfig_SetValue ToSetValue()
	{
		return new IResetFocusConfig_SetValue
		{
			FadeInTime = FadeInTime,
			FadeInCurve = FadeInCurve
		};
	}
}
