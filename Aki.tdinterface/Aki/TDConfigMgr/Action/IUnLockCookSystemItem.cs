using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IUnLockCookSystemItem : IUnlockSystemItemType
{
	protected new Aki.TDConfigMgr.Action.Fb.IUnLockCookSystemItem? FbInstance;

	protected new IUnLockCookSystemItem_SetValue? PocoInterface;

	private IUnlockCookSystemCookBook _UnlockOptionCache;

	private bool _UnlockOptionInited;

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

	public virtual IUnlockCookSystemCookBook UnlockOption
	{
		get
		{
			if (_UnlockOptionInited)
			{
				return _UnlockOptionCache;
			}
			_UnlockOptionInited = true;
			if (FbInstance != null)
			{
				_UnlockOptionCache = IUnlockCookSystemCookBook.Create(FbInstance.UnlockOption);
			}
			else
			{
				_UnlockOptionCache = PocoInterface?.UnlockOption;
			}
			return _UnlockOptionCache;
		}
		set
		{
			GetOrCreatePoco().UnlockOption = value;
			_UnlockOptionInited = false;
		}
	}

	private IUnLockCookSystemItem_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IUnLockCookSystemItem 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IUnLockCookSystemItem_SetValue());
	}

	public static IUnLockCookSystemItem Create(Aki.TDConfigMgr.Action.Fb.IUnLockCookSystemItem? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IUnLockCookSystemItem
		{
			FbInstance = instance
		};
	}

	public static IUnLockCookSystemItem CreateFromSetValue(IUnLockCookSystemItem_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IUnLockCookSystemItem
		{
			PocoInterface = value
		};
	}

	public new IUnLockCookSystemItem_SetValue ToSetValue()
	{
		return new IUnLockCookSystemItem_SetValue
		{
			Type = Type,
			UnlockOption = UnlockOption
		};
	}
}
