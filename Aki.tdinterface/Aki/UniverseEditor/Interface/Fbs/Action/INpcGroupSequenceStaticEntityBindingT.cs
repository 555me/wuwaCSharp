using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class INpcGroupSequenceStaticEntityBindingT
{
	public ENpcGroupSequenceBindingType Type { get; set; }

	public List<int> Actors { get; set; }

	public INpcGroupSequenceStaticEntityBindingT()
	{
		Type = ENpcGroupSequenceBindingType.StaticEntity;
		Actors = null;
	}
}
