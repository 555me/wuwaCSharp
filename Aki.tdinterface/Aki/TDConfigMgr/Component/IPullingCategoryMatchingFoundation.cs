using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPullingCategoryMatchingFoundation : IPullingFoundationType
{
	protected new Aki.TDConfigMgr.Component.Fb.IPullingCategoryMatchingFoundation? FbInstance;

	protected new IPullingCategoryMatchingFoundation_SetValue? PocoInterface;

	private List<ICategoryMatchingConfigBase> _MatchingConfigsCache;

	private bool _MatchingConfigsInited;

	public override EPullingFoundation Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPullingFoundation.CategoryMatching;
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

	public virtual List<ICategoryMatchingConfigBase> MatchingConfigs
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
				List<Aki.TDConfigMgr.Component.Fb.ICategoryMatchingConfigBase> matchingConfigs = FbInstance.MatchingConfigs;
				if (matchingConfigs != null)
				{
					_MatchingConfigsCache = new List<ICategoryMatchingConfigBase>(matchingConfigs.Count);
					for (int i = 0; i < matchingConfigs.Count; i++)
					{
						_MatchingConfigsCache.Add(ICategoryMatchingConfigBase.Create(matchingConfigs[i]));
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

	private IPullingCategoryMatchingFoundation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPullingCategoryMatchingFoundation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPullingCategoryMatchingFoundation_SetValue());
	}

	public static IPullingCategoryMatchingFoundation Create(Aki.TDConfigMgr.Component.Fb.IPullingCategoryMatchingFoundation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPullingCategoryMatchingFoundation
		{
			FbInstance = instance
		};
	}

	public static IPullingCategoryMatchingFoundation CreateFromSetValue(IPullingCategoryMatchingFoundation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPullingCategoryMatchingFoundation
		{
			PocoInterface = value
		};
	}

	public new IPullingCategoryMatchingFoundation_SetValue ToSetValue()
	{
		return new IPullingCategoryMatchingFoundation_SetValue
		{
			Type = Type,
			InitMatchEntity = InitMatchEntity,
			MatchingConfigs = MatchingConfigs
		};
	}
}
