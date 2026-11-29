namespace CSharpScript.Game.Module.Dialogue;

public readonly struct DialogueChoice
{
	public DialogueItem Item { get; }

	public DialogueOption Option { get; }

	public DialogueChoice(DialogueItem item, DialogueOption option)
	{
		Item = item;
		Option = option;
	}
}
