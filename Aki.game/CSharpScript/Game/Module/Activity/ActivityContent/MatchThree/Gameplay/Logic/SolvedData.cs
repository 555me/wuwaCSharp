using System.Collections.Generic;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Jobs;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Logic;

public class SolvedData
{
	public readonly List<ItemSequence> Sequences = new List<ItemSequence>();

	public readonly List<SpawnSlot> SpecialItemSlots = new List<SpawnSlot>();

	public readonly List<EPieceType> ClearedThisSegment = new List<EPieceType>();

	public int SegmentScore;

	public int SegmentCharge;

	public int SegmentTrailCharge;

	public int MovesDelta;

	public int SegmentTurnGain;

	public bool TrackRecycleCharger;

	public bool TrackRecycleHourglass;

	public int RecycleChargerClearCount;

	public int RecycleHourglassClearCount;

	public int SegmentRecycleChargerClearCount;

	public int SegmentRecycleHourglassClearCount;

	public void BeginSegment()
	{
		ClearedThisSegment.Clear();
		SegmentScore = 0;
		SegmentCharge = 0;
		SegmentTrailCharge = 0;
		SegmentTurnGain = 0;
		SegmentRecycleChargerClearCount = 0;
		SegmentRecycleHourglassClearCount = 0;
	}
}
