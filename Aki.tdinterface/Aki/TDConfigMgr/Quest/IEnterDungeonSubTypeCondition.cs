using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IEnterDungeonSubTypeCondition : IEnterDungeon
{
	protected new Aki.TDConfigMgr.Quest.Fb.IEnterDungeonSubTypeCondition? FbInstance;

	protected new IEnterDungeonSubTypeCondition_SetValue? PocoInterface;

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

	private IEnterDungeonSubTypeCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEnterDungeonSubTypeCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEnterDungeonSubTypeCondition_SetValue());
	}

	public static IEnterDungeonSubTypeCondition Create(Aki.TDConfigMgr.Quest.Fb.IEnterDungeonSubTypeCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEnterDungeonSubTypeCondition
		{
			FbInstance = instance
		};
	}

	public static IEnterDungeonSubTypeCondition CreateFromSetValue(IEnterDungeonSubTypeCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEnterDungeonSubTypeCondition
		{
			PocoInterface = value
		};
	}

	public new IEnterDungeonSubTypeCondition_SetValue ToSetValue()
	{
		return new IEnterDungeonSubTypeCondition_SetValue
		{
			Type = Type,
			DungeonSubType = DungeonSubType
		};
	}
}
