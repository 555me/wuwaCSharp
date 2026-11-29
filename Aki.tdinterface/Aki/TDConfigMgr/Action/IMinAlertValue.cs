using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMinAlertValue : ISetAlertValueType
{
	protected new Aki.TDConfigMgr.Action.Fb.IMinAlertValue? FbInstance;

	protected new IMinAlertValue_SetValue? PocoInterface;

	public override EValueChangeType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EValueChangeType.AddOrSub;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IMinAlertValue_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMinAlertValue 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMinAlertValue_SetValue());
	}

	public static IMinAlertValue Create(Aki.TDConfigMgr.Action.Fb.IMinAlertValue? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMinAlertValue
		{
			FbInstance = instance
		};
	}

	public static IMinAlertValue CreateFromSetValue(IMinAlertValue_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMinAlertValue
		{
			PocoInterface = value
		};
	}

	public new IMinAlertValue_SetValue ToSetValue()
	{
		return new IMinAlertValue_SetValue
		{
			Type = Type
		};
	}
}
