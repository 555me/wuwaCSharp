using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAttributeComponentT
{
	public bool Disabled { get; set; }

	public int PropertyId { get; set; }

	public int MonsterPropExtraRateId { get; set; }

	public int MonsterPropGrowthId { get; set; }

	public int Level { get; set; }

	public int MoraleLevel { get; set; }

	public int HonamiStoryMonsterGrowth { get; set; }

	public int FlagChallengeMonsterLevel { get; set; }

	public int RageModeId { get; set; }

	public int HardnessModeId { get; set; }

	public int WorldLevelBonusId { get; set; }

	public bool IgnoreFightMusic { get; set; }

	public IFightMusicsSwitchByTagListT FightMusics { get; set; }

	public string FightMusic { get; set; }

	public bool FightMusicBanRadioMusic { get; set; }

	public List<long> AppendBuffIds { get; set; }

	public TWorldLevelBonusUnion WorldLevelBonusType { get; set; }

	public byte NullMask { get; set; }

	public IAttributeComponentT()
	{
		Disabled = false;
		PropertyId = 0;
		MonsterPropExtraRateId = 0;
		MonsterPropGrowthId = 0;
		Level = 0;
		MoraleLevel = 0;
		HonamiStoryMonsterGrowth = 0;
		FlagChallengeMonsterLevel = 0;
		RageModeId = 0;
		HardnessModeId = 0;
		WorldLevelBonusId = 0;
		IgnoreFightMusic = false;
		FightMusics = null;
		FightMusic = null;
		FightMusicBanRadioMusic = false;
		AppendBuffIds = null;
		WorldLevelBonusType = null;
		NullMask = 0;
	}
}
