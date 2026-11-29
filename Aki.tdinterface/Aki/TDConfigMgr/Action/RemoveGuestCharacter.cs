using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class RemoveGuestCharacter : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.RemoveGuestCharacter? FbInstance;

	protected RemoveGuestCharacter_SetValue? PocoInterface;

	public virtual int GuestCharacterId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.GuestCharacterId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.GuestCharacterId;
		}
		set
		{
			GetOrCreatePoco().GuestCharacterId = value;
		}
	}

	private RemoveGuestCharacter_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("RemoveGuestCharacter 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new RemoveGuestCharacter_SetValue());
	}

	public static RemoveGuestCharacter Create(Aki.TDConfigMgr.Action.Fb.RemoveGuestCharacter? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new RemoveGuestCharacter
		{
			FbInstance = instance
		};
	}

	public static RemoveGuestCharacter CreateFromSetValue(RemoveGuestCharacter_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new RemoveGuestCharacter
		{
			PocoInterface = value
		};
	}

	public RemoveGuestCharacter_SetValue ToSetValue()
	{
		return new RemoveGuestCharacter_SetValue
		{
			GuestCharacterId = GuestCharacterId
		};
	}
}
