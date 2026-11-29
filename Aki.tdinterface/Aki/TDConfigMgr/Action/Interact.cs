using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class Interact : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.Interact? FbInstance;

	protected Interact_SetValue? PocoInterface;

	public virtual int Who
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Who;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Who;
		}
		set
		{
			GetOrCreatePoco().Who = value;
		}
	}

	public virtual string Param
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Param;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Param;
		}
		set
		{
			GetOrCreatePoco().Param = value;
		}
	}

	private Interact_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("Interact 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new Interact_SetValue());
	}

	public static Interact Create(Aki.TDConfigMgr.Action.Fb.Interact? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new Interact
		{
			FbInstance = instance
		};
	}

	public static Interact CreateFromSetValue(Interact_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new Interact
		{
			PocoInterface = value
		};
	}

	public Interact_SetValue ToSetValue()
	{
		return new Interact_SetValue
		{
			Who = Who,
			Param = Param
		};
	}
}
