public class ChessboardPointParams : IChessboardPointParams
{
	public int Id { get; set; }

	public Vector Location { get; set; }

	public Rotator Rotation { get; set; }

	public Rotator? BackwardRotation { get; set; }

	public int SortIndex { get; set; }
}
