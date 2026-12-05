namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPromptStyleBaseT
{
	public EPromptStyle Type { get; set; }

	public IPromptStyleBaseT()
	{
		Type = EPromptStyle.Default;
	}
}
