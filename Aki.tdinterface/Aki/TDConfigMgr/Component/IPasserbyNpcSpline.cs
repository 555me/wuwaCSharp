using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPasserbyNpcSpline
{
	protected Aki.TDConfigMgr.Component.Fb.IPasserbyNpcSpline? FbInstance;

	protected IPasserbyNpcSpline_SetValue? PocoInterface;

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

	public virtual int SpawnWeight
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SpawnWeight;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SpawnWeight;
		}
		set
		{
			GetOrCreatePoco().SpawnWeight = value;
		}
	}

	public virtual bool? IsLoop
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsLoop;
			}
			return PocoInterface?.IsLoop;
		}
		set
		{
			GetOrCreatePoco().IsLoop = value;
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

	public virtual bool? IsIkEnabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsIkEnabled;
			}
			return PocoInterface?.IsIkEnabled;
		}
		set
		{
			GetOrCreatePoco().IsIkEnabled = value;
		}
	}

	private IPasserbyNpcSpline_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPasserbyNpcSpline 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPasserbyNpcSpline_SetValue());
	}

	public static IPasserbyNpcSpline Create(Aki.TDConfigMgr.Component.Fb.IPasserbyNpcSpline? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPasserbyNpcSpline
		{
			FbInstance = instance
		};
	}

	public static IPasserbyNpcSpline CreateFromSetValue(IPasserbyNpcSpline_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPasserbyNpcSpline
		{
			PocoInterface = value
		};
	}

	public IPasserbyNpcSpline_SetValue ToSetValue()
	{
		return new IPasserbyNpcSpline_SetValue
		{
			SplineEntityId = SplineEntityId,
			SpawnWeight = SpawnWeight,
			IsLoop = IsLoop,
			MoveState = MoveState,
			IsIkEnabled = IsIkEnabled
		};
	}
}
