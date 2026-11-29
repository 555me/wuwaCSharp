using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IAddOrSubAlertValue : ISetAlertValueType
{
	protected new Aki.TDConfigMgr.Action.Fb.IAddOrSubAlertValue? FbInstance;

	protected new IAddOrSubAlertValue_SetValue? PocoInterface;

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

	private IAddOrSubAlertValue_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAddOrSubAlertValue 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAddOrSubAlertValue_SetValue());
	}

	public static IAddOrSubAlertValue Create(Aki.TDConfigMgr.Action.Fb.IAddOrSubAlertValue? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAddOrSubAlertValue
		{
			FbInstance = instance
		};
	}

	public static IAddOrSubAlertValue CreateFromSetValue(IAddOrSubAlertValue_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAddOrSubAlertValue
		{
			PocoInterface = value
		};
	}

	public new IAddOrSubAlertValue_SetValue ToSetValue()
	{
		return new IAddOrSubAlertValue_SetValue
		{
			Type = Type,
			DeltaValue = DeltaValue
		};
	}
}
