using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IHideSpecifyLevelPlayGroup : IHideGroupType
{
	protected new Aki.TDConfigMgr.Action.Fb.IHideSpecifyLevelPlayGroup? FbInstance;

	protected new IHideSpecifyLevelPlayGroup_SetValue? PocoInterface;

	public override EHideType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EHideType.WorldMonsterAndMonsterTreasure;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<int> LevelPlays
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LevelPlays;
			}
			return PocoInterface?.LevelPlays;
		}
		set
		{
			GetOrCreatePoco().LevelPlays = value;
		}
	}

	private IHideSpecifyLevelPlayGroup_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHideSpecifyLevelPlayGroup 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHideSpecifyLevelPlayGroup_SetValue());
	}

	public static IHideSpecifyLevelPlayGroup Create(Aki.TDConfigMgr.Action.Fb.IHideSpecifyLevelPlayGroup? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHideSpecifyLevelPlayGroup
		{
			FbInstance = instance
		};
	}

	public static IHideSpecifyLevelPlayGroup CreateFromSetValue(IHideSpecifyLevelPlayGroup_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHideSpecifyLevelPlayGroup
		{
			PocoInterface = value
		};
	}

	public new IHideSpecifyLevelPlayGroup_SetValue ToSetValue()
	{
		return new IHideSpecifyLevelPlayGroup_SetValue
		{
			Type = Type,
			LevelPlays = LevelPlays
		};
	}
}
