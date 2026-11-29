using CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay;
using CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

public interface IGameplayLogicContext
{
	DropCatchGameplayProxy GetProxy();

	DropCatchGameplayTimeMgr GetGameplayTimeMgr();

	DropCatchGameplayRoleMgr GetGameplayRoleMgr();

	DropCatchGameplayDropItemMgr GetGameplayDropItemMgr();

	DropCatchGameplayCollisionMgr GetGameplayCollisionMgr();

	DropCatchGameplayCommandMgr GetGameplayCommandMgr();

	DropCatchGameplayInputMgr GetGameplayInputMgr();

	DropCatchGameplayModifierMgr GetGameplayModifierMgr();

	IDropCatchGameplayArea GetGameplayArea();

	DropCatchGameplayAttribute GetAddScoreRateAttr();

	DropCatchGameplayAttribute GetEnergyGetRateAttr();

	void UseRoleSkill();
}
