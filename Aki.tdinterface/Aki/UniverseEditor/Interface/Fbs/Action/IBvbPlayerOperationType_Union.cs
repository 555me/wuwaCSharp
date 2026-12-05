namespace Aki.UniverseEditor.Interface.Fbs.Action;

public enum IBvbPlayerOperationType_Union : byte
{
	NONE,
	IBvbPlayerOperationType,
	IBvbDeploy,
	IBvbEvolution,
	IBvbChangeHandCard,
	IBvbChangeBoardCard,
	IBvbRecycleHandCard,
	IBvbRecycleBoardCard,
	IBvbUseItemCardSkill,
	IBvbSelectCard,
	IBvbUseFieldCardSkill,
	IBvbEndTurn
}
