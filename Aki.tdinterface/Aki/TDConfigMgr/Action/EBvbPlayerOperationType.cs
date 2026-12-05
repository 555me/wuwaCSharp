using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[EnumExtensions]
public enum EBvbPlayerOperationType
{
	BvbDeploy,
	BvbEvolution,
	BvbChangeHandCard,
	BvbChangeBoardCard,
	BvbRecycleHandCard,
	BvbRecycleBoardCard,
	BvbEndTurn,
	BvbUseItemCardSkill,
	BvbUseFieldCardSkill,
	BvbSelectCard
}
