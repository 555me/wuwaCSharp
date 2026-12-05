using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Jobs;

public struct PieceHitEvent(GridPosition pos, int delayMs)
{
	public GridPosition Pos = pos;

	public int DelayMs = delayMs;

	public GridPosition? TrailFrom = null;

	public EDirectedTrailType DirectedTrail = EDirectedTrailType.None;

	public bool OpensDirectedTrails = false;

	public GridPosition? WaitLandAt = null;

	public GridPosition? WaitDetonationAt = null;

	public bool OpensDetonation = false;

	public int Lives = -1;

	public Piece? StatePiece = null;

	public bool PlayAnim = true;

	public bool PlayCrossClearAudio = false;
}
