using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICaptureStrategicPoint2 : IProgressBarControl
{
	protected new Aki.TDConfigMgr.Component.Fb.ICaptureStrategicPoint2? FbInstance;

	protected new ICaptureStrategicPoint2_SetValue? PocoInterface;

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

	public virtual float PlayerInMonsterOutCaptureSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PlayerInMonsterOutCaptureSpeed;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.PlayerInMonsterOutCaptureSpeed;
		}
		set
		{
			GetOrCreatePoco().PlayerInMonsterOutCaptureSpeed = value;
		}
	}

	public virtual float PlayerInMonsterInCaptureSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PlayerInMonsterInCaptureSpeed;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.PlayerInMonsterInCaptureSpeed;
		}
		set
		{
			GetOrCreatePoco().PlayerInMonsterInCaptureSpeed = value;
		}
	}

	public virtual float PlayerOutMonsterOutCaptureSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PlayerOutMonsterOutCaptureSpeed;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.PlayerOutMonsterOutCaptureSpeed;
		}
		set
		{
			GetOrCreatePoco().PlayerOutMonsterOutCaptureSpeed = value;
		}
	}

	public virtual float PlayerOutMonsterInCaptureSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PlayerOutMonsterInCaptureSpeed;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.PlayerOutMonsterInCaptureSpeed;
		}
		set
		{
			GetOrCreatePoco().PlayerOutMonsterInCaptureSpeed = value;
		}
	}

	private ICaptureStrategicPoint2_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICaptureStrategicPoint2 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICaptureStrategicPoint2_SetValue());
	}

	public static ICaptureStrategicPoint2 Create(Aki.TDConfigMgr.Component.Fb.ICaptureStrategicPoint2? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICaptureStrategicPoint2
		{
			FbInstance = instance
		};
	}

	public static ICaptureStrategicPoint2 CreateFromSetValue(ICaptureStrategicPoint2_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICaptureStrategicPoint2
		{
			PocoInterface = value
		};
	}

	public new ICaptureStrategicPoint2_SetValue ToSetValue()
	{
		return new ICaptureStrategicPoint2_SetValue
		{
			Type = Type,
			MaxValue = MaxValue,
			InitValue = InitValue,
			ProgressPerformanceAttribute = ProgressPerformanceAttribute,
			EnemyEntitiyMatch = EnemyEntitiyMatch,
			PlayerInMonsterOutCaptureSpeed = PlayerInMonsterOutCaptureSpeed,
			PlayerInMonsterInCaptureSpeed = PlayerInMonsterInCaptureSpeed,
			PlayerOutMonsterOutCaptureSpeed = PlayerOutMonsterOutCaptureSpeed,
			PlayerOutMonsterInCaptureSpeed = PlayerOutMonsterInCaptureSpeed
		};
	}
}
