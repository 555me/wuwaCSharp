using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IIntervalSplineSpawn : IPathDrivenActorSpawnBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IIntervalSplineSpawn? FbInstance;

	protected new IIntervalSplineSpawn_SetValue? PocoInterface;

	private IPathDrivenActorSplineMove _MoveModeCache;

	private bool _MoveModeInited;

	private IPathDrivenActorInitialSpawnConfig _InitialSpawnConfigCache;

	private bool _InitialSpawnConfigInited;

	private IIntervalSplineSpawnAllActorAudio _AudioConfigCache;

	private bool _AudioConfigInited;

	public override EPathDrivenActorSpawnType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPathDrivenActorSpawnType.IntervalSplineSpawn;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string ActorBlueprintPath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ActorBlueprintPath;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.ActorBlueprintPath;
		}
		set
		{
			GetOrCreatePoco().ActorBlueprintPath = value;
		}
	}

	public virtual IPathDrivenActorSplineMove MoveMode
	{
		get
		{
			if (_MoveModeInited)
			{
				return _MoveModeCache;
			}
			_MoveModeInited = true;
			if (FbInstance != null)
			{
				_MoveModeCache = IPathDrivenActorSplineMove.Create(FbInstance.MoveMode);
			}
			else
			{
				_MoveModeCache = PocoInterface?.MoveMode;
			}
			return _MoveModeCache;
		}
		set
		{
			GetOrCreatePoco().MoveMode = value;
			_MoveModeInited = false;
		}
	}

	public virtual float SpawnInterval
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SpawnInterval;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.SpawnInterval;
		}
		set
		{
			GetOrCreatePoco().SpawnInterval = value;
		}
	}

	public virtual int? MaxActiveCount
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxActiveCount;
			}
			return PocoInterface?.MaxActiveCount;
		}
		set
		{
			GetOrCreatePoco().MaxActiveCount = value;
		}
	}

	public virtual float? MaxSpawnInterval
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxSpawnInterval;
			}
			return PocoInterface?.MaxSpawnInterval;
		}
		set
		{
			GetOrCreatePoco().MaxSpawnInterval = value;
		}
	}

	public virtual IPathDrivenActorInitialSpawnConfig? InitialSpawnConfig
	{
		get
		{
			if (_InitialSpawnConfigInited)
			{
				return _InitialSpawnConfigCache;
			}
			_InitialSpawnConfigInited = true;
			if (FbInstance != null)
			{
				_InitialSpawnConfigCache = IPathDrivenActorInitialSpawnConfig.Create(FbInstance.InitialSpawnConfig);
			}
			else
			{
				_InitialSpawnConfigCache = PocoInterface?.InitialSpawnConfig;
			}
			return _InitialSpawnConfigCache;
		}
		set
		{
			GetOrCreatePoco().InitialSpawnConfig = value;
			_InitialSpawnConfigInited = false;
		}
	}

	public virtual IIntervalSplineSpawnAllActorAudio? AudioConfig
	{
		get
		{
			if (_AudioConfigInited)
			{
				return _AudioConfigCache;
			}
			_AudioConfigInited = true;
			if (FbInstance != null)
			{
				_AudioConfigCache = IIntervalSplineSpawnAllActorAudio.Create(FbInstance.AudioConfig);
			}
			else
			{
				_AudioConfigCache = PocoInterface?.AudioConfig;
			}
			return _AudioConfigCache;
		}
		set
		{
			GetOrCreatePoco().AudioConfig = value;
			_AudioConfigInited = false;
		}
	}

	private IIntervalSplineSpawn_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IIntervalSplineSpawn 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IIntervalSplineSpawn_SetValue());
	}

	public static IIntervalSplineSpawn Create(Aki.TDConfigMgr.Component.Fb.IIntervalSplineSpawn? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IIntervalSplineSpawn
		{
			FbInstance = instance
		};
	}

	public static IIntervalSplineSpawn CreateFromSetValue(IIntervalSplineSpawn_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IIntervalSplineSpawn
		{
			PocoInterface = value
		};
	}

	public new IIntervalSplineSpawn_SetValue ToSetValue()
	{
		return new IIntervalSplineSpawn_SetValue
		{
			Type = Type,
			ActorBlueprintPath = ActorBlueprintPath,
			MoveMode = MoveMode,
			SpawnInterval = SpawnInterval,
			MaxActiveCount = MaxActiveCount,
			MaxSpawnInterval = MaxSpawnInterval,
			InitialSpawnConfig = InitialSpawnConfig,
			AudioConfig = AudioConfig
		};
	}
}
