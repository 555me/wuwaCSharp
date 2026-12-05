using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMovablePlatformVehicleFeature : IVehicleFeature
{
	protected new Aki.TDConfigMgr.Component.Fb.IMovablePlatformVehicleFeature? FbInstance;

	protected new IMovablePlatformVehicleFeature_SetValue? PocoInterface;

	public override EVehicleFeatureFlag Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return (EVehicleFeatureFlag)0;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<int> PlayerAttachTags
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PlayerAttachTags;
			}
			return PocoInterface?.PlayerAttachTags;
		}
		set
		{
			GetOrCreatePoco().PlayerAttachTags = value;
		}
	}

	public virtual int SafePointId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SafePointId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SafePointId;
		}
		set
		{
			GetOrCreatePoco().SafePointId = value;
		}
	}

	private IMovablePlatformVehicleFeature_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMovablePlatformVehicleFeature 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMovablePlatformVehicleFeature_SetValue());
	}

	public static IMovablePlatformVehicleFeature Create(Aki.TDConfigMgr.Component.Fb.IMovablePlatformVehicleFeature? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMovablePlatformVehicleFeature
		{
			FbInstance = instance
		};
	}

	public static IMovablePlatformVehicleFeature CreateFromSetValue(IMovablePlatformVehicleFeature_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMovablePlatformVehicleFeature
		{
			PocoInterface = value
		};
	}

	public new IMovablePlatformVehicleFeature_SetValue ToSetValue()
	{
		return new IMovablePlatformVehicleFeature_SetValue
		{
			Type = Type,
			PlayerAttachTags = PlayerAttachTags,
			SafePointId = SafePointId
		};
	}
}
