using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class INpcStandbyShowMode
{
	protected Aki.TDConfigMgr.Component.Fb.INpcStandbyShowMode? FbInstance;

	protected INpcStandbyShowMode_SetValue? PocoInterface;

	private List<Aki.TDConfigMgr.Action.INpcLookAtConfig>? _LookAtConfigsCache;

	private bool _LookAtConfigsInited;

	public virtual ENpcStandbyShowMode Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ENpcStandbyShowMode.Finite;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.INpcLookAtConfig>? LookAtConfigs
	{
		get
		{
			if (_LookAtConfigsInited)
			{
				return _LookAtConfigsCache;
			}
			_LookAtConfigsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.INpcLookAtConfig> lookAtConfigs = FbInstance.LookAtConfigs;
				if (lookAtConfigs != null)
				{
					_LookAtConfigsCache = new List<Aki.TDConfigMgr.Action.INpcLookAtConfig>(lookAtConfigs.Count);
					for (int i = 0; i < lookAtConfigs.Count; i++)
					{
						_LookAtConfigsCache.Add(Aki.TDConfigMgr.Action.INpcLookAtConfig.Create(lookAtConfigs[i]));
					}
				}
			}
			else
			{
				_LookAtConfigsCache = PocoInterface?.LookAtConfigs;
			}
			return _LookAtConfigsCache;
		}
		set
		{
			GetOrCreatePoco().LookAtConfigs = value;
			_LookAtConfigsInited = false;
		}
	}

	private INpcStandbyShowMode_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcStandbyShowMode 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcStandbyShowMode_SetValue());
	}

	public static INpcStandbyShowMode Create(Aki.TDConfigMgr.Component.Fb.INpcStandbyShowMode? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcStandbyShowMode
		{
			FbInstance = instance
		};
	}

	public static INpcStandbyShowMode CreateFromSetValue(INpcStandbyShowMode_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcStandbyShowMode
		{
			PocoInterface = value
		};
	}

	public INpcStandbyShowMode_SetValue ToSetValue()
	{
		return new INpcStandbyShowMode_SetValue
		{
			Type = Type,
			LookAtConfigs = LookAtConfigs
		};
	}
}
