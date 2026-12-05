using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IRogueSelectRoomType
{
	protected Aki.TDConfigMgr.Action.Fb.IRogueSelectRoomType? FbInstance;

	protected IRogueSelectRoomType_SetValue? PocoInterface;

	public virtual ERogueSelectRoomType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ERogueSelectRoomType.Role;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IRogueSelectRoomType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRogueSelectRoomType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRogueSelectRoomType_SetValue());
	}

	public static IRogueSelectRoomType Create(Aki.TDConfigMgr.Action.Fb.IRogueSelectRoomType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRogueSelectRoomType
		{
			FbInstance = instance
		};
	}

	public static IRogueSelectRoomType CreateFromSetValue(IRogueSelectRoomType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRogueSelectRoomType
		{
			PocoInterface = value
		};
	}

	public IRogueSelectRoomType_SetValue ToSetValue()
	{
		return new IRogueSelectRoomType_SetValue
		{
			Type = Type
		};
	}
}
