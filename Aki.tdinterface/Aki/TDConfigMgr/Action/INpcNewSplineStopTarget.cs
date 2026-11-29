using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class INpcNewSplineStopTarget : INewSplineStopTarget
{
	protected new Aki.TDConfigMgr.Action.Fb.INpcNewSplineStopTarget? FbInstance;

	protected new INpcNewSplineStopTarget_SetValue? PocoInterface;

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

	public virtual int NpcId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.NpcId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.NpcId;
		}
		set
		{
			GetOrCreatePoco().NpcId = value;
		}
	}

	private INpcNewSplineStopTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcNewSplineStopTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcNewSplineStopTarget_SetValue());
	}

	public static INpcNewSplineStopTarget Create(Aki.TDConfigMgr.Action.Fb.INpcNewSplineStopTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcNewSplineStopTarget
		{
			FbInstance = instance
		};
	}

	public static INpcNewSplineStopTarget CreateFromSetValue(INpcNewSplineStopTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcNewSplineStopTarget
		{
			PocoInterface = value
		};
	}

	public new INpcNewSplineStopTarget_SetValue ToSetValue()
	{
		return new INpcNewSplineStopTarget_SetValue
		{
			Type = Type,
			NpcId = NpcId
		};
	}
}
