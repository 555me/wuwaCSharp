using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISharingVehicleFeature : IVehicleFeature
{
	protected new Aki.TDConfigMgr.Component.Fb.ISharingVehicleFeature? FbInstance;

	protected new ISharingVehicleFeature_SetValue? PocoInterface;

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

	public virtual EAffectionDegreeSourceType? AffectionDegreeSourceType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AffectionDegreeSourceType;
			}
			return PocoInterface?.AffectionDegreeSourceType;
		}
		set
		{
			GetOrCreatePoco().AffectionDegreeSourceType = value;
		}
	}

	private ISharingVehicleFeature_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISharingVehicleFeature 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISharingVehicleFeature_SetValue());
	}

	public static ISharingVehicleFeature Create(Aki.TDConfigMgr.Component.Fb.ISharingVehicleFeature? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISharingVehicleFeature
		{
			FbInstance = instance
		};
	}

	public static ISharingVehicleFeature CreateFromSetValue(ISharingVehicleFeature_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISharingVehicleFeature
		{
			PocoInterface = value
		};
	}

	public new ISharingVehicleFeature_SetValue ToSetValue()
	{
		return new ISharingVehicleFeature_SetValue
		{
			Type = Type,
			AffectionDegreeSourceType = AffectionDegreeSourceType
		};
	}
}
