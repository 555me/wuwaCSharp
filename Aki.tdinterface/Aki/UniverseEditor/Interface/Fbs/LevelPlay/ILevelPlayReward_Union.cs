namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public enum ILevelPlayReward_Union : byte
{
	NONE,
	ILevelPlayReward,
	INoneRewardParam,
	IAutomaticRewardParam,
	IVariableRewardParam,
	IInteractRewardParam
}
