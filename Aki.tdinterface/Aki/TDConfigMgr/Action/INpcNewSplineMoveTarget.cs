using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class INpcNewSplineMoveTarget : INewSplineMoveTarget
{
	protected new Aki.TDConfigMgr.Action.Fb.INpcNewSplineMoveTarget? FbInstance;

	protected new INpcNewSplineMoveTarget_SetValue? PocoInterface;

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

	private INpcNewSplineMoveTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcNewSplineMoveTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcNewSplineMoveTarget_SetValue());
	}

	public static INpcNewSplineMoveTarget Create(Aki.TDConfigMgr.Action.Fb.INpcNewSplineMoveTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcNewSplineMoveTarget
		{
			FbInstance = instance
		};
	}

	public static INpcNewSplineMoveTarget CreateFromSetValue(INpcNewSplineMoveTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcNewSplineMoveTarget
		{
			PocoInterface = value
		};
	}

	public new INpcNewSplineMoveTarget_SetValue ToSetValue()
	{
		return new INpcNewSplineMoveTarget_SetValue
		{
			Type = Type,
			NpcId = NpcId
		};
	}
}
