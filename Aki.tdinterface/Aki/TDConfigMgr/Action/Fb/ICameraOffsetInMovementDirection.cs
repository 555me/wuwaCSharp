using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICameraOffsetInMovementDirection
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICameraOffsetInMovementDirection Instance;

	private IBaseCurve? _OffsetCurveCache;

	private bool _OffsetCurveInited;

	public virtual float MinInterpolationSpeed => Instance.MinInterpolationSpeed;

	public virtual float MaxInterpolationSpeed => Instance.MaxInterpolationSpeed;

	public virtual float OffsetDistance1 => Instance.OffsetDistance1;

	public virtual float OffsetDistance2 => Instance.OffsetDistance2;

	public virtual IBaseCurve? OffsetCurve
	{
		get
		{
			if (_OffsetCurveInited)
			{
				return _OffsetCurveCache;
			}
			_OffsetCurveInited = true;
			_OffsetCurveCache = IBaseCurve.Create(Instance.OffsetCurve);
			return _OffsetCurveCache;
		}
	}

	public virtual int? CenteringWaitTime
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.CenteringWaitTime;
		}
	}

	public virtual int? StartupWaitTime
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.StartupWaitTime;
		}
	}

	public static ICameraOffsetInMovementDirection Create(Aki.UniverseEditor.Interface.Fbs.Action.ICameraOffsetInMovementDirection? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICameraOffsetInMovementDirection
		{
			Instance = instance.Value
		};
	}
}
