public interface IChessboardPointParams
{
	int Id { get; set; }

	Vector Location { get; set; }

	Rotator Rotation { get; set; }

	Rotator? BackwardRotation { get; set; }

	int SortIndex { get; set; }
}
