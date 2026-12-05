namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class ILevelPlayRewardT
{
	public ELevelPlayRewardType Type { get; set; }

	public ILevelPlayRewardT()
	{
		Type = ELevelPlayRewardType.None;
	}
}
