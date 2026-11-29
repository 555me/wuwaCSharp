using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IEnterDungeon
{
	protected Aki.TDConfigMgr.Quest.Fb.IEnterDungeon? FbInstance;

	protected IEnterDungeon_SetValue? PocoInterface;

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

	private IEnterDungeon_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEnterDungeon 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEnterDungeon_SetValue());
	}

	public static IEnterDungeon Create(Aki.TDConfigMgr.Quest.Fb.IEnterDungeon? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEnterDungeon
		{
			FbInstance = instance
		};
	}

	public static IEnterDungeon CreateFromSetValue(IEnterDungeon_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEnterDungeon
		{
			PocoInterface = value
		};
	}

	public IEnterDungeon_SetValue ToSetValue()
	{
		return new IEnterDungeon_SetValue
		{
			Type = Type
		};
	}
}
