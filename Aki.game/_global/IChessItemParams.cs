public interface IChessItemParams
{
	int Id { get; set; }

	long CreatureDataId { get; set; }

	bool RotationIsForward { get; set; }

	int InitPointId { get; set; }
}
