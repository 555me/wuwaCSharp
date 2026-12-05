using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IDisableCameraOperationConverter))]
public class IDisableCameraOperation : ICameraOperationType
{
	protected new Aki.TDConfigMgr.Action.Fb.IDisableCameraOperation? FbInstance;

	protected new IDisableCameraOperation_SetValue? PocoInterface;

	public override ECameraOperationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECameraOperationType.Enable;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IDisableCameraOperation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDisableCameraOperation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDisableCameraOperation_SetValue());
	}

	public static IDisableCameraOperation Create(Aki.TDConfigMgr.Action.Fb.IDisableCameraOperation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDisableCameraOperation
		{
			FbInstance = instance
		};
	}

	public static IDisableCameraOperation CreateFromSetValue(IDisableCameraOperation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDisableCameraOperation
		{
			PocoInterface = value
		};
	}

	public new IDisableCameraOperation_SetValue ToSetValue()
	{
		return new IDisableCameraOperation_SetValue
		{
			Type = Type
		};
	}
}
