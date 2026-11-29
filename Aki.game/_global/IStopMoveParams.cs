public class IStopMoveParams : IActionParamMap
{
	public int SplineId { get; set; }

	public string Context { get; set; }

	public EStopMoveMethod? Method { get; set; }
}
