namespace Aki.UniverseEditor.Interface.Fbs.Component;

public enum ISpawnMonsterCompleteCondition_Union : byte
{
	NONE,
	ISpawnMonsterCompleteCondition,
	IAllKillCondition,
	IDurationCondition,
	IQuantityRefillCondition
}
