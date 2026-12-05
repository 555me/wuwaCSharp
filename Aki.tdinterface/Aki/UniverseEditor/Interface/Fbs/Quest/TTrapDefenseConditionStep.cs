namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public enum TTrapDefenseConditionStep : byte
{
	NONE,
	ITrapDefenseConditionStepLoadAndRestoreMap,
	ITrapDefenseConditionStepMapChange,
	ITrapDefenseConditionStepPreview,
	ITrapDefenseConditionStepReward,
	ITrapDefenseConditionStepSpawnMonster
}
