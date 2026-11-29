using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IGroupAiCommunicateAddTagT
{
	public EGroupAiCommunicateType Type { get; set; }

	public List<string> Tags { get; set; }

	public IGroupAiCommunicateAddTagT()
	{
		Type = EGroupAiCommunicateType.AddTag;
		Tags = null;
	}
}
