using System.Collections.Generic;

public class PartConditionResult : IPartConditionResult
{
	public bool Satisfied { get; set; }

	public List<Vector> PartPositions { get; set; } = new List<Vector>();
}
