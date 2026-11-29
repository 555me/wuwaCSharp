using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICategoryMatchingFoundationT
{
	public EItemFoundation Type { get; set; }

	public int InitMatchEntity { get; set; }

	public List<ICategoryMatchingConfigT> MatchingConfigs { get; set; }

	public byte NullMask { get; set; }

	public ICategoryMatchingFoundationT()
	{
		Type = EItemFoundation.CategoryMatching;
		InitMatchEntity = 0;
		MatchingConfigs = null;
		NullMask = 0;
	}
}
