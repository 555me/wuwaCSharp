using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IUnlockPhotoMemoryCollectSystemItem : IUnlockSystemItemType
{
	protected new Aki.TDConfigMgr.Action.Fb.IUnlockPhotoMemoryCollectSystemItem? FbInstance;

	protected new IUnlockPhotoMemoryCollectSystemItem_SetValue? PocoInterface;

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

	private IUnlockPhotoMemoryCollectSystemItem_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IUnlockPhotoMemoryCollectSystemItem 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IUnlockPhotoMemoryCollectSystemItem_SetValue());
	}

	public static IUnlockPhotoMemoryCollectSystemItem Create(Aki.TDConfigMgr.Action.Fb.IUnlockPhotoMemoryCollectSystemItem? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IUnlockPhotoMemoryCollectSystemItem
		{
			FbInstance = instance
		};
	}

	public static IUnlockPhotoMemoryCollectSystemItem CreateFromSetValue(IUnlockPhotoMemoryCollectSystemItem_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IUnlockPhotoMemoryCollectSystemItem
		{
			PocoInterface = value
		};
	}

	public new IUnlockPhotoMemoryCollectSystemItem_SetValue ToSetValue()
	{
		return new IUnlockPhotoMemoryCollectSystemItem_SetValue
		{
			Type = Type,
			Id = Id
		};
	}
}
