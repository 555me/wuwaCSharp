namespace CSharpScript.Game.LevelGamePlay.RollBlock;

public enum ERollBlockInitState
{
	None,
	Enter,
	WaitEntitiesCreate,
	WaitSceneItemLoadCompleted,
	HandleBirthEffect,
	WaitGuideGroupFinished,
	WaitGameplayReadyResponse,
	AllCompleted
}
