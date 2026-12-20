using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class AbilityTransferComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.AbilityTransferComponent? FbInstance;

	protected new AbilityTransferComponent_SetValue? PocoInterface;

	private List<IAbilityTransferStateConfig> _StateConfigsCache;

	private bool _StateConfigsInited;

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

	public virtual List<IAbilityTransferStateConfig> StateConfigs
	{
		get
		{
			if (_StateConfigsInited)
			{
				return _StateConfigsCache;
			}
			_StateConfigsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IAbilityTransferStateConfig> stateConfigs = FbInstance.StateConfigs;
				if (stateConfigs != null)
				{
					_StateConfigsCache = new List<IAbilityTransferStateConfig>(stateConfigs.Count);
					for (int i = 0; i < stateConfigs.Count; i++)
					{
						_StateConfigsCache.Add(IAbilityTransferStateConfig.Create(stateConfigs[i]));
					}
				}
			}
			else
			{
				_StateConfigsCache = PocoInterface?.StateConfigs;
			}
			return _StateConfigsCache;
		}
		set
		{
			GetOrCreatePoco().StateConfigs = value;
			_StateConfigsInited = false;
		}
	}

	private AbilityTransferComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new AbilityTransferComponent_SetValue());
	}

	public static AbilityTransferComponent Create(Aki.TDConfigMgr.Component.Fb.AbilityTransferComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new AbilityTransferComponent
		{
			FbInstance = instance
		};
	}

	public static AbilityTransferComponent CreateFromSetValue(AbilityTransferComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new AbilityTransferComponent
		{
			PocoInterface = value
		};
	}

	public new AbilityTransferComponent_SetValue ToSetValue()
	{
		return new AbilityTransferComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			StateConfigs = StateConfigs
		};
	}
}
