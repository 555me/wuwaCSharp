using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class INpcStandbyShowFinitely : INpcStandbyShowMode
{
	protected new Aki.TDConfigMgr.Component.Fb.INpcStandbyShowFinitely? FbInstance;

	protected new INpcStandbyShowFinitely_SetValue? PocoInterface;

	private List<Aki.TDConfigMgr.Action.INpcLookAtConfig>? _LookAtConfigsCache;

	private bool _LookAtConfigsInited;

	private List<INpcStandbyShowFinitelyInfo> _MontagesCache;

	private bool _MontagesInited;

	public override ENpcStandbyShowMode Type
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

	public override List<Aki.TDConfigMgr.Action.INpcLookAtConfig>? LookAtConfigs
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

	public virtual ENpcStandbyShowFinitelyPlayMode PlayMode
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PlayMode;
			}
			if (PocoInterface == null)
			{
				return ENpcStandbyShowFinitelyPlayMode.Randomly;
			}
			return PocoInterface.PlayMode;
		}
		set
		{
			GetOrCreatePoco().PlayMode = value;
		}
	}

	public virtual List<INpcStandbyShowFinitelyInfo> Montages
	{
		get
		{
			if (_MontagesInited)
			{
				return _MontagesCache;
			}
			_MontagesInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.INpcStandbyShowFinitelyInfo> montages = FbInstance.Montages;
				if (montages != null)
				{
					_MontagesCache = new List<INpcStandbyShowFinitelyInfo>(montages.Count);
					for (int i = 0; i < montages.Count; i++)
					{
						_MontagesCache.Add(INpcStandbyShowFinitelyInfo.Create(montages[i]));
					}
				}
			}
			else
			{
				_MontagesCache = PocoInterface?.Montages;
			}
			return _MontagesCache;
		}
		set
		{
			GetOrCreatePoco().Montages = value;
			_MontagesInited = false;
		}
	}

	private INpcStandbyShowFinitely_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcStandbyShowFinitely 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcStandbyShowFinitely_SetValue());
	}

	public static INpcStandbyShowFinitely Create(Aki.TDConfigMgr.Component.Fb.INpcStandbyShowFinitely? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcStandbyShowFinitely
		{
			FbInstance = instance
		};
	}

	public static INpcStandbyShowFinitely CreateFromSetValue(INpcStandbyShowFinitely_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcStandbyShowFinitely
		{
			PocoInterface = value
		};
	}

	public new INpcStandbyShowFinitely_SetValue ToSetValue()
	{
		return new INpcStandbyShowFinitely_SetValue
		{
			Type = Type,
			LookAtConfigs = LookAtConfigs,
			PlayMode = PlayMode,
			Montages = Montages
		};
	}
}
