public class PlanSwitchButtonState : IPlanSwitchButtonState
{
	public bool IsShow { get; set; }

	public string Text { get; set; } = string.Empty;

	public bool IsHighlight { get; set; }
}
