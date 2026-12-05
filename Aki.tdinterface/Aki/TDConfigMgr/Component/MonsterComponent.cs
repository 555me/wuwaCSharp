using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class MonsterComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.MonsterComponent? FbInstance;

	protected new MonsterComponent_SetValue? PocoInterface;

	private IBossStateViewConfig _BossViewConfigCache;

	private bool _BossViewConfigInited;

	private IMonsterPerformConfig _PerformConfigCache;

	private bool _PerformConfigInited;

	private IMonsterNpcInteractionEnableConfig _EnableMonsterNpcInteractionCache;

	private bool _EnableMonsterNpcInteractionInited;

	private IMonsterCommunicationGroupConfig _MonsterCommunicationGroupCache;

	private bool _MonsterCommunicationGroupInited;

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

	public virtual int FightConfigId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FightConfigId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.FightConfigId;
		}
		set
		{
			GetOrCreatePoco().FightConfigId = value;
		}
	}

	public virtual IBossStateViewConfig? BossViewConfig
	{
		get
		{
			if (_BossViewConfigInited)
			{
				return _BossViewConfigCache;
			}
			_BossViewConfigInited = true;
			if (FbInstance != null)
			{
				_BossViewConfigCache = IBossStateViewConfig.Create(FbInstance.BossViewConfig);
			}
			else
			{
				_BossViewConfigCache = PocoInterface?.BossViewConfig;
			}
			return _BossViewConfigCache;
		}
		set
		{
			GetOrCreatePoco().BossViewConfig = value;
			_BossViewConfigInited = false;
		}
	}

	public virtual List<string>? InitGasTag
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InitGasTag;
			}
			return PocoInterface?.InitGasTag;
		}
		set
		{
			GetOrCreatePoco().InitGasTag = value;
		}
	}

	public virtual int? SpecialHateAndSenseConfig
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SpecialHateAndSenseConfig;
			}
			return PocoInterface?.SpecialHateAndSenseConfig;
		}
		set
		{
			GetOrCreatePoco().SpecialHateAndSenseConfig = value;
		}
	}

	public virtual IMonsterPerformConfig? PerformConfig
	{
		get
		{
			if (_PerformConfigInited)
			{
				return _PerformConfigCache;
			}
			_PerformConfigInited = true;
			if (FbInstance != null)
			{
				_PerformConfigCache = IMonsterPerformConfig.Create(FbInstance.PerformConfig);
			}
			else
			{
				_PerformConfigCache = PocoInterface?.PerformConfig;
			}
			return _PerformConfigCache;
		}
		set
		{
			GetOrCreatePoco().PerformConfig = value;
			_PerformConfigInited = false;
		}
	}

	public virtual List<int>? ShareLifeSubMonsterIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ShareLifeSubMonsterIds;
			}
			return PocoInterface?.ShareLifeSubMonsterIds;
		}
		set
		{
			GetOrCreatePoco().ShareLifeSubMonsterIds = value;
		}
	}

	public virtual int? LifeMaxCustomizationId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LifeMaxCustomizationId;
			}
			return PocoInterface?.LifeMaxCustomizationId;
		}
		set
		{
			GetOrCreatePoco().LifeMaxCustomizationId = value;
		}
	}

	public virtual IMonsterNpcInteractionEnableConfig? EnableMonsterNpcInteraction
	{
		get
		{
			if (_EnableMonsterNpcInteractionInited)
			{
				return _EnableMonsterNpcInteractionCache;
			}
			_EnableMonsterNpcInteractionInited = true;
			if (FbInstance != null)
			{
				_EnableMonsterNpcInteractionCache = IMonsterNpcInteractionEnableConfig.Create(FbInstance.EnableMonsterNpcInteraction);
			}
			else
			{
				_EnableMonsterNpcInteractionCache = PocoInterface?.EnableMonsterNpcInteraction;
			}
			return _EnableMonsterNpcInteractionCache;
		}
		set
		{
			GetOrCreatePoco().EnableMonsterNpcInteraction = value;
			_EnableMonsterNpcInteractionInited = false;
		}
	}

	public virtual List<IMonsterCombatInteractionConfig>? EnableMonsterCombatInteraction
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EnableMonsterCombatInteraction;
			}
			return PocoInterface?.EnableMonsterCombatInteraction;
		}
		set
		{
			GetOrCreatePoco().EnableMonsterCombatInteraction = value;
		}
	}

	public virtual IMonsterCommunicationGroupConfig? MonsterCommunicationGroup
	{
		get
		{
			if (_MonsterCommunicationGroupInited)
			{
				return _MonsterCommunicationGroupCache;
			}
			_MonsterCommunicationGroupInited = true;
			if (FbInstance != null)
			{
				_MonsterCommunicationGroupCache = IMonsterCommunicationGroupConfig.Create(FbInstance.MonsterCommunicationGroup);
			}
			else
			{
				_MonsterCommunicationGroupCache = PocoInterface?.MonsterCommunicationGroup;
			}
			return _MonsterCommunicationGroupCache;
		}
		set
		{
			GetOrCreatePoco().MonsterCommunicationGroup = value;
			_MonsterCommunicationGroupInited = false;
		}
	}

	public virtual List<EExtraMovementAbility>? ExtraMovementAbilities
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ExtraMovementAbilities;
			}
			return PocoInterface?.ExtraMovementAbilities;
		}
		set
		{
			GetOrCreatePoco().ExtraMovementAbilities = value;
		}
	}

	private MonsterComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("MonsterComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new MonsterComponent_SetValue());
	}

	public static MonsterComponent Create(Aki.TDConfigMgr.Component.Fb.MonsterComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new MonsterComponent
		{
			FbInstance = instance
		};
	}

	public static MonsterComponent CreateFromSetValue(MonsterComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new MonsterComponent
		{
			PocoInterface = value
		};
	}

	public new MonsterComponent_SetValue ToSetValue()
	{
		return new MonsterComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			FightConfigId = FightConfigId,
			BossViewConfig = BossViewConfig,
			InitGasTag = InitGasTag,
			SpecialHateAndSenseConfig = SpecialHateAndSenseConfig,
			PerformConfig = PerformConfig,
			ShareLifeSubMonsterIds = ShareLifeSubMonsterIds,
			LifeMaxCustomizationId = LifeMaxCustomizationId,
			EnableMonsterNpcInteraction = EnableMonsterNpcInteraction,
			EnableMonsterCombatInteraction = EnableMonsterCombatInteraction,
			MonsterCommunicationGroup = MonsterCommunicationGroup,
			ExtraMovementAbilities = ExtraMovementAbilities
		};
	}
}
