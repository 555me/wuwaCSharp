using System;
using System.Collections.Generic;

public interface ICapabilityConfig
{
	List<int> Tags { get; set; }

	Nullable TickGroup { get; set; }

	int TickGroupOrder { get; set; }

	Nullable InactiveTickGroup { get; set; }

	int? InactiveTickGroupOrder { get; set; }

	List<int> InterruptsTags { get; set; }
}
