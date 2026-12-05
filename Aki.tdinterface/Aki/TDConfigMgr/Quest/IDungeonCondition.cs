using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IDungeonCondition
{
	protected Aki.TDConfigMgr.Quest.Fb.IDungeonCondition? FbInstance;

	protected IDungeonCondition_SetValue? PocoInterface;

	public virtual EDungeonConditionType Type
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

	public virtual int Count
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

	public virtual bool? IsExitDungeon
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

	private IDungeonCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDungeonCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDungeonCondition_SetValue());
	}

	public static IDungeonCondition Create(Aki.TDConfigMgr.Quest.Fb.IDungeonCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDungeonCondition
		{
			FbInstance = instance
		};
	}

	public static IDungeonCondition CreateFromSetValue(IDungeonCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDungeonCondition
		{
			PocoInterface = value
		};
	}

	public IDungeonCondition_SetValue ToSetValue()
	{
		return new IDungeonCondition_SetValue
		{
			Type = Type,
			Count = Count,
			IsExitDungeon = IsExitDungeon
		};
	}
}
