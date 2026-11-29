using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IItemLockingConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IItemLockingConfig? FbInstance;

	protected IItemLockingConfig_SetValue? PocoInterface;

	public virtual string EffectPath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EffectPath;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.EffectPath;
		}
		set
		{
			GetOrCreatePoco().EffectPath = value;
		}
	}

	public virtual ETeleControlLockingPerform? TeleControlPerform
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TeleControlPerform;
			}
			return PocoInterface?.TeleControlPerform;
		}
		set
		{
			GetOrCreatePoco().TeleControlPerform = value;
		}
	}

	private IItemLockingConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IItemLockingConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IItemLockingConfig_SetValue());
	}

	public static IItemLockingConfig Create(Aki.TDConfigMgr.Component.Fb.IItemLockingConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IItemLockingConfig
		{
			FbInstance = instance
		};
	}

	public static IItemLockingConfig CreateFromSetValue(IItemLockingConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IItemLockingConfig
		{
			PocoInterface = value
		};
	}

	public IItemLockingConfig_SetValue ToSetValue()
	{
		return new IItemLockingConfig_SetValue
		{
			EffectPath = EffectPath,
			TeleControlPerform = TeleControlPerform
		};
	}
}
