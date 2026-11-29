using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICategoryMatchingFoundation : IItemFoundationType
{
	protected new Aki.TDConfigMgr.Component.Fb.ICategoryMatchingFoundation? FbInstance;

	protected new ICategoryMatchingFoundation_SetValue? PocoInterface;

	private List<ICategoryMatchingConfig> _MatchingConfigsCache;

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

	public virtual int? InitMatchEntity
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InitMatchEntity;
			}
			return PocoInterface?.InitMatchEntity;
		}
		set
		{
			GetOrCreatePoco().InitMatchEntity = value;
		}
	}

	public virtual List<ICategoryMatchingConfig> MatchingConfigs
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
				List<Aki.TDConfigMgr.Component.Fb.ICategoryMatchingConfig> matchingConfigs = FbInstance.MatchingConfigs;
				if (matchingConfigs != null)
				{
					_MatchingConfigsCache = new List<ICategoryMatchingConfig>(matchingConfigs.Count);
					for (int i = 0; i < matchingConfigs.Count; i++)
					{
						_MatchingConfigsCache.Add(ICategoryMatchingConfig.Create(matchingConfigs[i]));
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

	private ICategoryMatchingFoundation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICategoryMatchingFoundation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICategoryMatchingFoundation_SetValue());
	}

	public static ICategoryMatchingFoundation Create(Aki.TDConfigMgr.Component.Fb.ICategoryMatchingFoundation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICategoryMatchingFoundation
		{
			FbInstance = instance
		};
	}

	public static ICategoryMatchingFoundation CreateFromSetValue(ICategoryMatchingFoundation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICategoryMatchingFoundation
		{
			PocoInterface = value
		};
	}

	public new ICategoryMatchingFoundation_SetValue ToSetValue()
	{
		return new ICategoryMatchingFoundation_SetValue
		{
			Type = Type,
			InitMatchEntity = InitMatchEntity,
			MatchingConfigs = MatchingConfigs
		};
	}
}
