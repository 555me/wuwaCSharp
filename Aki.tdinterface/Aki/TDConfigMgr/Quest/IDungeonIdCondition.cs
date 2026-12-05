using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IDungeonIdCondition : IDungeonCondition
{
	protected new Aki.TDConfigMgr.Quest.Fb.IDungeonIdCondition? FbInstance;

	protected new IDungeonIdCondition_SetValue? PocoInterface;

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

	public virtual int DungeonId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DungeonId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.DungeonId;
		}
		set
		{
			GetOrCreatePoco().DungeonId = value;
		}
	}

	private IDungeonIdCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDungeonIdCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDungeonIdCondition_SetValue());
	}

	public static IDungeonIdCondition Create(Aki.TDConfigMgr.Quest.Fb.IDungeonIdCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDungeonIdCondition
		{
			FbInstance = instance
		};
	}

	public static IDungeonIdCondition CreateFromSetValue(IDungeonIdCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDungeonIdCondition
		{
			PocoInterface = value
		};
	}

	public new IDungeonIdCondition_SetValue ToSetValue()
	{
		return new IDungeonIdCondition_SetValue
		{
			Type = Type,
			Count = Count,
			IsExitDungeon = IsExitDungeon,
			DungeonId = DungeonId
		};
	}
}
