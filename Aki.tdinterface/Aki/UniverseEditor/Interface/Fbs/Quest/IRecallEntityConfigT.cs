using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRecallEntityConfigT
{
	public List<IRecallEntityGroupT> EntityGroups { get; set; }

	public List<IRecallEntryT> Recalls { get; set; }

	public IRecallEntityConfigT()
	{
		EntityGroups = null;
		Recalls = null;
	}
}
