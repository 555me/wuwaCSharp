using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IEnterDungeonIdCondition : IEnterDungeon
{
	protected new Aki.TDConfigMgr.Quest.Fb.IEnterDungeonIdCondition? FbInstance;

	protected new IEnterDungeonIdCondition_SetValue? PocoInterface;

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

	private IEnterDungeonIdCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEnterDungeonIdCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEnterDungeonIdCondition_SetValue());
	}

	public static IEnterDungeonIdCondition Create(Aki.TDConfigMgr.Quest.Fb.IEnterDungeonIdCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEnterDungeonIdCondition
		{
			FbInstance = instance
		};
	}

	public static IEnterDungeonIdCondition CreateFromSetValue(IEnterDungeonIdCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEnterDungeonIdCondition
		{
			PocoInterface = value
		};
	}

	public new IEnterDungeonIdCondition_SetValue ToSetValue()
	{
		return new IEnterDungeonIdCondition_SetValue
		{
			Type = Type,
			DungeonId = DungeonId
		};
	}
}
