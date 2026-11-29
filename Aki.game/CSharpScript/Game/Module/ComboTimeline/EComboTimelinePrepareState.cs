namespace CSharpScript.Game.Module.ComboTimeline;

public enum EComboTimelinePrepareState
{
	CoveringScreen,
	WaitingBulletClear,
	WaitingSceneReset,
	WaitingTeleport,
	RevealingScreen,
	PlayingIntro,
	Ready,
	Failed
}
