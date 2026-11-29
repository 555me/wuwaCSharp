using System;

namespace CSharpScript.Game.Module.Plot;

public class SummaryData
{
	public string Text { get; set; }

	public Action? ConfirmFunc { get; set; }

	public Action? CancelFunc { get; set; }
}
