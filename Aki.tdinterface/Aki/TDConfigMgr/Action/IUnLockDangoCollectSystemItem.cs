using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IUnLockDangoCollectSystemItem : IUnlockSystemItemType
{
	protected new Aki.TDConfigMgr.Action.Fb.IUnLockDangoCollectSystemItem? FbInstance;

	protected new IUnLockDangoCollectSystemItem_SetValue? PocoInterface;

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

	private IUnLockDangoCollectSystemItem_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IUnLockDangoCollectSystemItem 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IUnLockDangoCollectSystemItem_SetValue());
	}

	public static IUnLockDangoCollectSystemItem Create(Aki.TDConfigMgr.Action.Fb.IUnLockDangoCollectSystemItem? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IUnLockDangoCollectSystemItem
		{
			FbInstance = instance
		};
	}

	public static IUnLockDangoCollectSystemItem CreateFromSetValue(IUnLockDangoCollectSystemItem_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IUnLockDangoCollectSystemItem
		{
			PocoInterface = value
		};
	}

	public new IUnLockDangoCollectSystemItem_SetValue ToSetValue()
	{
		return new IUnLockDangoCollectSystemItem_SetValue
		{
			Type = Type,
			Id = Id
		};
	}
}
