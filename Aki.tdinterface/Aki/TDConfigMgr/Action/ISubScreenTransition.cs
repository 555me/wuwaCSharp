using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISubScreenTransition
{
	protected Aki.TDConfigMgr.Action.Fb.ISubScreenTransition? FbInstance;

	protected ISubScreenTransition_SetValue? PocoInterface;

	public virtual float TransitionDuration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TransitionDuration;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.TransitionDuration;
		}
		set
		{
			GetOrCreatePoco().TransitionDuration = value;
		}
	}

	public virtual string TransitionCurve
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TransitionCurve;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TransitionCurve;
		}
		set
		{
			GetOrCreatePoco().TransitionCurve = value;
		}
	}

	private ISubScreenTransition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISubScreenTransition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISubScreenTransition_SetValue());
	}

	public static ISubScreenTransition Create(Aki.TDConfigMgr.Action.Fb.ISubScreenTransition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISubScreenTransition
		{
			FbInstance = instance
		};
	}

	public static ISubScreenTransition CreateFromSetValue(ISubScreenTransition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISubScreenTransition
		{
			PocoInterface = value
		};
	}

	public ISubScreenTransition_SetValue ToSetValue()
	{
		return new ISubScreenTransition_SetValue
		{
			TransitionDuration = TransitionDuration,
			TransitionCurve = TransitionCurve
		};
	}
}
