namespace CSharpScript.Game.Module.WuwaGo.Movement;

internal interface IGridMoveParticipantExecution
{
	IWuWaGoGridMoveParticipant Participant { get; }

	IWuWaGoGridRelocationContext Context { get; }
}
