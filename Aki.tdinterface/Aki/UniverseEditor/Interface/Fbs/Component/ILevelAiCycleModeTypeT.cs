namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ILevelAiCycleModeTypeT
{
	public ELevelAiCycleMode Type { get; set; }

	public ILevelAiCycleModeTypeT()
	{
		Type = ELevelAiCycleMode.Loop;
	}
}
