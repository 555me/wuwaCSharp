using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.Guarantee.GuaranteeActions;

public class GuaranteeActionStopLevelPlayRoleMontage : GuaranteeActionBase, IGuaranteeActionComparer
{
	public bool IsSameAction(ActionParams? left, ActionParams? right)
	{
		if (left is GuaranteeStopLevelPlayRoleMontageParams guaranteeStopLevelPlayRoleMontageParams && right is GuaranteeStopLevelPlayRoleMontageParams guaranteeStopLevelPlayRoleMontageParams2)
		{
			return guaranteeStopLevelPlayRoleMontageParams.SessionId == guaranteeStopLevelPlayRoleMontageParams2.SessionId;
		}
		return false;
	}

	protected override void OnExecute(ActionParams? @params = null)
	{
		if (@params is GuaranteeStopLevelPlayRoleMontageParams guaranteeStopLevelPlayRoleMontageParams)
		{
			Entity val = EntitySystem.Instance.Get(guaranteeStopLevelPlayRoleMontageParams.EntityId);
			((val != null) ? val.GetComponent<CharacterAnimationComponent>() : null)?.GetLevelPlayRoleMontageIfExist()?.StopBySession(guaranteeStopLevelPlayRoleMontageParams.SessionId, "保底");
		}
	}

	protected override void OnUnregister(ActionParams? @params, GeneralContext? instigatorContext = null)
	{
		GeneralLogicTreeModel.Instance.AddGuaranteeActionsWhenLogicTreeRemove(EGuaranteeAction.StopLevelPlayRoleMontage, @params, instigatorContext);
	}
}
