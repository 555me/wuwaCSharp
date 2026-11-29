using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IEnableCameraOperationConverter))]
public class IEnableCameraOperation : ICameraOperationType
{
	protected new Aki.TDConfigMgr.Action.Fb.IEnableCameraOperation? FbInstance;

	protected new IEnableCameraOperation_SetValue? PocoInterface;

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

	private IEnableCameraOperation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEnableCameraOperation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEnableCameraOperation_SetValue());
	}

	public static IEnableCameraOperation Create(Aki.TDConfigMgr.Action.Fb.IEnableCameraOperation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEnableCameraOperation
		{
			FbInstance = instance
		};
	}

	public static IEnableCameraOperation CreateFromSetValue(IEnableCameraOperation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEnableCameraOperation
		{
			PocoInterface = value
		};
	}

	public new IEnableCameraOperation_SetValue ToSetValue()
	{
		return new IEnableCameraOperation_SetValue
		{
			Type = Type
		};
	}
}
