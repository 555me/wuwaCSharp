public record MechaPartLoadParam
{
	public int PartTypeId { get; init; }

	public int PartId { get; init; }

	public int ChromaId { get; init; }

	public int[]? ZoneColors { get; init; }
}
