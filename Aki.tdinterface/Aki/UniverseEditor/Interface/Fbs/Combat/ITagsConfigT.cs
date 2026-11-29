using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Combat;

public class ITagsConfigT
{
	public List<ITagConfigT> Tags { get; set; }

	public ITagsConfigT()
	{
		Tags = null;
	}
}
