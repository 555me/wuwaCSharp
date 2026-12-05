using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class UnlockSystemItem : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.UnlockSystemItem? FbInstance;

	protected UnlockSystemItem_SetValue? PocoInterface;

	public virtual IUnlockSystemItemType SystemOption
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SystemOption;
			}
			return PocoInterface?.SystemOption;
		}
		set
		{
			GetOrCreatePoco().SystemOption = value;
		}
	}

	private UnlockSystemItem_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("UnlockSystemItem 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new UnlockSystemItem_SetValue());
	}

	public static UnlockSystemItem Create(Aki.TDConfigMgr.Action.Fb.UnlockSystemItem? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new UnlockSystemItem
		{
			FbInstance = instance
		};
	}

	public static UnlockSystemItem CreateFromSetValue(UnlockSystemItem_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new UnlockSystemItem
		{
			PocoInterface = value
		};
	}

	public UnlockSystemItem_SetValue ToSetValue()
	{
		return new UnlockSystemItem_SetValue
		{
			SystemOption = SystemOption
		};
	}
}
