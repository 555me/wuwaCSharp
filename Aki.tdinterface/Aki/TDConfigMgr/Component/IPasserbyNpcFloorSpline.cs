using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPasserbyNpcFloorSpline
{
	protected Aki.TDConfigMgr.Component.Fb.IPasserbyNpcFloorSpline? FbInstance;

	protected IPasserbyNpcFloorSpline_SetValue? PocoInterface;

	private IPasserbyNpcMoveState _MoveStateCache;

	private bool _MoveStateInited;

	public virtual int SplineEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SplineEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SplineEntityId;
		}
		set
		{
			GetOrCreatePoco().SplineEntityId = value;
		}
	}

	public virtual int Floor
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Floor;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Floor;
		}
		set
		{
			GetOrCreatePoco().Floor = value;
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
			if (FbInstance != null)
			{
				_MoveStateCache = IPasserbyNpcMoveState.Create(FbInstance.MoveState);
			}
			else
			{
				_MoveStateCache = PocoInterface?.MoveState;
			}
			return _MoveStateCache;
		}
		set
		{
			GetOrCreatePoco().MoveState = value;
			_MoveStateInited = false;
		}
	}

	private IPasserbyNpcFloorSpline_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPasserbyNpcFloorSpline 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPasserbyNpcFloorSpline_SetValue());
	}

	public static IPasserbyNpcFloorSpline Create(Aki.TDConfigMgr.Component.Fb.IPasserbyNpcFloorSpline? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPasserbyNpcFloorSpline
		{
			FbInstance = instance
		};
	}

	public static IPasserbyNpcFloorSpline CreateFromSetValue(IPasserbyNpcFloorSpline_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPasserbyNpcFloorSpline
		{
			PocoInterface = value
		};
	}

	public IPasserbyNpcFloorSpline_SetValue ToSetValue()
	{
		return new IPasserbyNpcFloorSpline_SetValue
		{
			SplineEntityId = SplineEntityId,
			Floor = Floor,
			MoveState = MoveState
		};
	}
}
