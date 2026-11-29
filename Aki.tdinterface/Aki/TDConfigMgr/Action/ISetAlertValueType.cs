using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISetAlertValueType
{
	protected Aki.TDConfigMgr.Action.Fb.ISetAlertValueType? FbInstance;

	protected ISetAlertValueType_SetValue? PocoInterface;

	public virtual EValueChangeType Type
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

	private ISetAlertValueType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISetAlertValueType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISetAlertValueType_SetValue());
	}

	public static ISetAlertValueType Create(Aki.TDConfigMgr.Action.Fb.ISetAlertValueType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISetAlertValueType
		{
			FbInstance = instance
		};
	}

	public static ISetAlertValueType CreateFromSetValue(ISetAlertValueType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISetAlertValueType
		{
			PocoInterface = value
		};
	}

	public ISetAlertValueType_SetValue ToSetValue()
	{
		return new ISetAlertValueType_SetValue
		{
			Type = Type
		};
	}
}
