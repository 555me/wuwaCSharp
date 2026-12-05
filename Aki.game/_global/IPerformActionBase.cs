public interface IPerformActionBase
{
	int Id { get; set; }

	EPerformMode Mode { get; set; }

	EPerformGroup Group { get; set; }

	bool IsValid { get; set; }

	bool IsAtomic { get; }

	bool IsPersistent { get; set; }

	void Execute();

	void Interrupt();
}
