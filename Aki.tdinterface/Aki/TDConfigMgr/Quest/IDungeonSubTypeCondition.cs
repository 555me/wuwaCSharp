using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IDungeonSubTypeCondition : IDungeonCondition
{
	protected new Aki.TDConfigMgr.Quest.Fb.IDungeonSubTypeCondition? FbInstance;

	protected new IDungeonSubTypeCondition_SetValue? PocoInterface;

	public override EDungeonConditionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EDungeonConditionType.DungeonSubType;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override int Count
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Count;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Count;
		}
		set
		{
			GetOrCreatePoco().Count = value;
		}
	}

	public override bool? IsExitDungeon
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsExitDungeon;
			}
			return PocoInterface?.IsExitDungeon;
		}
		set
		{
			GetOrCreatePoco().IsExitDungeon = value;
		}
	}

	public virtual EDungeonSubType DungeonSubType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DungeonSubType;
			}
			if (PocoInterface == null)
			{
				return EDungeonSubType.Test;
			}
			return PocoInterface.DungeonSubType;
		}
		set
		{
			GetOrCreatePoco().DungeonSubType = value;
		}
	}

	private IDungeonSubTypeCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDungeonSubTypeCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDungeonSubTypeCondition_SetValue());
	}

	public static IDungeonSubTypeCondition Create(Aki.TDConfigMgr.Quest.Fb.IDungeonSubTypeCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDungeonSubTypeCondition
		{
			FbInstance = instance
		};
	}

	public static IDungeonSubTypeCondition CreateFromSetValue(IDungeonSubTypeCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDungeonSubTypeCondition
		{
			PocoInterface = value
		};
	}

	public new IDungeonSubTypeCondition_SetValue ToSetValue()
	{
		return new IDungeonSubTypeCondition_SetValue
		{
			Type = Type,
			Count = Count,
			IsExitDungeon = IsExitDungeon,
			DungeonSubType = DungeonSubType
		};
	}
}
