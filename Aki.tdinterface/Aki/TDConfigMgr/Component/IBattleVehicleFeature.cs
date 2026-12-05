using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IBattleVehicleFeature : IVehicleFeature
{
	protected new Aki.TDConfigMgr.Component.Fb.IBattleVehicleFeature? FbInstance;

	protected new IBattleVehicleFeature_SetValue? PocoInterface;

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

	private IBattleVehicleFeature_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBattleVehicleFeature 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBattleVehicleFeature_SetValue());
	}

	public static IBattleVehicleFeature Create(Aki.TDConfigMgr.Component.Fb.IBattleVehicleFeature? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBattleVehicleFeature
		{
			FbInstance = instance
		};
	}

	public static IBattleVehicleFeature CreateFromSetValue(IBattleVehicleFeature_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBattleVehicleFeature
		{
			PocoInterface = value
		};
	}

	public new IBattleVehicleFeature_SetValue ToSetValue()
	{
		return new IBattleVehicleFeature_SetValue
		{
			Type = Type
		};
	}
}
