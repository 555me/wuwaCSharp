using System.Collections.Generic;

public interface ICostCombinationData
{
	int CostId { get; set; }

	List<int> Costs { get; set; }

	int Usage { get; set; }
}
