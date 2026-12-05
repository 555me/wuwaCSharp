using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMaxAlertValue : ISetAlertValueType
{
	protected new Aki.TDConfigMgr.Action.Fb.IMaxAlertValue? FbInstance;

	protected new IMaxAlertValue_SetValue? PocoInterface;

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

	private IMaxAlertValue_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMaxAlertValue 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMaxAlertValue_SetValue());
	}

	public static IMaxAlertValue Create(Aki.TDConfigMgr.Action.Fb.IMaxAlertValue? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMaxAlertValue
		{
			FbInstance = instance
		};
	}

	public static IMaxAlertValue CreateFromSetValue(IMaxAlertValue_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMaxAlertValue
		{
			PocoInterface = value
		};
	}

	public new IMaxAlertValue_SetValue ToSetValue()
	{
		return new IMaxAlertValue_SetValue
		{
			Type = Type
		};
	}
}
