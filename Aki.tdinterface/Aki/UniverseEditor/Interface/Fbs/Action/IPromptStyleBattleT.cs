namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPromptStyleBattleT
{
	public EPromptStyle Type { get; set; }

	public IPromptStyleBattleT()
	{
		Type = EPromptStyle.Default;
	}
}
