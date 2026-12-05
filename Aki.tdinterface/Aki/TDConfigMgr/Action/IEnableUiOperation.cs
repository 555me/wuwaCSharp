using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IEnableUiOperationConverter))]
public class IEnableUiOperation : IUiOperationType
{
	protected new Aki.TDConfigMgr.Action.Fb.IEnableUiOperation? FbInstance;

	protected new IEnableUiOperation_SetValue? PocoInterface;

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

	private IEnableUiOperation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEnableUiOperation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEnableUiOperation_SetValue());
	}

	public static IEnableUiOperation Create(Aki.TDConfigMgr.Action.Fb.IEnableUiOperation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEnableUiOperation
		{
			FbInstance = instance
		};
	}

	public static IEnableUiOperation CreateFromSetValue(IEnableUiOperation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEnableUiOperation
		{
			PocoInterface = value
		};
	}

	public new IEnableUiOperation_SetValue ToSetValue()
	{
		return new IEnableUiOperation_SetValue
		{
			Type = Type
		};
	}
}
