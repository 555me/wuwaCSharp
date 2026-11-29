using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICaptureStrategicPoint : IProgressBarControl
{
	protected new Aki.TDConfigMgr.Component.Fb.ICaptureStrategicPoint? FbInstance;

	protected new ICaptureStrategicPoint_SetValue? PocoInterface;

	private IStaticEntitiyMatch _EnemyEntitiyMatchCache;

	private bool _EnemyEntitiyMatchInited;

	public override EProgressBarControlType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EProgressBarControlType.CaptureStrategicPoint;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override int MaxValue
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxValue;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MaxValue;
		}
		set
		{
			GetOrCreatePoco().MaxValue = value;
		}
	}

	public override int InitValue
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InitValue;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.InitValue;
		}
		set
		{
			GetOrCreatePoco().InitValue = value;
		}
	}

	public override int? ProgressPerformanceAttribute
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ProgressPerformanceAttribute;
			}
			return PocoInterface?.ProgressPerformanceAttribute;
		}
		set
		{
			GetOrCreatePoco().ProgressPerformanceAttribute = value;
		}
	}

	public virtual int IncreaseSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IncreaseSpeed;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.IncreaseSpeed;
		}
		set
		{
			GetOrCreatePoco().IncreaseSpeed = value;
		}
	}

	public virtual int DecreaseSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DecreaseSpeed;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.DecreaseSpeed;
		}
		set
		{
			GetOrCreatePoco().DecreaseSpeed = value;
		}
	}

	public virtual int? UnoccupiedDecreaseSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UnoccupiedDecreaseSpeed;
			}
			return PocoInterface?.UnoccupiedDecreaseSpeed;
		}
		set
		{
			GetOrCreatePoco().UnoccupiedDecreaseSpeed = value;
		}
	}

	public virtual IStaticEntitiyMatch EnemyEntitiyMatch
	{
		get
		{
			if (_EnemyEntitiyMatchInited)
			{
				return _EnemyEntitiyMatchCache;
			}
			_EnemyEntitiyMatchInited = true;
			if (FbInstance != null)
			{
				_EnemyEntitiyMatchCache = IStaticEntitiyMatch.Create(FbInstance.EnemyEntitiyMatch);
			}
			else
			{
				_EnemyEntitiyMatchCache = PocoInterface?.EnemyEntitiyMatch;
			}
			return _EnemyEntitiyMatchCache;
		}
		set
		{
			GetOrCreatePoco().EnemyEntitiyMatch = value;
			_EnemyEntitiyMatchInited = false;
		}
	}

	public virtual ECaptureStateType? CaptureType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CaptureType;
			}
			return PocoInterface?.CaptureType;
		}
		set
		{
			GetOrCreatePoco().CaptureType = value;
		}
	}

	private ICaptureStrategicPoint_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICaptureStrategicPoint 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICaptureStrategicPoint_SetValue());
	}

	public static ICaptureStrategicPoint Create(Aki.TDConfigMgr.Component.Fb.ICaptureStrategicPoint? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICaptureStrategicPoint
		{
			FbInstance = instance
		};
	}

	public static ICaptureStrategicPoint CreateFromSetValue(ICaptureStrategicPoint_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICaptureStrategicPoint
		{
			PocoInterface = value
		};
	}

	public new ICaptureStrategicPoint_SetValue ToSetValue()
	{
		return new ICaptureStrategicPoint_SetValue
		{
			Type = Type,
			MaxValue = MaxValue,
			InitValue = InitValue,
			ProgressPerformanceAttribute = ProgressPerformanceAttribute,
			IncreaseSpeed = IncreaseSpeed,
			DecreaseSpeed = DecreaseSpeed,
			UnoccupiedDecreaseSpeed = UnoccupiedDecreaseSpeed,
			EnemyEntitiyMatch = EnemyEntitiyMatch,
			CaptureType = CaptureType
		};
	}
}
