using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IGroupAiCommunicateRemoveTagT
{
	public EGroupAiCommunicateType Type { get; set; }

	public List<string> Tags { get; set; }

	public IGroupAiCommunicateRemoveTagT()
	{
		Type = EGroupAiCommunicateType.AddTag;
		Tags = null;
	}
}
