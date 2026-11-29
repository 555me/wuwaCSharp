using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IAddOrSubAlertValueChangeSpeed : IAlertValueSpeedChangeType
{
	protected new Aki.TDConfigMgr.Action.Fb.IAddOrSubAlertValueChangeSpeed? FbInstance;

	protected new IAddOrSubAlertValueChangeSpeed_SetValue? PocoInterface;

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

	public virtual float DeltaValue
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DeltaValue;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.DeltaValue;
		}
		set
		{
			GetOrCreatePoco().DeltaValue = value;
		}
	}

	private IAddOrSubAlertValueChangeSpeed_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAddOrSubAlertValueChangeSpeed 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAddOrSubAlertValueChangeSpeed_SetValue());
	}

	public static IAddOrSubAlertValueChangeSpeed Create(Aki.TDConfigMgr.Action.Fb.IAddOrSubAlertValueChangeSpeed? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAddOrSubAlertValueChangeSpeed
		{
			FbInstance = instance
		};
	}

	public static IAddOrSubAlertValueChangeSpeed CreateFromSetValue(IAddOrSubAlertValueChangeSpeed_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAddOrSubAlertValueChangeSpeed
		{
			PocoInterface = value
		};
	}

	public new IAddOrSubAlertValueChangeSpeed_SetValue ToSetValue()
	{
		return new IAddOrSubAlertValueChangeSpeed_SetValue
		{
			Type = Type,
			DeltaValue = DeltaValue
		};
	}
}
