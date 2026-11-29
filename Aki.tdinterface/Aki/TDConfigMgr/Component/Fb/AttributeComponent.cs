using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class AttributeComponent : IComponentBase
{
	private IAttributeComponent Instance;

	private IFightMusicsSwitchByTagList? _FightMusicsCache;

	private bool _FightMusicsInited;

	private List<long>? _AppendBuffIdsCache;

	private bool _AppendBuffIdsInited;

	private Aki.TDConfigMgr.Component.IWorldLevelBonusType _WorldLevelBonusTypeCache;

	private bool _WorldLevelBonusTypeInited;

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

	public virtual int PropertyId => Instance.PropertyId;

	public virtual int MonsterPropExtraRateId => Instance.MonsterPropExtraRateId;

	public virtual int? MonsterPropGrowthId
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.MonsterPropGrowthId;
		}
	}

	public virtual int Level => Instance.Level;

	public virtual int? MoraleLevel
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.MoraleLevel;
		}
	}

	public virtual int? HonamiStoryMonsterGrowth
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.HonamiStoryMonsterGrowth;
		}
	}

	public virtual int? FlagChallengeMonsterLevel
	{
		get
		{
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			return Instance.FlagChallengeMonsterLevel;
		}
	}

	public virtual int RageModeId => Instance.RageModeId;

	public virtual int HardnessModeId => Instance.HardnessModeId;

	public virtual int WorldLevelBonusId => Instance.WorldLevelBonusId;

	public virtual bool? IgnoreFightMusic
	{
		get
		{
			if ((Instance.NullMask & 0x20) == 0)
			{
				return null;
			}
			return Instance.IgnoreFightMusic;
		}
	}

	public virtual IFightMusicsSwitchByTagList? FightMusics
	{
		get
		{
			if (_FightMusicsInited)
			{
				return _FightMusicsCache;
			}
			_FightMusicsInited = true;
			_FightMusicsCache = IFightMusicsSwitchByTagList.Create(Instance.FightMusics);
			return _FightMusicsCache;
		}
	}

	public virtual string? FightMusic => Instance.FightMusic;

	public virtual bool? FightMusicBanRadioMusic
	{
		get
		{
			if ((Instance.NullMask & 0x40) == 0)
			{
				return null;
			}
			return Instance.FightMusicBanRadioMusic;
		}
	}

	public virtual List<long>? AppendBuffIds
	{
		get
		{
			if (_AppendBuffIdsInited)
			{
				return _AppendBuffIdsCache;
			}
			_AppendBuffIdsInited = true;
			if ((Instance.NullMask & 0x80) == 0)
			{
				return null;
			}
			int appendBuffIdsLength = Instance.AppendBuffIdsLength;
			_AppendBuffIdsCache = new List<long>(appendBuffIdsLength);
			for (int i = 0; i < appendBuffIdsLength; i++)
			{
				_AppendBuffIdsCache.Add(Instance.AppendBuffIds(i));
			}
			return _AppendBuffIdsCache;
		}
	}

	public virtual Aki.TDConfigMgr.Component.IWorldLevelBonusType WorldLevelBonusType
	{
		get
		{
			if (_WorldLevelBonusTypeInited)
			{
				return _WorldLevelBonusTypeCache;
			}
			_WorldLevelBonusTypeInited = true;
			_WorldLevelBonusTypeCache = ComponentReadHelper.ReadAttributeComponent_WorldLevelBonusType(Instance);
			return _WorldLevelBonusTypeCache;
		}
	}

	public static AttributeComponent Create(IAttributeComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new AttributeComponent
		{
			Instance = instance.Value
		};
	}
}
