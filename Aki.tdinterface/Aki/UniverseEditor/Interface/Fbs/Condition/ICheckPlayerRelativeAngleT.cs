using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckPlayerRelativeAngleT
{
	public ECondition Type { get; set; }

	public int TargetEntityId { get; set; }

	public IVectorInfoT BaseVector { get; set; }

	public EVectorSpace BaseVectorSpace { get; set; }

	public List<IAngleRangeT> ValidAngleRanges { get; set; }

	public byte NullMask { get; set; }

	public ICheckPlayerRelativeAngleT()
	{
		Type = ECondition.CompareVar;
		TargetEntityId = 0;
		BaseVector = null;
		BaseVectorSpace = EVectorSpace.World;
		ValidAngleRanges = null;
		NullMask = 0;
	}
}
