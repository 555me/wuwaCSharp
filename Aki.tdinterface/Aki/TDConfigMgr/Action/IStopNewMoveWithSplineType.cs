using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IStopNewMoveWithSplineType
{
	protected Aki.TDConfigMgr.Action.Fb.IStopNewMoveWithSplineType? FbInstance;

	protected IStopNewMoveWithSplineType_SetValue? PocoInterface;

	public virtual EStopNewMoveWithSplineType Type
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

	private IStopNewMoveWithSplineType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IStopNewMoveWithSplineType_SetValue());
	}

	public static IStopNewMoveWithSplineType Create(Aki.TDConfigMgr.Action.Fb.IStopNewMoveWithSplineType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IStopNewMoveWithSplineType
		{
			FbInstance = instance
		};
	}

	public static IStopNewMoveWithSplineType CreateFromSetValue(IStopNewMoveWithSplineType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IStopNewMoveWithSplineType
		{
			PocoInterface = value
		};
	}

	public IStopNewMoveWithSplineType_SetValue ToSetValue()
	{
		return new IStopNewMoveWithSplineType_SetValue
		{
			Type = Type
		};
	}
}
