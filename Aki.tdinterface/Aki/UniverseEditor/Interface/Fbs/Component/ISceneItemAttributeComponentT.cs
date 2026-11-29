using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISceneItemAttributeComponentT
{
	public bool Disabled { get; set; }

	public string AttributeType { get; set; }

	public List<int> DefaultTags { get; set; }

	public byte NullMask { get; set; }

	public ISceneItemAttributeComponentT()
	{
		Disabled = false;
		AttributeType = null;
		DefaultTags = null;
		NullMask = 0;
	}
}
