namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IGroupAiCommunicateModeT
{
	public EGroupAiCommunicateType Type { get; set; }

	public IGroupAiCommunicateModeT()
	{
		Type = EGroupAiCommunicateType.AddTag;
	}
}
