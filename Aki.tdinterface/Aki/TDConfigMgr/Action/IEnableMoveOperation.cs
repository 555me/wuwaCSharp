using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IEnableMoveOperationConverter))]
public class IEnableMoveOperation : IMoveOperationType
{
	protected new Aki.TDConfigMgr.Action.Fb.IEnableMoveOperation? FbInstance;

	protected new IEnableMoveOperation_SetValue? PocoInterface;

	public override EMoveOperationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMoveOperationType.Enable;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IEnableMoveOperation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEnableMoveOperation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEnableMoveOperation_SetValue());
	}

	public static IEnableMoveOperation Create(Aki.TDConfigMgr.Action.Fb.IEnableMoveOperation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEnableMoveOperation
		{
			FbInstance = instance
		};
	}

	public static IEnableMoveOperation CreateFromSetValue(IEnableMoveOperation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEnableMoveOperation
		{
			PocoInterface = value
		};
	}

	public new IEnableMoveOperation_SetValue ToSetValue()
	{
		return new IEnableMoveOperation_SetValue
		{
			Type = Type
		};
	}
}
