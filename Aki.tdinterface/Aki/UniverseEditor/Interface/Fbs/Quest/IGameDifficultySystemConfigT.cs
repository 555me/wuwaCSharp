namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IGameDifficultySystemConfigT
{
	public EEnableSystemType Type { get; set; }

	public IGameDifficultySystemConfigT()
	{
		Type = EEnableSystemType.GradingSystem;
	}
}
