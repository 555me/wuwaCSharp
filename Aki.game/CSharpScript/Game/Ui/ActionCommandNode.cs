namespace CSharpScript.Game.Ui;

internal class ActionCommandNode : IActionCommandNode
{
	public EActionCommandType ActionCommand { get; set; }

	public bool Processed { get; set; }
}
