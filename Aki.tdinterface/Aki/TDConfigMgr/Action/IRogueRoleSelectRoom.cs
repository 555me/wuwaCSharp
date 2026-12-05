using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IRogueRoleSelectRoom : IRogueSelectRoomType
{
	protected new Aki.TDConfigMgr.Action.Fb.IRogueRoleSelectRoom? FbInstance;

	protected new IRogueRoleSelectRoom_SetValue? PocoInterface;

	public override ERogueSelectRoomType Type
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

	private IRogueRoleSelectRoom_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRogueRoleSelectRoom 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRogueRoleSelectRoom_SetValue());
	}

	public static IRogueRoleSelectRoom Create(Aki.TDConfigMgr.Action.Fb.IRogueRoleSelectRoom? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRogueRoleSelectRoom
		{
			FbInstance = instance
		};
	}

	public static IRogueRoleSelectRoom CreateFromSetValue(IRogueRoleSelectRoom_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRogueRoleSelectRoom
		{
			PocoInterface = value
		};
	}

	public new IRogueRoleSelectRoom_SetValue ToSetValue()
	{
		return new IRogueRoleSelectRoom_SetValue
		{
			Type = Type
		};
	}
}
