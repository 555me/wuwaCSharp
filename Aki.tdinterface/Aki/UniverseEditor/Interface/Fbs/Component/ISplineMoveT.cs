using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISplineMoveT
{
	public List<IEntityStateConditionT> StateConditions { get; set; }

	public int Speed { get; set; }

	public int SplineEntityId { get; set; }

	public bool IsCircle { get; set; }

	public bool IsLookDir { get; set; }

	public byte NullMask { get; set; }

	public ISplineMoveT()
	{
		StateConditions = null;
		Speed = 0;
		SplineEntityId = 0;
		IsCircle = false;
		IsLookDir = false;
		NullMask = 0;
	}
}
