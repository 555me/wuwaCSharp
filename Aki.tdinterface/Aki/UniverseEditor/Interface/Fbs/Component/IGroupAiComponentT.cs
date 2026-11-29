using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IGroupAiComponentT
{
	public bool Disabled { get; set; }

	public List<int> Entities { get; set; }

	public TGroupAiOptionUnion Option { get; set; }

	public List<string> SyncTags { get; set; }

	public byte NullMask { get; set; }

	public IGroupAiComponentT()
	{
		Disabled = false;
		Entities = null;
		Option = null;
		SyncTags = null;
		NullMask = 0;
	}
}
