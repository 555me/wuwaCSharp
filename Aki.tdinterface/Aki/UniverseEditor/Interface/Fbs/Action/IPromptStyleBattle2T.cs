namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPromptStyleBattle2T
{
	public EPromptStyle Type { get; set; }

	public IPromptStyleBattle2T()
	{
		Type = EPromptStyle.Default;
	}
}
