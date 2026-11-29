using System.Collections.Generic;

public interface IPartConditionResult
{
	bool Satisfied { get; set; }

	List<Vector> PartPositions { get; set; }
}
