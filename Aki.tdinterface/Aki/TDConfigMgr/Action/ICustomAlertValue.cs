using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICustomAlertValue : ISetAlertValueType
{
	protected new Aki.TDConfigMgr.Action.Fb.ICustomAlertValue? FbInstance;

	protected new ICustomAlertValue_SetValue? PocoInterface;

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

	private ICustomAlertValue_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICustomAlertValue 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICustomAlertValue_SetValue());
	}

	public static ICustomAlertValue Create(Aki.TDConfigMgr.Action.Fb.ICustomAlertValue? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICustomAlertValue
		{
			FbInstance = instance
		};
	}

	public static ICustomAlertValue CreateFromSetValue(ICustomAlertValue_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICustomAlertValue
		{
			PocoInterface = value
		};
	}

	public new ICustomAlertValue_SetValue ToSetValue()
	{
		return new ICustomAlertValue_SetValue
		{
			Type = Type,
			CustomValue = CustomValue
		};
	}
}
