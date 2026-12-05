using System;
using System.Collections.Generic;

public class CapabilityConfig : ICapabilityConfig
{
	public required List<int> Tags { get; set; }

	public Nullable TickGroup { get; set; }

	public required int TickGroupOrder { get; set; }

	public Nullable InactiveTickGroup { get; set; }

	public int? InactiveTickGroupOrder { get; set; }

	public required List<int> InterruptsTags { get; set; }
}
