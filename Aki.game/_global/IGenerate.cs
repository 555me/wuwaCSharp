public interface IGenerate
{
	int BornTrack { get; set; }

	float BornDistance { get; set; }

	EGenerateType GenerateType { get; set; }

	int RefreshId { get; set; }

	int BuffGateBornGroup { get; set; }
}
