using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IBindCrossSceneSyncKillMonster
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IBindCrossSceneSyncKillMonster Instance;

	private List<int> _EntityBundleIdsCache;

	private bool _EntityBundleIdsInited;

	private IBindPhantomSuitDrawMonsterMechanism? _MechanismTypeCache;

	private bool _MechanismTypeInited;

	public virtual List<int> EntityBundleIds
	{
		get
		{
			if (_EntityBundleIdsInited)
			{
				return _EntityBundleIdsCache;
			}
			_EntityBundleIdsInited = true;
			int entityBundleIdsLength = Instance.EntityBundleIdsLength;
			_EntityBundleIdsCache = new List<int>(entityBundleIdsLength);
			for (int i = 0; i < entityBundleIdsLength; i++)
			{
				_EntityBundleIdsCache.Add(Instance.EntityBundleIds(i));
			}
			return _EntityBundleIdsCache;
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
			_MechanismTypeCache = IBindPhantomSuitDrawMonsterMechanism.Create(Instance.MechanismType);
			return _MechanismTypeCache;
		}
	}

	public static IBindCrossSceneSyncKillMonster Create(Aki.UniverseEditor.Interface.Fbs.Quest.IBindCrossSceneSyncKillMonster? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBindCrossSceneSyncKillMonster
		{
			Instance = instance.Value
		};
	}
}
