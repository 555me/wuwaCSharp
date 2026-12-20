using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IBindCrossSceneSyncKillMonster
{
	protected Aki.TDConfigMgr.Quest.Fb.IBindCrossSceneSyncKillMonster? FbInstance;

	protected IBindCrossSceneSyncKillMonster_SetValue? PocoInterface;

	private IBindPhantomSuitDrawMonsterMechanism _MechanismTypeCache;

	private bool _MechanismTypeInited;

	public virtual List<int> EntityBundleIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityBundleIds;
			}
			return PocoInterface?.EntityBundleIds;
		}
		set
		{
			GetOrCreatePoco().EntityBundleIds = value;
		}
	}

	public virtual IBindPhantomSuitDrawMonsterMechanism? MechanismType
	{
		get
		{
			if (_MechanismTypeInited)
			{
				return _MechanismTypeCache;
			}
			_MechanismTypeInited = true;
			if (FbInstance != null)
			{
				_MechanismTypeCache = IBindPhantomSuitDrawMonsterMechanism.Create(FbInstance.MechanismType);
			}
			else
			{
				_MechanismTypeCache = PocoInterface?.MechanismType;
			}
			return _MechanismTypeCache;
		}
		set
		{
			GetOrCreatePoco().MechanismType = value;
			_MechanismTypeInited = false;
		}
	}

	private IBindCrossSceneSyncKillMonster_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IBindCrossSceneSyncKillMonster_SetValue());
	}

	public static IBindCrossSceneSyncKillMonster Create(Aki.TDConfigMgr.Quest.Fb.IBindCrossSceneSyncKillMonster? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBindCrossSceneSyncKillMonster
		{
			FbInstance = instance
		};
	}

	public static IBindCrossSceneSyncKillMonster CreateFromSetValue(IBindCrossSceneSyncKillMonster_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBindCrossSceneSyncKillMonster
		{
			PocoInterface = value
		};
	}

	public IBindCrossSceneSyncKillMonster_SetValue ToSetValue()
	{
		return new IBindCrossSceneSyncKillMonster_SetValue
		{
			EntityBundleIds = EntityBundleIds,
			MechanismType = MechanismType
		};
	}
}
