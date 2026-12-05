using System.Collections.Generic;

public class BuffGateDesc : IBuffGateDesc
{
	public (string, List<string>) Desc { get; set; }

	public int BuffGateId { get; set; }

	public bool IsDropBuffGate { get; set; }
}
