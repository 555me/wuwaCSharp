using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IHideWorldMonsterAndMonsterTreasureGroup : IHideGroupType
{
	protected new Aki.TDConfigMgr.Action.Fb.IHideWorldMonsterAndMonsterTreasureGroup? FbInstance;

	protected new IHideWorldMonsterAndMonsterTreasureGroup_SetValue? PocoInterface;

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

	public virtual List<int> HideRangeEntities
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HideRangeEntities;
			}
			return PocoInterface?.HideRangeEntities;
		}
		set
		{
			GetOrCreatePoco().HideRangeEntities = value;
		}
	}

	private IHideWorldMonsterAndMonsterTreasureGroup_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHideWorldMonsterAndMonsterTreasureGroup 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHideWorldMonsterAndMonsterTreasureGroup_SetValue());
	}

	public static IHideWorldMonsterAndMonsterTreasureGroup Create(Aki.TDConfigMgr.Action.Fb.IHideWorldMonsterAndMonsterTreasureGroup? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHideWorldMonsterAndMonsterTreasureGroup
		{
			FbInstance = instance
		};
	}

	public static IHideWorldMonsterAndMonsterTreasureGroup CreateFromSetValue(IHideWorldMonsterAndMonsterTreasureGroup_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHideWorldMonsterAndMonsterTreasureGroup
		{
			PocoInterface = value
		};
	}

	public new IHideWorldMonsterAndMonsterTreasureGroup_SetValue ToSetValue()
	{
		return new IHideWorldMonsterAndMonsterTreasureGroup_SetValue
		{
			Type = Type,
			HideRangeEntities = HideRangeEntities
		};
	}
}
