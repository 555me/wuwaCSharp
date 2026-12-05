public interface IBuffView
{
	int BuffId { get; set; }

	EPinballBuffType BuffType { get; set; }

	int BuffCount { get; set; }

	int Sort { get; set; }
}
