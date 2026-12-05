using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IWaySplineStartPoint : IWaySplinePointType
{
	protected new Aki.TDConfigMgr.Component.Fb.IWaySplineStartPoint? FbInstance;

	protected new IWaySplineStartPoint_SetValue? PocoInterface;

	private IVehicleGenerationConfig _GenerationConfigCache;

	private bool _GenerationConfigInited;

	public override EWaySplinePointType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EWaySplinePointType.Common;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual IVehicleGenerationConfig? GenerationConfig
	{
		get
		{
			if (_GenerationConfigInited)
			{
				return _GenerationConfigCache;
			}
			_GenerationConfigInited = true;
			if (FbInstance != null)
			{
				_GenerationConfigCache = IVehicleGenerationConfig.Create(FbInstance.GenerationConfig);
			}
			else
			{
				_GenerationConfigCache = PocoInterface?.GenerationConfig;
			}
			return _GenerationConfigCache;
		}
		set
		{
			GetOrCreatePoco().GenerationConfig = value;
			_GenerationConfigInited = false;
		}
	}

	private IWaySplineStartPoint_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWaySplineStartPoint 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWaySplineStartPoint_SetValue());
	}

	public static IWaySplineStartPoint Create(Aki.TDConfigMgr.Component.Fb.IWaySplineStartPoint? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWaySplineStartPoint
		{
			FbInstance = instance
		};
	}

	public static IWaySplineStartPoint CreateFromSetValue(IWaySplineStartPoint_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWaySplineStartPoint
		{
			PocoInterface = value
		};
	}

	public new IWaySplineStartPoint_SetValue ToSetValue()
	{
		return new IWaySplineStartPoint_SetValue
		{
			Type = Type,
			GenerationConfig = GenerationConfig
		};
	}
}
