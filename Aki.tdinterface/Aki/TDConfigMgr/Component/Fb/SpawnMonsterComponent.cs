using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class SpawnMonsterComponent : IComponentBase
{
	private ISpawnMonsterComponent Instance;

	private Aki.TDConfigMgr.Component.ISpawnMonsterStartCondition _ActiveTypeCache;

	private bool _ActiveTypeInited;

	private List<ISpawnMonsterConfig> _SpawnMonsterConfigsCache;

	private bool _SpawnMonsterConfigsInited;

	private ISpawnMonsterConstraintAnnularSector? _SpawnMonsterConstraintTypeCache;

	private bool _SpawnMonsterConstraintTypeInited;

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

	public virtual Aki.TDConfigMgr.Component.ISpawnMonsterStartCondition ActiveType
	{
		get
		{
			if (_ActiveTypeInited)
			{
				return _ActiveTypeCache;
			}
			_ActiveTypeInited = true;
			_ActiveTypeCache = ComponentReadHelper.ReadSpawnMonsterComponent_ActiveType(Instance);
			return _ActiveTypeCache;
		}
	}

	public virtual List<ISpawnMonsterConfig> SpawnMonsterConfigs
	{
		get
		{
			if (_SpawnMonsterConfigsInited)
			{
				return _SpawnMonsterConfigsCache;
			}
			_SpawnMonsterConfigsInited = true;
			int spawnMonsterConfigsLength = Instance.SpawnMonsterConfigsLength;
			_SpawnMonsterConfigsCache = new List<ISpawnMonsterConfig>(spawnMonsterConfigsLength);
			for (int i = 0; i < spawnMonsterConfigsLength; i++)
			{
				_SpawnMonsterConfigsCache.Add(ISpawnMonsterConfig.Create(Instance.SpawnMonsterConfigs(i)));
			}
			return _SpawnMonsterConfigsCache;
		}
	}

	public virtual bool? IssharedHatred
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.IssharedHatred;
		}
	}

	public virtual ISpawnMonsterConstraintAnnularSector? SpawnMonsterConstraintType
	{
		get
		{
			if (_SpawnMonsterConstraintTypeInited)
			{
				return _SpawnMonsterConstraintTypeCache;
			}
			_SpawnMonsterConstraintTypeInited = true;
			_SpawnMonsterConstraintTypeCache = ISpawnMonsterConstraintAnnularSector.Create(Instance.SpawnMonsterConstraintType);
			return _SpawnMonsterConstraintTypeCache;
		}
	}

	public static SpawnMonsterComponent Create(ISpawnMonsterComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SpawnMonsterComponent
		{
			Instance = instance.Value
		};
	}
}
