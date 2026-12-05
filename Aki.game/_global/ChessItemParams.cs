public class ChessItemParams : IChessItemParams
{
	public int Id { get; set; }

	public long CreatureDataId { get; set; }

	public bool RotationIsForward { get; set; }

	public int InitPointId { get; set; }
}
