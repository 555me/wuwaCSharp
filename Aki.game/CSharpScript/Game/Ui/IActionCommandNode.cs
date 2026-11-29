namespace CSharpScript.Game.Ui;

internal interface IActionCommandNode
{
	EActionCommandType ActionCommand { get; set; }

	bool Processed { get; set; }
}
