using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class OverrideAbpAnimScheme : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.OverrideAbpAnimScheme? FbInstance;

	protected OverrideAbpAnimScheme_SetValue? PocoInterface;

	private List<IOverrideAbpAnimSchemeConfig> _OverrideConfigsCache;

	private bool _OverrideConfigsInited;

	public virtual List<IOverrideAbpAnimSchemeConfig> OverrideConfigs
	{
		get
		{
			if (_OverrideConfigsInited)
			{
				return _OverrideConfigsCache;
			}
			_OverrideConfigsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.IOverrideAbpAnimSchemeConfig> overrideConfigs = FbInstance.OverrideConfigs;
				if (overrideConfigs != null)
				{
					_OverrideConfigsCache = new List<IOverrideAbpAnimSchemeConfig>(overrideConfigs.Count);
					for (int i = 0; i < overrideConfigs.Count; i++)
					{
						_OverrideConfigsCache.Add(IOverrideAbpAnimSchemeConfig.Create(overrideConfigs[i]));
					}
				}
			}
			else
			{
				_OverrideConfigsCache = PocoInterface?.OverrideConfigs;
			}
			return _OverrideConfigsCache;
		}
		set
		{
			GetOrCreatePoco().OverrideConfigs = value;
			_OverrideConfigsInited = false;
		}
	}

	private OverrideAbpAnimScheme_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("OverrideAbpAnimScheme 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new OverrideAbpAnimScheme_SetValue());
	}

	public static OverrideAbpAnimScheme Create(Aki.TDConfigMgr.Action.Fb.OverrideAbpAnimScheme? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new OverrideAbpAnimScheme
		{
			FbInstance = instance
		};
	}

	public static OverrideAbpAnimScheme CreateFromSetValue(OverrideAbpAnimScheme_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new OverrideAbpAnimScheme
		{
			PocoInterface = value
		};
	}

	public OverrideAbpAnimScheme_SetValue ToSetValue()
	{
		return new OverrideAbpAnimScheme_SetValue
		{
			OverrideConfigs = OverrideConfigs
		};
	}
}
