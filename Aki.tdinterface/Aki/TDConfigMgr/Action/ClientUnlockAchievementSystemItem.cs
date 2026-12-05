using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ClientUnlockAchievementSystemItem : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ClientUnlockAchievementSystemItem? FbInstance;

	protected ClientUnlockAchievementSystemItem_SetValue? PocoInterface;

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

	private ClientUnlockAchievementSystemItem_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ClientUnlockAchievementSystemItem 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ClientUnlockAchievementSystemItem_SetValue());
	}

	public static ClientUnlockAchievementSystemItem Create(Aki.TDConfigMgr.Action.Fb.ClientUnlockAchievementSystemItem? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ClientUnlockAchievementSystemItem
		{
			FbInstance = instance
		};
	}

	public static ClientUnlockAchievementSystemItem CreateFromSetValue(ClientUnlockAchievementSystemItem_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ClientUnlockAchievementSystemItem
		{
			PocoInterface = value
		};
	}

	public ClientUnlockAchievementSystemItem_SetValue ToSetValue()
	{
		return new ClientUnlockAchievementSystemItem_SetValue
		{
			Id = Id
		};
	}
}
