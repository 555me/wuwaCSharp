using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IProjectileMotion : IThrowMotion
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IProjectileMotion Instance;

	private ISpeedCurveMotion? _MatchSpeedCurveCache;

	private bool _MatchSpeedCurveInited;

	public override EThrowMotion Type => (EThrowMotion)Instance.Type;

	public virtual float Velocity => Instance.Velocity;

	public virtual float AngularVelocity => Instance.AngularVelocity;

	public virtual string? CameraShake => Instance.CameraShake;

	public virtual ISpeedCurveMotion? MatchSpeedCurve
	{
		get
		{
			if (_MatchSpeedCurveInited)
			{
				return _MatchSpeedCurveCache;
			}
			_MatchSpeedCurveInited = true;
			_MatchSpeedCurveCache = ISpeedCurveMotion.Create(Instance.MatchSpeedCurve);
			return _MatchSpeedCurveCache;
		}
	}

	public static IProjectileMotion Create(Aki.UniverseEditor.Interface.Fbs.Component.IProjectileMotion? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IProjectileMotion
		{
			Instance = instance.Value
		};
	}
}
