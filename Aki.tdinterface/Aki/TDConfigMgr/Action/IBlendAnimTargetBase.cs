using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IBlendAnimTargetBase
{
	protected Aki.TDConfigMgr.Action.Fb.IBlendAnimTargetBase? FbInstance;

	protected IBlendAnimTargetBase_SetValue? PocoInterface;

	public virtual EBlendAnimTarget Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EBlendAnimTarget.Player;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IBlendAnimTargetBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBlendAnimTargetBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBlendAnimTargetBase_SetValue());
	}

	public static IBlendAnimTargetBase Create(Aki.TDConfigMgr.Action.Fb.IBlendAnimTargetBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBlendAnimTargetBase
		{
			FbInstance = instance
		};
	}

	public static IBlendAnimTargetBase CreateFromSetValue(IBlendAnimTargetBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBlendAnimTargetBase
		{
			PocoInterface = value
		};
	}

	public IBlendAnimTargetBase_SetValue ToSetValue()
	{
		return new IBlendAnimTargetBase_SetValue
		{
			Type = Type
		};
	}
}
