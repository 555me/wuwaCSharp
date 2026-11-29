namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ILevelAiCycleLooplyT
{
	public ELevelAiCycleMode Type { get; set; }

	public bool IsCircle { get; set; }

	public ILevelAiCycleLooplyT()
	{
		Type = ELevelAiCycleMode.Loop;
		IsCircle = false;
	}
}
