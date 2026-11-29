using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICycleMoveToPointsT
{
	public EMoveSceneItemType Type { get; set; }

	public List<IVectorInfoT> Points { get; set; }

	public bool IsLoop { get; set; }

	public float StopTime { get; set; }

	public TMoveToPointTypeUnion MoveMotion { get; set; }

	public byte NullMask { get; set; }

	public ICycleMoveToPointsT()
	{
		Type = EMoveSceneItemType.MoveToPoint;
		Points = null;
		IsLoop = false;
		StopTime = 0f;
		MoveMotion = null;
		NullMask = 0;
	}
}
