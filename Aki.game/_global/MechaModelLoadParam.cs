using System.Collections.Generic;

public record MechaModelLoadParam
{
	public int ModelId { get; init; }

	public List<MechaPartLoadParam>? Parts { get; init; }
}
