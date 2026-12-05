using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISetBehaviorPaused
{
	protected Aki.TDConfigMgr.Action.Fb.ISetBehaviorPaused? FbInstance;

	protected ISetBehaviorPaused_SetValue? PocoInterface;

	public virtual bool IsPaused
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsPaused;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsPaused;
		}
		set
		{
			GetOrCreatePoco().IsPaused = value;
		}
	}

	private ISetBehaviorPaused_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISetBehaviorPaused 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISetBehaviorPaused_SetValue());
	}

	public static ISetBehaviorPaused Create(Aki.TDConfigMgr.Action.Fb.ISetBehaviorPaused? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISetBehaviorPaused
		{
			FbInstance = instance
		};
	}

	public static ISetBehaviorPaused CreateFromSetValue(ISetBehaviorPaused_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISetBehaviorPaused
		{
			PocoInterface = value
		};
	}

	public ISetBehaviorPaused_SetValue ToSetValue()
	{
		return new ISetBehaviorPaused_SetValue
		{
			IsPaused = IsPaused
		};
	}
}
