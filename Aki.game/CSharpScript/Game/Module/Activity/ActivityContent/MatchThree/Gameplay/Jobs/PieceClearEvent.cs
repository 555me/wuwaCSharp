using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Jobs;

public struct PieceClearEvent(GridPosition pos, EPieceType type, EPieceClearReason reason = EPieceClearReason.Matched, int delayMs = 0)
{
	public GridPosition Pos = pos;

	public EPieceType Type = type;

	public EPieceClearReason Reason = reason;

	public int DelayMs = delayMs;

	public GridPosition? TrailFrom = null;

	public EDirectedTrailType DirectedTrail = EDirectedTrailType.None;

	public bool OpensDirectedTrails = false;

	public GridPosition? WaitLandAt = null;

	public GridPosition? WaitDetonationAt = null;

	public bool OpensDetonation = false;

	public int EnergyTrail = 0;

	public ERecycleTrailType RecycleTrail = ERecycleTrailType.None;

	public bool PlayCrossClearAudio = false;

	public EPieceType? SpawnType = null;

	public Piece? SpawnPiece = null;
}
