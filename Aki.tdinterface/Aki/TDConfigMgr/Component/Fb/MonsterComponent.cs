using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class MonsterComponent : IComponentBase
{
	private IMonsterComponent Instance;

	private IBossStateViewConfig? _BossViewConfigCache;

	private bool _BossViewConfigInited;

	private List<string>? _InitGasTagCache;

	private bool _InitGasTagInited;

	private IMonsterPerformConfig? _PerformConfigCache;

	private bool _PerformConfigInited;

	private List<int>? _ShareLifeSubMonsterIdsCache;

	private bool _ShareLifeSubMonsterIdsInited;

	private IMonsterNpcInteractionEnableConfig? _EnableMonsterNpcInteractionCache;

	private bool _EnableMonsterNpcInteractionInited;

	private List<Aki.TDConfigMgr.Component.IMonsterCombatInteractionConfig>? _EnableMonsterCombatInteractionCache;

	private bool _EnableMonsterCombatInteractionInited;

	private IMonsterCommunicationGroupConfig? _MonsterCommunicationGroupCache;

	private bool _MonsterCommunicationGroupInited;

	private List<EExtraMovementAbility>? _ExtraMovementAbilitiesCache;

	private bool _ExtraMovementAbilitiesInited;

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

	public virtual int FightConfigId => Instance.FightConfigId;

	public virtual IBossStateViewConfig? BossViewConfig
	{
		get
		{
			if (_BossViewConfigInited)
			{
				return _BossViewConfigCache;
			}
			_BossViewConfigInited = true;
			_BossViewConfigCache = IBossStateViewConfig.Create(Instance.BossViewConfig);
			return _BossViewConfigCache;
		}
	}

	public virtual List<string>? InitGasTag
	{
		get
		{
			if (_InitGasTagInited)
			{
				return _InitGasTagCache;
			}
			_InitGasTagInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int initGasTagLength = Instance.InitGasTagLength;
			_InitGasTagCache = new List<string>(initGasTagLength);
			for (int i = 0; i < initGasTagLength; i++)
			{
				_InitGasTagCache.Add(Instance.InitGasTag(i));
			}
			return _InitGasTagCache;
		}
	}

	public virtual int? SpecialHateAndSenseConfig
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.SpecialHateAndSenseConfig;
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
			_PerformConfigCache = IMonsterPerformConfig.Create(Instance.PerformConfig);
			return _PerformConfigCache;
		}
	}

	public virtual List<int>? ShareLifeSubMonsterIds
	{
		get
		{
			if (_ShareLifeSubMonsterIdsInited)
			{
				return _ShareLifeSubMonsterIdsCache;
			}
			_ShareLifeSubMonsterIdsInited = true;
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			int shareLifeSubMonsterIdsLength = Instance.ShareLifeSubMonsterIdsLength;
			_ShareLifeSubMonsterIdsCache = new List<int>(shareLifeSubMonsterIdsLength);
			for (int i = 0; i < shareLifeSubMonsterIdsLength; i++)
			{
				_ShareLifeSubMonsterIdsCache.Add(Instance.ShareLifeSubMonsterIds(i));
			}
			return _ShareLifeSubMonsterIdsCache;
		}
	}

	public virtual int? LifeMaxCustomizationId
	{
		get
		{
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			return Instance.LifeMaxCustomizationId;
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
			_EnableMonsterNpcInteractionCache = IMonsterNpcInteractionEnableConfig.Create(Instance.EnableMonsterNpcInteraction);
			return _EnableMonsterNpcInteractionCache;
		}
	}

	public virtual List<Aki.TDConfigMgr.Component.IMonsterCombatInteractionConfig>? EnableMonsterCombatInteraction
	{
		get
		{
			if (_EnableMonsterCombatInteractionInited)
			{
				return _EnableMonsterCombatInteractionCache;
			}
			_EnableMonsterCombatInteractionInited = true;
			if ((Instance.NullMask & 0x20) == 0)
			{
				return null;
			}
			_EnableMonsterCombatInteractionCache = ComponentReadHelper.ReadMonsterComponent_EnableMonsterCombatInteraction(Instance);
			return _EnableMonsterCombatInteractionCache;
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
			_MonsterCommunicationGroupCache = IMonsterCommunicationGroupConfig.Create(Instance.MonsterCommunicationGroup);
			return _MonsterCommunicationGroupCache;
		}
	}

	public virtual List<EExtraMovementAbility>? ExtraMovementAbilities
	{
		get
		{
			if (_ExtraMovementAbilitiesInited)
			{
				return _ExtraMovementAbilitiesCache;
			}
			_ExtraMovementAbilitiesInited = true;
			if ((Instance.NullMask & 0x40) == 0)
			{
				return null;
			}
			int extraMovementAbilitiesLength = Instance.ExtraMovementAbilitiesLength;
			_ExtraMovementAbilitiesCache = new List<EExtraMovementAbility>(extraMovementAbilitiesLength);
			for (int i = 0; i < extraMovementAbilitiesLength; i++)
			{
				_ExtraMovementAbilitiesCache.Add((EExtraMovementAbility)Instance.ExtraMovementAbilities(i));
			}
			return _ExtraMovementAbilitiesCache;
		}
	}

	public static MonsterComponent Create(IMonsterComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new MonsterComponent
		{
			Instance = instance.Value
		};
	}
}
