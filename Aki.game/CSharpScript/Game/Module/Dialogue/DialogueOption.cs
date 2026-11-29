using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Dialogue;

public sealed class DialogueOption
{
	public int Index { get; }

	public ITalkOption Config { get; }

	public DialogueJump? Jump { get; }

	public DialogueOption(int index, ITalkOption config)
	{
		Index = index;
		Config = config;
		Jump = DialogueJump.From(config.Actions);
	}
}
