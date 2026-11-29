namespace CSharpScript.Game.Module.WuwaGo.Movement;

public class GridMoveParticipantExecution : IGridMoveParticipantExecution
{
	public required IWuWaGoGridMoveParticipant Participant { get; init; }

	public required IWuWaGoGridRelocationContext Context { get; init; }
}
