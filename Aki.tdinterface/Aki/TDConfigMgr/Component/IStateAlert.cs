using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IStateAlert
{
	protected Aki.TDConfigMgr.Component.Fb.IStateAlert? FbInstance;

	protected IStateAlert_SetValue? PocoInterface;

	public virtual string State
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.State;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.State;
		}
		set
		{
			GetOrCreatePoco().State = value;
		}
	}

	public virtual int Alert
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Alert;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Alert;
		}
		set
		{
			GetOrCreatePoco().Alert = value;
		}
	}

	private IStateAlert_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IStateAlert 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IStateAlert_SetValue());
	}

	public static IStateAlert Create(Aki.TDConfigMgr.Component.Fb.IStateAlert? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IStateAlert
		{
			FbInstance = instance
		};
	}

	public static IStateAlert CreateFromSetValue(IStateAlert_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IStateAlert
		{
			PocoInterface = value
		};
	}

	public IStateAlert_SetValue ToSetValue()
	{
		return new IStateAlert_SetValue
		{
			State = State,
			Alert = Alert
		};
	}
}
