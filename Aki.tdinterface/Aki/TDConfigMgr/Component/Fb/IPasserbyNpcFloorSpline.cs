using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPasserbyNpcFloorSpline
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcFloorSpline Instance;

	private IPasserbyNpcMoveState? _MoveStateCache;

	private bool _MoveStateInited;

	public virtual int SplineEntityId => Instance.SplineEntityId;

	public virtual int Floor => Instance.Floor;

	public virtual IPasserbyNpcMoveState? MoveState
	{
		get
		{
			if (_MoveStateInited)
			{
				return _MoveStateCache;
			}
			_MoveStateInited = true;
			_MoveStateCache = IPasserbyNpcMoveState.Create(Instance.MoveState);
			return _MoveStateCache;
		}
	}

	public static IPasserbyNpcFloorSpline Create(Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcFloorSpline? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPasserbyNpcFloorSpline
		{
			Instance = instance.Value
		};
	}
}
