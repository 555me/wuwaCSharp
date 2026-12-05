public interface IWaterfallMoveParams
{
	int SplineId { get; set; }

	Vector Direct { get; set; }

	Vector? ChangeGravity { get; set; }
}
