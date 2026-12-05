using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IExitMonsterMoveWithSpline : IExecBattleActionType
{
	protected new Aki.TDConfigMgr.Action.Fb.IExitMonsterMoveWithSpline? FbInstance;

	protected new IExitMonsterMoveWithSpline_SetValue? PocoInterface;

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

	private IExitMonsterMoveWithSpline_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IExitMonsterMoveWithSpline 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IExitMonsterMoveWithSpline_SetValue());
	}

	public static IExitMonsterMoveWithSpline Create(Aki.TDConfigMgr.Action.Fb.IExitMonsterMoveWithSpline? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IExitMonsterMoveWithSpline
		{
			FbInstance = instance
		};
	}

	public static IExitMonsterMoveWithSpline CreateFromSetValue(IExitMonsterMoveWithSpline_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IExitMonsterMoveWithSpline
		{
			PocoInterface = value
		};
	}

	public new IExitMonsterMoveWithSpline_SetValue ToSetValue()
	{
		return new IExitMonsterMoveWithSpline_SetValue
		{
			Type = Type,
			TargetEntities = TargetEntities
		};
	}
}
