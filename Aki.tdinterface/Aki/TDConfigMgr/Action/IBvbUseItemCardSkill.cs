using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IBvbUseItemCardSkill : IBvbPlayerOperationType
{
	protected new Aki.TDConfigMgr.Action.Fb.IBvbUseItemCardSkill? FbInstance;

	protected new IBvbUseItemCardSkill_SetValue? PocoInterface;

	public override EBvbPlayerOperationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EBvbPlayerOperationType.BvbDeploy;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<int>? BoardPosIndexList
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BoardPosIndexList;
			}
			return PocoInterface?.BoardPosIndexList;
		}
		set
		{
			GetOrCreatePoco().BoardPosIndexList = value;
		}
	}

	private IBvbUseItemCardSkill_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBvbUseItemCardSkill 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBvbUseItemCardSkill_SetValue());
	}

	public static IBvbUseItemCardSkill Create(Aki.TDConfigMgr.Action.Fb.IBvbUseItemCardSkill? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBvbUseItemCardSkill
		{
			FbInstance = instance
		};
	}

	public static IBvbUseItemCardSkill CreateFromSetValue(IBvbUseItemCardSkill_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBvbUseItemCardSkill
		{
			PocoInterface = value
		};
	}

	public new IBvbUseItemCardSkill_SetValue ToSetValue()
	{
		return new IBvbUseItemCardSkill_SetValue
		{
			Type = Type,
			BoardPosIndexList = BoardPosIndexList
		};
	}
}
