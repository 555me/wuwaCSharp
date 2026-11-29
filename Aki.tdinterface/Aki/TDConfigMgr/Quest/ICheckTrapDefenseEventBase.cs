using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ICheckTrapDefenseEventBase
{
	protected Aki.TDConfigMgr.Quest.Fb.ICheckTrapDefenseEventBase? FbInstance;

	protected ICheckTrapDefenseEventBase_SetValue? PocoInterface;

	public virtual ECheckTrapDefenseEvent Type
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

	private ICheckTrapDefenseEventBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICheckTrapDefenseEventBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICheckTrapDefenseEventBase_SetValue());
	}

	public static ICheckTrapDefenseEventBase Create(Aki.TDConfigMgr.Quest.Fb.ICheckTrapDefenseEventBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICheckTrapDefenseEventBase
		{
			FbInstance = instance
		};
	}

	public static ICheckTrapDefenseEventBase CreateFromSetValue(ICheckTrapDefenseEventBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICheckTrapDefenseEventBase
		{
			PocoInterface = value
		};
	}

	public ICheckTrapDefenseEventBase_SetValue ToSetValue()
	{
		return new ICheckTrapDefenseEventBase_SetValue
		{
			Type = Type
		};
	}
}
