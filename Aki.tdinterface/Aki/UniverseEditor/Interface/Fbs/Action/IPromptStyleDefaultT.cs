namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPromptStyleDefaultT
{
	public EPromptStyle Type { get; set; }

	public IPromptStyleDefaultT()
	{
		Type = EPromptStyle.Default;
	}
}
