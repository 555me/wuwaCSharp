using System.Collections.Generic;

public class PhantomSortMetric
{
	public bool HasRecommendMainProp;

	public bool HasRecommendSubProp;

	public int MainPropUsage;

	public int SubPropUsage;

	public List<(int AddType, int PropId)> SubPropConfigs;
}
