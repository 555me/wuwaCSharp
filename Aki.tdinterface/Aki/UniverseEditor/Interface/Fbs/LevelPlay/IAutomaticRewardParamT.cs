namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IAutomaticRewardParamT
{
	public ELevelPlayRewardType Type { get; set; }

	public int RewardId { get; set; }

	public int FirstRewardId { get; set; }

	public byte NullMask { get; set; }

	public IAutomaticRewardParamT()
	{
		Type = ELevelPlayRewardType.None;
		RewardId = 0;
		FirstRewardId = 0;
		NullMask = 0;
	}
}
