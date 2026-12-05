using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ItemFoundation2 : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.ItemFoundation2? FbInstance;

	protected new ItemFoundation2_SetValue? PocoInterface;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual IItemFoundationType Config
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Config;
			}
			return PocoInterface?.Config;
		}
		set
		{
			GetOrCreatePoco().Config = value;
		}
	}

	private ItemFoundation2_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ItemFoundation2 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ItemFoundation2_SetValue());
	}

	public static ItemFoundation2 Create(Aki.TDConfigMgr.Component.Fb.ItemFoundation2? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ItemFoundation2
		{
			FbInstance = instance
		};
	}

	public static ItemFoundation2 CreateFromSetValue(ItemFoundation2_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ItemFoundation2
		{
			PocoInterface = value
		};
	}

	public new ItemFoundation2_SetValue ToSetValue()
	{
		return new ItemFoundation2_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			Config = Config
		};
	}
}
