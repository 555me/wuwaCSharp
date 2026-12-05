using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IStopNewMoveWithSplineAtStartPoint : IStopNewMoveWithSplineType
{
	protected new Aki.TDConfigMgr.Action.Fb.IStopNewMoveWithSplineAtStartPoint? FbInstance;

	protected new IStopNewMoveWithSplineAtStartPoint_SetValue? PocoInterface;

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

	private IStopNewMoveWithSplineAtStartPoint_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IStopNewMoveWithSplineAtStartPoint 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IStopNewMoveWithSplineAtStartPoint_SetValue());
	}

	public static IStopNewMoveWithSplineAtStartPoint Create(Aki.TDConfigMgr.Action.Fb.IStopNewMoveWithSplineAtStartPoint? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IStopNewMoveWithSplineAtStartPoint
		{
			FbInstance = instance
		};
	}

	public static IStopNewMoveWithSplineAtStartPoint CreateFromSetValue(IStopNewMoveWithSplineAtStartPoint_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IStopNewMoveWithSplineAtStartPoint
		{
			PocoInterface = value
		};
	}

	public new IStopNewMoveWithSplineAtStartPoint_SetValue ToSetValue()
	{
		return new IStopNewMoveWithSplineAtStartPoint_SetValue
		{
			Type = Type
		};
	}
}
