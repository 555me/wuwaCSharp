using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class MonsterGachaBaseComponent : IComponentBase
{
	private IMonsterGachaBaseComponent Instance;

	private List<int> _MonsterEntityIdsCache;

	private bool _MonsterEntityIdsInited;

	private List<IMonsterGachaSlot> _ConfigCache;

	private bool _ConfigInited;

	private List<IMonsterFormation> _FormationCache;

	private bool _FormationInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual List<int> MonsterEntityIds
	{
		get
		{
			if (_MonsterEntityIdsInited)
			{
				return _MonsterEntityIdsCache;
			}
			_MonsterEntityIdsInited = true;
			int monsterEntityIdsLength = Instance.MonsterEntityIdsLength;
			_MonsterEntityIdsCache = new List<int>(monsterEntityIdsLength);
			for (int i = 0; i < monsterEntityIdsLength; i++)
			{
				_MonsterEntityIdsCache.Add(Instance.MonsterEntityIds(i));
			}
			return _MonsterEntityIdsCache;
		}
	}

	public virtual List<IMonsterGachaSlot> Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			int configLength = Instance.ConfigLength;
			_ConfigCache = new List<IMonsterGachaSlot>(configLength);
			for (int i = 0; i < configLength; i++)
			{
				_ConfigCache.Add(IMonsterGachaSlot.Create(Instance.Config(i)));
			}
			return _ConfigCache;
		}
	}

	public virtual List<IMonsterFormation> Formation
	{
		get
		{
			if (_FormationInited)
			{
				return _FormationCache;
			}
			_FormationInited = true;
			int formationLength = Instance.FormationLength;
			_FormationCache = new List<IMonsterFormation>(formationLength);
			for (int i = 0; i < formationLength; i++)
			{
				_FormationCache.Add(IMonsterFormation.Create(Instance.Formation(i)));
			}
			return _FormationCache;
		}
	}

	public static MonsterGachaBaseComponent Create(IMonsterGachaBaseComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new MonsterGachaBaseComponent
		{
			Instance = instance.Value
		};
	}
}
