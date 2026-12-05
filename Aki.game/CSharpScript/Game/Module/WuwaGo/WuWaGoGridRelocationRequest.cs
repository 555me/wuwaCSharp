using System.Collections.Generic;
using CSharpScript.Game.Module.WuwaGo.Model;
using CSharpScript.Game.Module.WuwaGo.Movement;

namespace CSharpScript.Game.Module.WuwaGo;

public class WuWaGoGridRelocationRequest : IWuWaGoGridRelocationRequest, IWuWaGoGridRelocationContext
{
	public required WuWaGoGrid Grid { get; init; }

	public required Vector StartCoordinate { get; init; }

	public required Vector TargetCoordinate { get; init; }

	public required WuWaGoGridController GridController { get; init; }

	public required string OldKey { get; init; }

	public required string TargetKey { get; init; }

	public required IReadOnlyList<IWuWaGoGridMoveParticipant> Participants { get; init; }
}
