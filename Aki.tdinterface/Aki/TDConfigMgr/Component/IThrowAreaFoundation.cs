using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IThrowAreaFoundation : IItemFoundationType
{
	protected new Aki.TDConfigMgr.Component.Fb.IThrowAreaFoundation? FbInstance;

	protected new IThrowAreaFoundation_SetValue? PocoInterface;

	private List<IThrowAreaMatchingConfig> _MatchingConfigsCache;

	private bool _MatchingConfigsInited;

	public override EItemFoundation Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EItemFoundation.CategoryMatching;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<IThrowAreaMatchingConfig> MatchingConfigs
	{
		get
		{
			if (_MatchingConfigsInited)
			{
				return _MatchingConfigsCache;
			}
			_MatchingConfigsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IThrowAreaMatchingConfig> matchingConfigs = FbInstance.MatchingConfigs;
				if (matchingConfigs != null)
				{
					_MatchingConfigsCache = new List<IThrowAreaMatchingConfig>(matchingConfigs.Count);
					for (int i = 0; i < matchingConfigs.Count; i++)
					{
						_MatchingConfigsCache.Add(IThrowAreaMatchingConfig.Create(matchingConfigs[i]));
					}
				}
			}
			else
			{
				_MatchingConfigsCache = PocoInterface?.MatchingConfigs;
			}
			return _MatchingConfigsCache;
		}
		set
		{
			GetOrCreatePoco().MatchingConfigs = value;
			_MatchingConfigsInited = false;
		}
	}

	private IThrowAreaFoundation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IThrowAreaFoundation_SetValue());
	}

	public static IThrowAreaFoundation Create(Aki.TDConfigMgr.Component.Fb.IThrowAreaFoundation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IThrowAreaFoundation
		{
			FbInstance = instance
		};
	}

	public static IThrowAreaFoundation CreateFromSetValue(IThrowAreaFoundation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IThrowAreaFoundation
		{
			PocoInterface = value
		};
	}

	public new IThrowAreaFoundation_SetValue ToSetValue()
	{
		return new IThrowAreaFoundation_SetValue
		{
			Type = Type,
			MatchingConfigs = MatchingConfigs
		};
	}
}
