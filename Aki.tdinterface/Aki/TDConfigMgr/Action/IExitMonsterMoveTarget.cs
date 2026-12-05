using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IExitMonsterMoveTarget : IExecBattleActionType
{
	protected new Aki.TDConfigMgr.Action.Fb.IExitMonsterMoveTarget? FbInstance;

	protected new IExitMonsterMoveTarget_SetValue? PocoInterface;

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

	public virtual List<int> TargetEntities
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetEntities;
			}
			return PocoInterface?.TargetEntities;
		}
		set
		{
			GetOrCreatePoco().TargetEntities = value;
		}
	}

	private IExitMonsterMoveTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IExitMonsterMoveTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IExitMonsterMoveTarget_SetValue());
	}

	public static IExitMonsterMoveTarget Create(Aki.TDConfigMgr.Action.Fb.IExitMonsterMoveTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IExitMonsterMoveTarget
		{
			FbInstance = instance
		};
	}

	public static IExitMonsterMoveTarget CreateFromSetValue(IExitMonsterMoveTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IExitMonsterMoveTarget
		{
			PocoInterface = value
		};
	}

	public new IExitMonsterMoveTarget_SetValue ToSetValue()
	{
		return new IExitMonsterMoveTarget_SetValue
		{
			Type = Type,
			TargetEntities = TargetEntities
		};
	}
}
