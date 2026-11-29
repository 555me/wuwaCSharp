using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IDisableUiOperationConverter))]
public class IDisableUiOperation : IUiOperationType
{
	protected new Aki.TDConfigMgr.Action.Fb.IDisableUiOperation? FbInstance;

	protected new IDisableUiOperation_SetValue? PocoInterface;

	public override EUiOperationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EUiOperationType.Enable;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IDisableUiOperation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDisableUiOperation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDisableUiOperation_SetValue());
	}

	public static IDisableUiOperation Create(Aki.TDConfigMgr.Action.Fb.IDisableUiOperation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDisableUiOperation
		{
			FbInstance = instance
		};
	}

	public static IDisableUiOperation CreateFromSetValue(IDisableUiOperation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDisableUiOperation
		{
			PocoInterface = value
		};
	}

	public new IDisableUiOperation_SetValue ToSetValue()
	{
		return new IDisableUiOperation_SetValue
		{
			Type = Type
		};
	}
}
