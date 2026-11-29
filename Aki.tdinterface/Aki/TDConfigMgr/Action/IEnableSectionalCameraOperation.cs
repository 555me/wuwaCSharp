using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IEnableSectionalCameraOperationConverter))]
public class IEnableSectionalCameraOperation : ICameraOperationType
{
	protected new Aki.TDConfigMgr.Action.Fb.IEnableSectionalCameraOperation? FbInstance;

	protected new IEnableSectionalCameraOperation_SetValue? PocoInterface;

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

	public virtual bool? EnableRotate
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EnableRotate;
			}
			return PocoInterface?.EnableRotate;
		}
		set
		{
			GetOrCreatePoco().EnableRotate = value;
		}
	}

	public virtual bool? EnableZoom
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EnableZoom;
			}
			return PocoInterface?.EnableZoom;
		}
		set
		{
			GetOrCreatePoco().EnableZoom = value;
		}
	}

	private IEnableSectionalCameraOperation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEnableSectionalCameraOperation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEnableSectionalCameraOperation_SetValue());
	}

	public static IEnableSectionalCameraOperation Create(Aki.TDConfigMgr.Action.Fb.IEnableSectionalCameraOperation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEnableSectionalCameraOperation
		{
			FbInstance = instance
		};
	}

	public static IEnableSectionalCameraOperation CreateFromSetValue(IEnableSectionalCameraOperation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEnableSectionalCameraOperation
		{
			PocoInterface = value
		};
	}

	public new IEnableSectionalCameraOperation_SetValue ToSetValue()
	{
		return new IEnableSectionalCameraOperation_SetValue
		{
			Type = Type,
			EnableRotate = EnableRotate,
			EnableZoom = EnableZoom
		};
	}
}
