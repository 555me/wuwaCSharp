using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IUnlockAchievementSystemItem : IUnlockSystemItemType
{
	protected new Aki.TDConfigMgr.Action.Fb.IUnlockAchievementSystemItem? FbInstance;

	protected new IUnlockAchievementSystemItem_SetValue? PocoInterface;

	public override EUnlockSystemItemType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EUnlockSystemItemType.CookSystem;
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

	private IUnlockAchievementSystemItem_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IUnlockAchievementSystemItem 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IUnlockAchievementSystemItem_SetValue());
	}

	public static IUnlockAchievementSystemItem Create(Aki.TDConfigMgr.Action.Fb.IUnlockAchievementSystemItem? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IUnlockAchievementSystemItem
		{
			FbInstance = instance
		};
	}

	public static IUnlockAchievementSystemItem CreateFromSetValue(IUnlockAchievementSystemItem_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IUnlockAchievementSystemItem
		{
			PocoInterface = value
		};
	}

	public new IUnlockAchievementSystemItem_SetValue ToSetValue()
	{
		return new IUnlockAchievementSystemItem_SetValue
		{
			Type = Type,
			Id = Id
		};
	}
}
