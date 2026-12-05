using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ElementalHolderComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.ElementalHolderComponent? FbInstance;

	protected new ElementalHolderComponent_SetValue? PocoInterface;

	private IElementalAbilityConfig _AbilityConfigCache;

	private bool _AbilityConfigInited;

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

	public virtual IElementalAbilityConfig AbilityConfig
	{
		get
		{
			if (_AbilityConfigInited)
			{
				return _AbilityConfigCache;
			}
			_AbilityConfigInited = true;
			if (FbInstance != null)
			{
				_AbilityConfigCache = IElementalAbilityConfig.Create(FbInstance.AbilityConfig);
			}
			else
			{
				_AbilityConfigCache = PocoInterface?.AbilityConfig;
			}
			return _AbilityConfigCache;
		}
		set
		{
			GetOrCreatePoco().AbilityConfig = value;
			_AbilityConfigInited = false;
		}
	}

	private ElementalHolderComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ElementalHolderComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ElementalHolderComponent_SetValue());
	}

	public static ElementalHolderComponent Create(Aki.TDConfigMgr.Component.Fb.ElementalHolderComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ElementalHolderComponent
		{
			FbInstance = instance
		};
	}

	public static ElementalHolderComponent CreateFromSetValue(ElementalHolderComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ElementalHolderComponent
		{
			PocoInterface = value
		};
	}

	public new ElementalHolderComponent_SetValue ToSetValue()
	{
		return new ElementalHolderComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			AbilityConfig = AbilityConfig
		};
	}
}
