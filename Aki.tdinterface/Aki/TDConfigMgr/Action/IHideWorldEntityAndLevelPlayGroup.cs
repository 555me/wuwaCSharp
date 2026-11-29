using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IHideWorldEntityAndLevelPlayGroup : IHideGroupType
{
	protected new Aki.TDConfigMgr.Action.Fb.IHideWorldEntityAndLevelPlayGroup? FbInstance;

	protected new IHideWorldEntityAndLevelPlayGroup_SetValue? PocoInterface;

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

	public virtual List<int>? ExcludeEntities
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ExcludeEntities;
			}
			return PocoInterface?.ExcludeEntities;
		}
		set
		{
			GetOrCreatePoco().ExcludeEntities = value;
		}
	}

	public virtual List<int>? ExcludeLevelPlays
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ExcludeLevelPlays;
			}
			return PocoInterface?.ExcludeLevelPlays;
		}
		set
		{
			GetOrCreatePoco().ExcludeLevelPlays = value;
		}
	}

	public virtual List<int>? AppendEntities
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AppendEntities;
			}
			return PocoInterface?.AppendEntities;
		}
		set
		{
			GetOrCreatePoco().AppendEntities = value;
		}
	}

	public virtual List<int>? AppendLevelPlays
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AppendLevelPlays;
			}
			return PocoInterface?.AppendLevelPlays;
		}
		set
		{
			GetOrCreatePoco().AppendLevelPlays = value;
		}
	}

	private IHideWorldEntityAndLevelPlayGroup_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHideWorldEntityAndLevelPlayGroup 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHideWorldEntityAndLevelPlayGroup_SetValue());
	}

	public static IHideWorldEntityAndLevelPlayGroup Create(Aki.TDConfigMgr.Action.Fb.IHideWorldEntityAndLevelPlayGroup? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHideWorldEntityAndLevelPlayGroup
		{
			FbInstance = instance
		};
	}

	public static IHideWorldEntityAndLevelPlayGroup CreateFromSetValue(IHideWorldEntityAndLevelPlayGroup_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHideWorldEntityAndLevelPlayGroup
		{
			PocoInterface = value
		};
	}

	public new IHideWorldEntityAndLevelPlayGroup_SetValue ToSetValue()
	{
		return new IHideWorldEntityAndLevelPlayGroup_SetValue
		{
			Type = Type,
			HideRangeEntities = HideRangeEntities,
			ExcludeEntities = ExcludeEntities,
			ExcludeLevelPlays = ExcludeLevelPlays,
			AppendEntities = AppendEntities,
			AppendLevelPlays = AppendLevelPlays
		};
	}
}
