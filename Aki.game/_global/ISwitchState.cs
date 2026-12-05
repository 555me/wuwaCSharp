public interface ISwitchState : IActionParamMap
{
	string? TargetStateName { get; set; }

	bool? IsNoTransition { get; set; }

	string? Context { get; set; }
}
