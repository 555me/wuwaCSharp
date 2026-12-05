using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IStopNewMoveWithSplineAtCurrentPos : IStopNewMoveWithSplineType
{
	protected new Aki.TDConfigMgr.Action.Fb.IStopNewMoveWithSplineAtCurrentPos? FbInstance;

	protected new IStopNewMoveWithSplineAtCurrentPos_SetValue? PocoInterface;

	public override EStopNewMoveWithSplineType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EStopNewMoveWithSplineType.StopAtCurrentPos;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IStopNewMoveWithSplineAtCurrentPos_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IStopNewMoveWithSplineAtCurrentPos 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IStopNewMoveWithSplineAtCurrentPos_SetValue());
	}

	public static IStopNewMoveWithSplineAtCurrentPos Create(Aki.TDConfigMgr.Action.Fb.IStopNewMoveWithSplineAtCurrentPos? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IStopNewMoveWithSplineAtCurrentPos
		{
			FbInstance = instance
		};
	}

	public static IStopNewMoveWithSplineAtCurrentPos CreateFromSetValue(IStopNewMoveWithSplineAtCurrentPos_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IStopNewMoveWithSplineAtCurrentPos
		{
			PocoInterface = value
		};
	}

	public new IStopNewMoveWithSplineAtCurrentPos_SetValue ToSetValue()
	{
		return new IStopNewMoveWithSplineAtCurrentPos_SetValue
		{
			Type = Type
		};
	}
}
