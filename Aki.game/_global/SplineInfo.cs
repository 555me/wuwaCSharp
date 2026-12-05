using System.Collections.Generic;
using CSharpScript.Game.LevelGamePlay.Common;

public class SplineInfo
{
	public int SplineId;

	public GameSplineComponent? SplineComp;

	public List<PatrolPoint>? VirtualSplinePoints;

	public List<MoveCharacterConfig>? SegmentsMoveConfig;

	public bool IsLoop;

	public bool IsCircle;
}
