using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class AttributeComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.AttributeComponent? FbInstance;

	protected new AttributeComponent_SetValue? PocoInterface;

	private IFightMusicsSwitchByTagList _FightMusicsCache;

	private bool _FightMusicsInited;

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

	public virtual int PropertyId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PropertyId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.PropertyId;
		}
		set
		{
			GetOrCreatePoco().PropertyId = value;
		}
	}

	public virtual int MonsterPropExtraRateId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MonsterPropExtraRateId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MonsterPropExtraRateId;
		}
		set
		{
			GetOrCreatePoco().MonsterPropExtraRateId = value;
		}
	}

	public virtual int? MonsterPropGrowthId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MonsterPropGrowthId;
			}
			return PocoInterface?.MonsterPropGrowthId;
		}
		set
		{
			GetOrCreatePoco().MonsterPropGrowthId = value;
		}
	}

	public virtual int Level
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Level;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Level;
		}
		set
		{
			GetOrCreatePoco().Level = value;
		}
	}

	public virtual int? MoraleLevel
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MoraleLevel;
			}
			return PocoInterface?.MoraleLevel;
		}
		set
		{
			GetOrCreatePoco().MoraleLevel = value;
		}
	}

	public virtual int? HonamiStoryMonsterGrowth
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HonamiStoryMonsterGrowth;
			}
			return PocoInterface?.HonamiStoryMonsterGrowth;
		}
		set
		{
			GetOrCreatePoco().HonamiStoryMonsterGrowth = value;
		}
	}

	public virtual int? FlagChallengeMonsterLevel
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FlagChallengeMonsterLevel;
			}
			return PocoInterface?.FlagChallengeMonsterLevel;
		}
		set
		{
			GetOrCreatePoco().FlagChallengeMonsterLevel = value;
		}
	}

	public virtual int RageModeId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RageModeId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.RageModeId;
		}
		set
		{
			GetOrCreatePoco().RageModeId = value;
		}
	}

	public virtual int HardnessModeId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HardnessModeId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.HardnessModeId;
		}
		set
		{
			GetOrCreatePoco().HardnessModeId = value;
		}
	}

	public virtual int WorldLevelBonusId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.WorldLevelBonusId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.WorldLevelBonusId;
		}
		set
		{
			GetOrCreatePoco().WorldLevelBonusId = value;
		}
	}

	public virtual bool? IgnoreFightMusic
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IgnoreFightMusic;
			}
			return PocoInterface?.IgnoreFightMusic;
		}
		set
		{
			GetOrCreatePoco().IgnoreFightMusic = value;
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
			if (FbInstance != null)
			{
				_FightMusicsCache = IFightMusicsSwitchByTagList.Create(FbInstance.FightMusics);
			}
			else
			{
				_FightMusicsCache = PocoInterface?.FightMusics;
			}
			return _FightMusicsCache;
		}
		set
		{
			GetOrCreatePoco().FightMusics = value;
			_FightMusicsInited = false;
		}
	}

	public virtual string? FightMusic
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FightMusic;
			}
			return PocoInterface?.FightMusic;
		}
		set
		{
			GetOrCreatePoco().FightMusic = value;
		}
	}

	public virtual bool? FightMusicBanRadioMusic
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FightMusicBanRadioMusic;
			}
			return PocoInterface?.FightMusicBanRadioMusic;
		}
		set
		{
			GetOrCreatePoco().FightMusicBanRadioMusic = value;
		}
	}

	public virtual List<long>? AppendBuffIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AppendBuffIds;
			}
			return PocoInterface?.AppendBuffIds;
		}
		set
		{
			GetOrCreatePoco().AppendBuffIds = value;
		}
	}

	public virtual IWorldLevelBonusType WorldLevelBonusType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.WorldLevelBonusType;
			}
			return PocoInterface?.WorldLevelBonusType;
		}
		set
		{
			GetOrCreatePoco().WorldLevelBonusType = value;
		}
	}

	private AttributeComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("AttributeComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new AttributeComponent_SetValue());
	}

	public static AttributeComponent Create(Aki.TDConfigMgr.Component.Fb.AttributeComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new AttributeComponent
		{
			FbInstance = instance
		};
	}

	public static AttributeComponent CreateFromSetValue(AttributeComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new AttributeComponent
		{
			PocoInterface = value
		};
	}

	public new AttributeComponent_SetValue ToSetValue()
	{
		return new AttributeComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			PropertyId = PropertyId,
			MonsterPropExtraRateId = MonsterPropExtraRateId,
			MonsterPropGrowthId = MonsterPropGrowthId,
			Level = Level,
			MoraleLevel = MoraleLevel,
			HonamiStoryMonsterGrowth = HonamiStoryMonsterGrowth,
			FlagChallengeMonsterLevel = FlagChallengeMonsterLevel,
			RageModeId = RageModeId,
			HardnessModeId = HardnessModeId,
			WorldLevelBonusId = WorldLevelBonusId,
			IgnoreFightMusic = IgnoreFightMusic,
			FightMusics = FightMusics,
			FightMusic = FightMusic,
			FightMusicBanRadioMusic = FightMusicBanRadioMusic,
			AppendBuffIds = AppendBuffIds,
			WorldLevelBonusType = WorldLevelBonusType
		};
	}
}
