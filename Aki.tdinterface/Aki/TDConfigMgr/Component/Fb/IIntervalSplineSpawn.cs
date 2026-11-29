using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IIntervalSplineSpawn : IPathDrivenActorSpawnBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IIntervalSplineSpawn Instance;

	private IPathDrivenActorSplineMove? _MoveModeCache;

	private bool _MoveModeInited;

	private IPathDrivenActorInitialSpawnConfig? _InitialSpawnConfigCache;

	private bool _InitialSpawnConfigInited;

	private IIntervalSplineSpawnAllActorAudio? _AudioConfigCache;

	private bool _AudioConfigInited;

	public override EPathDrivenActorSpawnType Type => (EPathDrivenActorSpawnType)Instance.Type;

	public virtual string ActorBlueprintPath => Instance.ActorBlueprintPath;

	public virtual IPathDrivenActorSplineMove MoveMode
	{
		get
		{
			if (_MoveModeInited)
			{
				return _MoveModeCache;
			}
			_MoveModeInited = true;
			_MoveModeCache = IPathDrivenActorSplineMove.Create(Instance.MoveMode);
			return _MoveModeCache;
		}
	}

	public virtual float SpawnInterval => Instance.SpawnInterval;

	public virtual int? MaxActiveCount
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.MaxActiveCount;
		}
	}

	public virtual float? MaxSpawnInterval
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.MaxSpawnInterval;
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
			_InitialSpawnConfigCache = IPathDrivenActorInitialSpawnConfig.Create(Instance.InitialSpawnConfig);
			return _InitialSpawnConfigCache;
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
			_AudioConfigCache = IIntervalSplineSpawnAllActorAudio.Create(Instance.AudioConfig);
			return _AudioConfigCache;
		}
	}

	public static IIntervalSplineSpawn Create(Aki.UniverseEditor.Interface.Fbs.Component.IIntervalSplineSpawn? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IIntervalSplineSpawn
		{
			Instance = instance.Value
		};
	}
}
