public class WaterfallMoveParams : IWaterfallMoveParams
{
	public int SplineId { get; set; }

	public Vector Direct { get; set; }

	public Vector? ChangeGravity { get; set; }
}
