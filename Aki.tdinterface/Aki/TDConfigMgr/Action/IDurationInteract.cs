using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDurationInteract
{
	protected Aki.TDConfigMgr.Action.Fb.IDurationInteract? FbInstance;

	protected IDurationInteract_SetValue? PocoInterface;

	public virtual float Duration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Duration;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Duration;
		}
		set
		{
			GetOrCreatePoco().Duration = value;
		}
	}

	private IDurationInteract_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDurationInteract 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDurationInteract_SetValue());
	}

	public static IDurationInteract Create(Aki.TDConfigMgr.Action.Fb.IDurationInteract? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDurationInteract
		{
			FbInstance = instance
		};
	}

	public static IDurationInteract CreateFromSetValue(IDurationInteract_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDurationInteract
		{
			PocoInterface = value
		};
	}

	public IDurationInteract_SetValue ToSetValue()
	{
		return new IDurationInteract_SetValue
		{
			Duration = Duration
		};
	}
}
