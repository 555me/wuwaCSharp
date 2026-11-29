using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ICheckTrapDefenseEventMonsterKilled : ICheckTrapDefenseEventBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.ICheckTrapDefenseEventMonsterKilled? FbInstance;

	protected new ICheckTrapDefenseEventMonsterKilled_SetValue? PocoInterface;

	public override ECheckTrapDefenseEvent Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECheckTrapDefenseEvent.MonsterKilled;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int Id
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Id;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Id;
		}
		set
		{
			GetOrCreatePoco().Id = value;
		}
	}

	private ICheckTrapDefenseEventMonsterKilled_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICheckTrapDefenseEventMonsterKilled 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICheckTrapDefenseEventMonsterKilled_SetValue());
	}

	public static ICheckTrapDefenseEventMonsterKilled Create(Aki.TDConfigMgr.Quest.Fb.ICheckTrapDefenseEventMonsterKilled? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICheckTrapDefenseEventMonsterKilled
		{
			FbInstance = instance
		};
	}

	public static ICheckTrapDefenseEventMonsterKilled CreateFromSetValue(ICheckTrapDefenseEventMonsterKilled_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICheckTrapDefenseEventMonsterKilled
		{
			PocoInterface = value
		};
	}

	public new ICheckTrapDefenseEventMonsterKilled_SetValue ToSetValue()
	{
		return new ICheckTrapDefenseEventMonsterKilled_SetValue
		{
			Type = Type,
			Id = Id
		};
	}
}
