using System.Collections.Generic;

public interface IBuffGateDesc
{
	(string, List<string>) Desc { get; set; }

	int BuffGateId { get; set; }

	bool IsDropBuffGate { get; set; }
}
