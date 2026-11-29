using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICustomAlertValueChangeSpeed : IAlertValueSpeedChangeType
{
	protected new Aki.TDConfigMgr.Action.Fb.ICustomAlertValueChangeSpeed? FbInstance;

	protected new ICustomAlertValueChangeSpeed_SetValue? PocoInterface;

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

	public virtual float CustomValue
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CustomValue;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.CustomValue;
		}
		set
		{
			GetOrCreatePoco().CustomValue = value;
		}
	}

	private ICustomAlertValueChangeSpeed_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICustomAlertValueChangeSpeed 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICustomAlertValueChangeSpeed_SetValue());
	}

	public static ICustomAlertValueChangeSpeed Create(Aki.TDConfigMgr.Action.Fb.ICustomAlertValueChangeSpeed? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICustomAlertValueChangeSpeed
		{
			FbInstance = instance
		};
	}

	public static ICustomAlertValueChangeSpeed CreateFromSetValue(ICustomAlertValueChangeSpeed_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICustomAlertValueChangeSpeed
		{
			PocoInterface = value
		};
	}

	public new ICustomAlertValueChangeSpeed_SetValue ToSetValue()
	{
		return new ICustomAlertValueChangeSpeed_SetValue
		{
			Type = Type,
			CustomValue = CustomValue
		};
	}
}
