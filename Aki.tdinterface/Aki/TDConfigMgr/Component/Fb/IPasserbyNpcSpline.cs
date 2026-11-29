using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPasserbyNpcSpline
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcSpline Instance;

	private IPasserbyNpcMoveState? _MoveStateCache;

	private bool _MoveStateInited;

	public virtual int SplineEntityId => Instance.SplineEntityId;

	public virtual int SpawnWeight => Instance.SpawnWeight;

	public virtual bool? IsLoop
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsLoop;
		}
	}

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

	public virtual bool? IsIkEnabled
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.IsIkEnabled;
		}
	}

	public static IPasserbyNpcSpline Create(Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcSpline? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPasserbyNpcSpline
		{
			Instance = instance.Value
		};
	}
}
