using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientModifyTargetTagT
{
	public bool IsAddTag { get; set; }

	public TClientModifyTargetUnion Target { get; set; }

	public List<string> PerformanceTag { get; set; }

	public IClientModifyTargetTagT()
	{
		IsAddTag = false;
		Target = null;
		PerformanceTag = null;
	}
}
