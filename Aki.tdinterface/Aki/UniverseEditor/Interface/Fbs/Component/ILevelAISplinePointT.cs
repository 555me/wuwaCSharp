using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Match;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ILevelAISplinePointT
{
	public IVectorInfoT Position { get; set; }

	public IVectorInfoT ArriveTangent { get; set; }

	public IVectorInfoT LeaveTangent { get; set; }

	public ESplineLine LineType { get; set; }

	public IVectorInfoT Rotation { get; set; }

	public EPatrolMoveState MoveState { get; set; }

	public ECharPositionStateType CharPositionState { get; set; }

	public int MoveSpeed { get; set; }

	public List<IActionInfoT> Actions { get; set; }

	public bool IsEnableIk { get; set; }

	public ILevelAiPointOffsetConfigT PointOffsetConfig { get; set; }

	public byte NullMask { get; set; }

	public ILevelAISplinePointT()
	{
		Position = null;
		ArriveTangent = null;
		LeaveTangent = null;
		LineType = ESplineLine.Linear;
		Rotation = null;
		MoveState = EPatrolMoveState.None;
		CharPositionState = ECharPositionStateType.Ground;
		MoveSpeed = 0;
		Actions = null;
		IsEnableIk = false;
		PointOffsetConfig = null;
		NullMask = 0;
	}
}
