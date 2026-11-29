namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IEnableSystemConfigT
{
	public EEnableSystemType Type { get; set; }

	public IEnableSystemConfigT()
	{
		Type = EEnableSystemType.GradingSystem;
	}
}
