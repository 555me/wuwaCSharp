using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISetMonsterMoveTarget : IExecBattleActionType
{
	protected new Aki.TDConfigMgr.Action.Fb.ISetMonsterMoveTarget? FbInstance;

	protected new ISetMonsterMoveTarget_SetValue? PocoInterface;

	public override EExecBattleActionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EExecBattleActionType.SetBattleTags;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int TargetEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TargetEntityId;
		}
		set
		{
			GetOrCreatePoco().TargetEntityId = value;
		}
	}

	public virtual EMoveEvent? MoveEvent
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MoveEvent;
			}
			return PocoInterface?.MoveEvent;
		}
		set
		{
			GetOrCreatePoco().MoveEvent = value;
		}
	}

	public virtual List<int> MonsterEntityIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MonsterEntityIds;
			}
			return PocoInterface?.MonsterEntityIds;
		}
		set
		{
			GetOrCreatePoco().MonsterEntityIds = value;
		}
	}

	private ISetMonsterMoveTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISetMonsterMoveTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISetMonsterMoveTarget_SetValue());
	}

	public static ISetMonsterMoveTarget Create(Aki.TDConfigMgr.Action.Fb.ISetMonsterMoveTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISetMonsterMoveTarget
		{
			FbInstance = instance
		};
	}

	public static ISetMonsterMoveTarget CreateFromSetValue(ISetMonsterMoveTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISetMonsterMoveTarget
		{
			PocoInterface = value
		};
	}

	public new ISetMonsterMoveTarget_SetValue ToSetValue()
	{
		return new ISetMonsterMoveTarget_SetValue
		{
			Type = Type,
			TargetEntityId = TargetEntityId,
			MoveEvent = MoveEvent,
			MonsterEntityIds = MonsterEntityIds
		};
	}
}
