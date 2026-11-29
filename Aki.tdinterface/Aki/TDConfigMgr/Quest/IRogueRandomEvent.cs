using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IRogueRandomEvent : IShowUi
{
	protected new Aki.TDConfigMgr.Quest.Fb.IRogueRandomEvent? FbInstance;

	protected new IRogueRandomEvent_SetValue? PocoInterface;

	public override EShowUiType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EShowUiType.All;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IRogueRandomEvent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRogueRandomEvent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRogueRandomEvent_SetValue());
	}

	public static IRogueRandomEvent Create(Aki.TDConfigMgr.Quest.Fb.IRogueRandomEvent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRogueRandomEvent
		{
			FbInstance = instance
		};
	}

	public static IRogueRandomEvent CreateFromSetValue(IRogueRandomEvent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRogueRandomEvent
		{
			PocoInterface = value
		};
	}

	public new IRogueRandomEvent_SetValue ToSetValue()
	{
		return new IRogueRandomEvent_SetValue
		{
			Type = Type
		};
	}
}
