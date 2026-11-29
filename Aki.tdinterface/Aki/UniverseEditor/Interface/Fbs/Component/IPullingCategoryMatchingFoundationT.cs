using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPullingCategoryMatchingFoundationT
{
	public EPullingFoundation Type { get; set; }

	public int InitMatchEntity { get; set; }

	public List<ICategoryMatchingConfigBaseT> MatchingConfigs { get; set; }

	public byte NullMask { get; set; }

	public IPullingCategoryMatchingFoundationT()
	{
		Type = EPullingFoundation.CategoryMatching;
		InitMatchEntity = 0;
		MatchingConfigs = null;
		NullMask = 0;
	}
}
