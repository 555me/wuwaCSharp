using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRecallEntryT
{
	public int RecallId { get; set; }

	public List<int> IncludeGroups { get; set; }

	public List<int> ExcludeGroups { get; set; }

	public IRecallEntryT()
	{
		RecallId = 0;
		IncludeGroups = null;
		ExcludeGroups = null;
	}
}
