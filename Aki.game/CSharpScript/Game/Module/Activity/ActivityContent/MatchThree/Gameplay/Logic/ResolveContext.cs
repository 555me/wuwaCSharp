using System.Collections.Generic;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Jobs;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Logic;

public class ResolveContext
{
	public readonly SolvedData Solved = new SolvedData();

	public EResolvePhase Phase;

	public List<IJob>? FirstSegment;

	public int EliminationSegments;

	public int CascadeSegments;

	public bool IsPlayerTurn;

	public bool TurnSettled;

	public bool MechanicsResolved;

	public readonly List<int> PendingLandedCols = new List<int>();

	public EResolvePhase LandReturnPhase = EResolvePhase.Skill;
}
