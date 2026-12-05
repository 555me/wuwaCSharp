using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class InhalationAbilityComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.InhalationAbilityComponent? FbInstance;

	protected new InhalationAbilityComponent_SetValue? PocoInterface;

	private List<IInhalationConfig> _InhalationConfigsCache;

	private bool _InhalationConfigsInited;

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

	public virtual List<IInhalationConfig> InhalationConfigs
	{
		get
		{
			if (_InhalationConfigsInited)
			{
				return _InhalationConfigsCache;
			}
			_InhalationConfigsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IInhalationConfig> inhalationConfigs = FbInstance.InhalationConfigs;
				if (inhalationConfigs != null)
				{
					_InhalationConfigsCache = new List<IInhalationConfig>(inhalationConfigs.Count);
					for (int i = 0; i < inhalationConfigs.Count; i++)
					{
						_InhalationConfigsCache.Add(IInhalationConfig.Create(inhalationConfigs[i]));
					}
				}
			}
			else
			{
				_InhalationConfigsCache = PocoInterface?.InhalationConfigs;
			}
			return _InhalationConfigsCache;
		}
		set
		{
			GetOrCreatePoco().InhalationConfigs = value;
			_InhalationConfigsInited = false;
		}
	}

	private InhalationAbilityComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("InhalationAbilityComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new InhalationAbilityComponent_SetValue());
	}

	public static InhalationAbilityComponent Create(Aki.TDConfigMgr.Component.Fb.InhalationAbilityComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new InhalationAbilityComponent
		{
			FbInstance = instance
		};
	}

	public static InhalationAbilityComponent CreateFromSetValue(InhalationAbilityComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new InhalationAbilityComponent
		{
			PocoInterface = value
		};
	}

	public new InhalationAbilityComponent_SetValue ToSetValue()
	{
		return new InhalationAbilityComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			InhalationConfigs = InhalationConfigs
		};
	}
}
