using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IStopNewMoveWithSplineAtTargetPoint : IStopNewMoveWithSplineType
{
	protected new Aki.TDConfigMgr.Action.Fb.IStopNewMoveWithSplineAtTargetPoint? FbInstance;

	protected new IStopNewMoveWithSplineAtTargetPoint_SetValue? PocoInterface;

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

	public virtual int PointId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PointId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.PointId;
		}
		set
		{
			GetOrCreatePoco().PointId = value;
		}
	}

	private IStopNewMoveWithSplineAtTargetPoint_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IStopNewMoveWithSplineAtTargetPoint 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IStopNewMoveWithSplineAtTargetPoint_SetValue());
	}

	public static IStopNewMoveWithSplineAtTargetPoint Create(Aki.TDConfigMgr.Action.Fb.IStopNewMoveWithSplineAtTargetPoint? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IStopNewMoveWithSplineAtTargetPoint
		{
			FbInstance = instance
		};
	}

	public static IStopNewMoveWithSplineAtTargetPoint CreateFromSetValue(IStopNewMoveWithSplineAtTargetPoint_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IStopNewMoveWithSplineAtTargetPoint
		{
			PocoInterface = value
		};
	}

	public new IStopNewMoveWithSplineAtTargetPoint_SetValue ToSetValue()
	{
		return new IStopNewMoveWithSplineAtTargetPoint_SetValue
		{
			Type = Type,
			PointId = PointId
		};
	}
}
