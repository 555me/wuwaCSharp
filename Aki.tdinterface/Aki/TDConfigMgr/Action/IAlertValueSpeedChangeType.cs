using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IAlertValueSpeedChangeType
{
	protected Aki.TDConfigMgr.Action.Fb.IAlertValueSpeedChangeType? FbInstance;

	protected IAlertValueSpeedChangeType_SetValue? PocoInterface;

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

	private IAlertValueSpeedChangeType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAlertValueSpeedChangeType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAlertValueSpeedChangeType_SetValue());
	}

	public static IAlertValueSpeedChangeType Create(Aki.TDConfigMgr.Action.Fb.IAlertValueSpeedChangeType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAlertValueSpeedChangeType
		{
			FbInstance = instance
		};
	}

	public static IAlertValueSpeedChangeType CreateFromSetValue(IAlertValueSpeedChangeType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAlertValueSpeedChangeType
		{
			PocoInterface = value
		};
	}

	public IAlertValueSpeedChangeType_SetValue ToSetValue()
	{
		return new IAlertValueSpeedChangeType_SetValue
		{
			Type = Type
		};
	}
}
