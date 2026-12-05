using System.Collections.Generic;

public class CostCombinationData : ICostCombinationData
{
	public int CostId { get; set; }

	public List<int> Costs { get; set; }

	public int Usage { get; set; }
}
