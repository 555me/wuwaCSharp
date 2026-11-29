namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IGroupAiModeT
{
	public EGroupAiMode Type { get; set; }

	public IGroupAiModeT()
	{
		Type = EGroupAiMode.Default;
	}
}
