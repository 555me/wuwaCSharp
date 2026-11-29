using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICaptureStrategicPoint2 : IProgressBarControl
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICaptureStrategicPoint2 Instance;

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

	public virtual float PlayerInMonsterOutCaptureSpeed => Instance.PlayerInMonsterOutCaptureSpeed;

	public virtual float PlayerInMonsterInCaptureSpeed => Instance.PlayerInMonsterInCaptureSpeed;

	public virtual float PlayerOutMonsterOutCaptureSpeed => Instance.PlayerOutMonsterOutCaptureSpeed;

	public virtual float PlayerOutMonsterInCaptureSpeed => Instance.PlayerOutMonsterInCaptureSpeed;

	public static ICaptureStrategicPoint2 Create(Aki.UniverseEditor.Interface.Fbs.Component.ICaptureStrategicPoint2? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICaptureStrategicPoint2
		{
			Instance = instance.Value
		};
	}
}
