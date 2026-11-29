using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IStopNewMoveWithSplineAtEndPoint : IStopNewMoveWithSplineType
{
	protected new Aki.TDConfigMgr.Action.Fb.IStopNewMoveWithSplineAtEndPoint? FbInstance;

	protected new IStopNewMoveWithSplineAtEndPoint_SetValue? PocoInterface;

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

	private IStopNewMoveWithSplineAtEndPoint_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IStopNewMoveWithSplineAtEndPoint 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IStopNewMoveWithSplineAtEndPoint_SetValue());
	}

	public static IStopNewMoveWithSplineAtEndPoint Create(Aki.TDConfigMgr.Action.Fb.IStopNewMoveWithSplineAtEndPoint? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IStopNewMoveWithSplineAtEndPoint
		{
			FbInstance = instance
		};
	}

	public static IStopNewMoveWithSplineAtEndPoint CreateFromSetValue(IStopNewMoveWithSplineAtEndPoint_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IStopNewMoveWithSplineAtEndPoint
		{
			PocoInterface = value
		};
	}

	public new IStopNewMoveWithSplineAtEndPoint_SetValue ToSetValue()
	{
		return new IStopNewMoveWithSplineAtEndPoint_SetValue
		{
			Type = Type
		};
	}
}
