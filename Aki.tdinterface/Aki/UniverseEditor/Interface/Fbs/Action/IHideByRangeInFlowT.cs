using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Shape;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHideByRangeInFlowT
{
	public ETriggerShape Type { get; set; }

	public IVectorInfoT Center { get; set; }

	public int Radius { get; set; }

	public List<int> EntityIds { get; set; }

	public bool IsCleanSimpleNpc { get; set; }

	public bool IsCleanPasserByNpc { get; set; }

	public byte NullMask { get; set; }

	public IHideByRangeInFlowT()
	{
		Type = ETriggerShape.Box;
		Center = null;
		Radius = 0;
		EntityIds = null;
		IsCleanSimpleNpc = false;
		IsCleanPasserByNpc = false;
		NullMask = 0;
	}
}
