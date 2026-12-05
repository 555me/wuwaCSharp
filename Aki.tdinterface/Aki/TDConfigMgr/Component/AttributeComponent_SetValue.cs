using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class AttributeComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public int PropertyId;

	public int MonsterPropExtraRateId;

	public int? MonsterPropGrowthId;

	public int Level;

	public int? MoraleLevel;

	public int? HonamiStoryMonsterGrowth;

	public int? FlagChallengeMonsterLevel;

	public int RageModeId;

	public int HardnessModeId;

	public int WorldLevelBonusId;

	public bool? IgnoreFightMusic;

	public IFightMusicsSwitchByTagList? FightMusics;

	public string? FightMusic;

	public bool? FightMusicBanRadioMusic;

	public List<long>? AppendBuffIds;

	public IWorldLevelBonusType WorldLevelBonusType;
}
