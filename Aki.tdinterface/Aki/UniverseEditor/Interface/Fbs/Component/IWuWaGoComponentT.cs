using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWuWaGoComponentT
{
	public bool Disabled { get; set; }

	public TWuWaGoEntityDataUnion WuWaGoEntity { get; set; }

	public List<int> OpenAddClientTags { get; set; }

	public byte NullMask { get; set; }

	public IWuWaGoComponentT()
	{
		Disabled = false;
		WuWaGoEntity = null;
		OpenAddClientTags = null;
		NullMask = 0;
	}
}
