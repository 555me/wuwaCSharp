using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class AvgMoveRole : ActionParams
{
	private IAvgMoveRole Instance;

	private IEaseData? _EaseCurveCache;

	private bool _EaseCurveInited;

	public virtual int RoleId => Instance.RoleId;

	public virtual EAvgRoleAnimationType AnimationType => (EAvgRoleAnimationType)Instance.AnimationType;

	public virtual bool? IsAnimationLoop
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsAnimationLoop;
		}
	}

	public virtual EAvgRolePosition TargetPosition => (EAvgRolePosition)Instance.TargetPosition;

	public virtual IEaseData EaseCurve
	{
		get
		{
			if (_EaseCurveInited)
			{
				return _EaseCurveCache;
			}
			_EaseCurveInited = true;
			_EaseCurveCache = IEaseData.Create(Instance.EaseCurve);
			return _EaseCurveCache;
		}
	}

	public static AvgMoveRole Create(IAvgMoveRole? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new AvgMoveRole
		{
			Instance = instance.Value
		};
	}
}
