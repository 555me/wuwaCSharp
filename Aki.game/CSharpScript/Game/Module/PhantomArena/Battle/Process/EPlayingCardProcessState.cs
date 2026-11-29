namespace CSharpScript.Game.Module.PhantomArena.Battle.Process;

public enum EPlayingCardProcessState
{
	None,
	TimeStart,
	OwnChangeCard,
	BothDrawCard,
	OpponentTimeStart,
	OpponentPlaying,
	GameOverByOpponent,
	OwnTimeStart,
	ShowOwnCoreCard,
	OwnPlaying,
	TimeEnd,
	JumpLoading
}
