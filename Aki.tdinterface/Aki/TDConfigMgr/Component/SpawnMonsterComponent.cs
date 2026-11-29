using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class SpawnMonsterComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.SpawnMonsterComponent? FbInstance;

	protected new SpawnMonsterComponent_SetValue? PocoInterface;

	private List<ISpawnMonsterConfig> _SpawnMonsterConfigsCache;

	private bool _SpawnMonsterConfigsInited;

	private ISpawnMonsterConstraintAnnularSector _SpawnMonsterConstraintTypeCache;

	private bool _SpawnMonsterConstraintTypeInited;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual ISpawnMonsterStartCondition ActiveType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ActiveType;
			}
			return PocoInterface?.ActiveType;
		}
		set
		{
			GetOrCreatePoco().ActiveType = value;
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
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.ISpawnMonsterConfig> spawnMonsterConfigs = FbInstance.SpawnMonsterConfigs;
				if (spawnMonsterConfigs != null)
				{
					_SpawnMonsterConfigsCache = new List<ISpawnMonsterConfig>(spawnMonsterConfigs.Count);
					for (int i = 0; i < spawnMonsterConfigs.Count; i++)
					{
						_SpawnMonsterConfigsCache.Add(ISpawnMonsterConfig.Create(spawnMonsterConfigs[i]));
					}
				}
			}
			else
			{
				_SpawnMonsterConfigsCache = PocoInterface?.SpawnMonsterConfigs;
			}
			return _SpawnMonsterConfigsCache;
		}
		set
		{
			GetOrCreatePoco().SpawnMonsterConfigs = value;
			_SpawnMonsterConfigsInited = false;
		}
	}

	public virtual bool? IssharedHatred
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IssharedHatred;
			}
			return PocoInterface?.IssharedHatred;
		}
		set
		{
			GetOrCreatePoco().IssharedHatred = value;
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
			if (FbInstance != null)
			{
				_SpawnMonsterConstraintTypeCache = ISpawnMonsterConstraintAnnularSector.Create(FbInstance.SpawnMonsterConstraintType);
			}
			else
			{
				_SpawnMonsterConstraintTypeCache = PocoInterface?.SpawnMonsterConstraintType;
			}
			return _SpawnMonsterConstraintTypeCache;
		}
		set
		{
			GetOrCreatePoco().SpawnMonsterConstraintType = value;
			_SpawnMonsterConstraintTypeInited = false;
		}
	}

	private SpawnMonsterComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SpawnMonsterComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SpawnMonsterComponent_SetValue());
	}

	public static SpawnMonsterComponent Create(Aki.TDConfigMgr.Component.Fb.SpawnMonsterComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SpawnMonsterComponent
		{
			FbInstance = instance
		};
	}

	public static SpawnMonsterComponent CreateFromSetValue(SpawnMonsterComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SpawnMonsterComponent
		{
			PocoInterface = value
		};
	}

	public new SpawnMonsterComponent_SetValue ToSetValue()
	{
		return new SpawnMonsterComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			ActiveType = ActiveType,
			SpawnMonsterConfigs = SpawnMonsterConfigs,
			IssharedHatred = IssharedHatred,
			SpawnMonsterConstraintType = SpawnMonsterConstraintType
		};
	}
}
