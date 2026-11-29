using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICaptureStrategicPoint : IProgressBarControl
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICaptureStrategicPoint Instance;

	private IStaticEntitiyMatch? _EnemyEntitiyMatchCache;

	private bool _EnemyEntitiyMatchInited;

	public override EProgressBarControlType Type => (EProgressBarControlType)Instance.Type;

	public override int MaxValue => Instance.MaxValue;

	public override int InitValue => Instance.InitValue;

	public override int? ProgressPerformanceAttribute
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.ProgressPerformanceAttribute;
		}
	}

	public virtual int IncreaseSpeed => Instance.IncreaseSpeed;

	public virtual int DecreaseSpeed => Instance.DecreaseSpeed;

	public virtual int? UnoccupiedDecreaseSpeed
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.UnoccupiedDecreaseSpeed;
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
			_EnemyEntitiyMatchCache = IStaticEntitiyMatch.Create(Instance.EnemyEntitiyMatch);
			return _EnemyEntitiyMatchCache;
		}
	}

	public virtual ECaptureStateType? CaptureType
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return (ECaptureStateType)Instance.CaptureType;
		}
	}

	public static ICaptureStrategicPoint Create(Aki.UniverseEditor.Interface.Fbs.Component.ICaptureStrategicPoint? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICaptureStrategicPoint
		{
			Instance = instance.Value
		};
	}
}
