using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVehicleNewSplineStopTarget : INewSplineStopTarget
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVehicleNewSplineStopTarget Instance;

	private Aki.TDConfigMgr.Action.ITargetVehicle _TargetVehicleCache;

	private bool _TargetVehicleInited;

	public override ENewSplineMoveTargetType Type => (ENewSplineMoveTargetType)Instance.Type;

	public virtual Aki.TDConfigMgr.Action.ITargetVehicle TargetVehicle
	{
		get
		{
			if (_TargetVehicleInited)
			{
				return _TargetVehicleCache;
			}
			_TargetVehicleInited = true;
			_TargetVehicleCache = ActionReadHelper.ReadIVehicleNewSplineStopTarget_TargetVehicle(Instance);
			return _TargetVehicleCache;
		}
	}

	public static IVehicleNewSplineStopTarget Create(Aki.UniverseEditor.Interface.Fbs.Action.IVehicleNewSplineStopTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVehicleNewSplineStopTarget
		{
			Instance = instance.Value
		};
	}
}
