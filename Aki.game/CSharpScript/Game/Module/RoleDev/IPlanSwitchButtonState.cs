namespace CSharpScript.Game.Module.RoleDev;

public interface IPlanSwitchButtonState
{
	bool IsShow { get; set; }

	string Text { get; set; }

	bool IsHighlight { get; set; }
}
