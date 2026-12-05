using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class StopNewMoveWithSpline : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.StopNewMoveWithSpline? FbInstance;

	protected StopNewMoveWithSpline_SetValue? PocoInterface;

	public virtual INewSplineStopTarget StopTarget
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StopTarget;
			}
			return PocoInterface?.StopTarget;
		}
		set
		{
			GetOrCreatePoco().StopTarget = value;
		}
	}

	public virtual IStopNewMoveWithSplineType StopType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StopType;
			}
			return PocoInterface?.StopType;
		}
		set
		{
			GetOrCreatePoco().StopType = value;
		}
	}

	private StopNewMoveWithSpline_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("StopNewMoveWithSpline 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new StopNewMoveWithSpline_SetValue());
	}

	public static StopNewMoveWithSpline Create(Aki.TDConfigMgr.Action.Fb.StopNewMoveWithSpline? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new StopNewMoveWithSpline
		{
			FbInstance = instance
		};
	}

	public static StopNewMoveWithSpline CreateFromSetValue(StopNewMoveWithSpline_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new StopNewMoveWithSpline
		{
			PocoInterface = value
		};
	}

	public StopNewMoveWithSpline_SetValue ToSetValue()
	{
		return new StopNewMoveWithSpline_SetValue
		{
			StopTarget = StopTarget,
			StopType = StopType
		};
	}
}
