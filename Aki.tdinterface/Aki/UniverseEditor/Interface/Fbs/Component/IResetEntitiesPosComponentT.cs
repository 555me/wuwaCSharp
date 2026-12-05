using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Shape;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IResetEntitiesPosComponentT
{
	public bool Disabled { get; set; }

	public TTriggerShapeUnion Range { get; set; }

	public List<int> EntityIds { get; set; }

	public byte NullMask { get; set; }

	public IResetEntitiesPosComponentT()
	{
		Disabled = false;
		Range = null;
		EntityIds = null;
		NullMask = 0;
	}
}
