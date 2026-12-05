using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVehicleNewSplineMoveTarget : INewSplineMoveTarget
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVehicleNewSplineMoveTarget Instance;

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
			_TargetVehicleCache = ActionReadHelper.ReadIVehicleNewSplineMoveTarget_TargetVehicle(Instance);
			return _TargetVehicleCache;
		}
	}

	public virtual bool? IsLookDir
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsLookDir;
		}
	}

	public static IVehicleNewSplineMoveTarget Create(Aki.UniverseEditor.Interface.Fbs.Action.IVehicleNewSplineMoveTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVehicleNewSplineMoveTarget
		{
			Instance = instance.Value
		};
	}
}
