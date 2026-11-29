using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IPlayerHavingItemCount : IBindingProgressType
{
	protected new Aki.TDConfigMgr.Quest.Fb.IPlayerHavingItemCount? FbInstance;

	protected new IPlayerHavingItemCount_SetValue? PocoInterface;

	public override EBindingProgressType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EBindingProgressType.PlayerHavingItemCount;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int ItemId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ItemId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.ItemId;
		}
		set
		{
			GetOrCreatePoco().ItemId = value;
		}
	}

	private IPlayerHavingItemCount_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPlayerHavingItemCount 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPlayerHavingItemCount_SetValue());
	}

	public static IPlayerHavingItemCount Create(Aki.TDConfigMgr.Quest.Fb.IPlayerHavingItemCount? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlayerHavingItemCount
		{
			FbInstance = instance
		};
	}

	public static IPlayerHavingItemCount CreateFromSetValue(IPlayerHavingItemCount_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlayerHavingItemCount
		{
			PocoInterface = value
		};
	}

	public new IPlayerHavingItemCount_SetValue ToSetValue()
	{
		return new IPlayerHavingItemCount_SetValue
		{
			Type = Type,
			ItemId = ItemId
		};
	}
}
