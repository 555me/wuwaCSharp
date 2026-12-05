using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISceneNewItemSplineStopTarget : INewSplineStopTarget
{
	protected new Aki.TDConfigMgr.Action.Fb.ISceneNewItemSplineStopTarget? FbInstance;

	protected new ISceneNewItemSplineStopTarget_SetValue? PocoInterface;

	public override ENewSplineMoveTargetType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ENewSplineMoveTargetType.Player;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

	private ISceneNewItemSplineStopTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISceneNewItemSplineStopTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISceneNewItemSplineStopTarget_SetValue());
	}

	public static ISceneNewItemSplineStopTarget Create(Aki.TDConfigMgr.Action.Fb.ISceneNewItemSplineStopTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISceneNewItemSplineStopTarget
		{
			FbInstance = instance
		};
	}

	public static ISceneNewItemSplineStopTarget CreateFromSetValue(ISceneNewItemSplineStopTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISceneNewItemSplineStopTarget
		{
			PocoInterface = value
		};
	}

	public new ISceneNewItemSplineStopTarget_SetValue ToSetValue()
	{
		return new ISceneNewItemSplineStopTarget_SetValue
		{
			Type = Type,
			EntityId = EntityId
		};
	}
}
