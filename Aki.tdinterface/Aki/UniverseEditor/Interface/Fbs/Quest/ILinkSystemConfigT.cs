namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ILinkSystemConfigT
{
	public EEnableSystemType Type { get; set; }

	public int LinkDataId { get; set; }

	public ILinkSystemConfigT()
	{
		Type = EEnableSystemType.GradingSystem;
		LinkDataId = 0;
	}
}
