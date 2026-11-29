using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class MonsterGachaBaseComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.MonsterGachaBaseComponent? FbInstance;

	protected new MonsterGachaBaseComponent_SetValue? PocoInterface;

	private List<IMonsterGachaSlot> _ConfigCache;

	private bool _ConfigInited;

	private List<IMonsterFormation> _FormationCache;

	private bool _FormationInited;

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

	public virtual List<int> MonsterEntityIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MonsterEntityIds;
			}
			return PocoInterface?.MonsterEntityIds;
		}
		set
		{
			GetOrCreatePoco().MonsterEntityIds = value;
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
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IMonsterGachaSlot> config = FbInstance.Config;
				if (config != null)
				{
					_ConfigCache = new List<IMonsterGachaSlot>(config.Count);
					for (int i = 0; i < config.Count; i++)
					{
						_ConfigCache.Add(IMonsterGachaSlot.Create(config[i]));
					}
				}
			}
			else
			{
				_ConfigCache = PocoInterface?.Config;
			}
			return _ConfigCache;
		}
		set
		{
			GetOrCreatePoco().Config = value;
			_ConfigInited = false;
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
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IMonsterFormation> formation = FbInstance.Formation;
				if (formation != null)
				{
					_FormationCache = new List<IMonsterFormation>(formation.Count);
					for (int i = 0; i < formation.Count; i++)
					{
						_FormationCache.Add(IMonsterFormation.Create(formation[i]));
					}
				}
			}
			else
			{
				_FormationCache = PocoInterface?.Formation;
			}
			return _FormationCache;
		}
		set
		{
			GetOrCreatePoco().Formation = value;
			_FormationInited = false;
		}
	}

	private MonsterGachaBaseComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("MonsterGachaBaseComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new MonsterGachaBaseComponent_SetValue());
	}

	public static MonsterGachaBaseComponent Create(Aki.TDConfigMgr.Component.Fb.MonsterGachaBaseComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new MonsterGachaBaseComponent
		{
			FbInstance = instance
		};
	}

	public static MonsterGachaBaseComponent CreateFromSetValue(MonsterGachaBaseComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new MonsterGachaBaseComponent
		{
			PocoInterface = value
		};
	}

	public new MonsterGachaBaseComponent_SetValue ToSetValue()
	{
		return new MonsterGachaBaseComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			MonsterEntityIds = MonsterEntityIds,
			Config = Config,
			Formation = Formation
		};
	}
}
