public class SwitchState : ISwitchState, IActionParamMap
{
	public string? TargetStateName { get; set; }

	public bool? IsNoTransition { get; set; }

	public string? Context { get; set; }
}
