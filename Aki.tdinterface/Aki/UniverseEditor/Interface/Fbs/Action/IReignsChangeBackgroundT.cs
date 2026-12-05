namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IReignsChangeBackgroundT
{
	public string Background { get; set; }

	public EReignsBackgroundChangeMode ChangeMode { get; set; }

	public IReignsChangeBackgroundT()
	{
		Background = null;
		ChangeMode = EReignsBackgroundChangeMode.Instant;
	}
}
