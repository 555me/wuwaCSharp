using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Render.Effect.ScreenEffectSystem;

namespace CSharpScript.Game.LevelGamePlay.Guarantee.GuaranteeActions;

public class GuaranteeActionStopEffect : GuaranteeActionBase, IGuaranteeActionComparer
{
	public bool IsSameAction(ActionParams? left, ActionParams? right)
	{
		if (left is IGuaranteeStopEffectParams guaranteeStopEffectParams && right is IGuaranteeStopEffectParams guaranteeStopEffectParams2 && guaranteeStopEffectParams.EffectId == guaranteeStopEffectParams2.EffectId && guaranteeStopEffectParams.ScreenEffectHandle == guaranteeStopEffectParams2.ScreenEffectHandle)
		{
			return guaranteeStopEffectParams.Mp4Name == guaranteeStopEffectParams2.Mp4Name;
		}
		return false;
	}

	protected override void OnExecute(ActionParams? @params = null)
	{
		if (@params is IGuaranteeStopEffectParams { ScreenEffectHandle: var screenEffectHandle } guaranteeStopEffectParams)
		{
			if (screenEffectHandle.HasValue)
			{
				ScreenEffectModel.Instance.EndScreenEffect(guaranteeStopEffectParams.ScreenEffectHandle.Value);
			}
			if (guaranteeStopEffectParams.EffectId.HasValue)
			{
				EffectSystem.Instance.StopEffectById(guaranteeStopEffectParams.EffectId.Value, "[GuaranteeActionStopEffect] 行为树保底销毁特效", immediately: true);
			}
			if (guaranteeStopEffectParams.Mp4Name != null)
			{
				VideoBpController.Instance.RemoveBp();
			}
		}
	}

	protected override void OnClear(ActionParams? @params, GeneralContext? instigatorContext = null)
	{
		if (instigatorContext != null && instigatorContext.Type == EGeneralContextType.GeneralLogicTree)
		{
			long treeIncId = (instigatorContext as GeneralLogicTreeContext).TreeIncId;
			if (!GeneralLogicTreeModel.Instance.GuaranteeActionsWhenLogicTreeRemove.ContainsKey(treeIncId))
			{
				GeneralLogicTreeModel.Instance.GuaranteeActionsWhenLogicTreeRemove[treeIncId] = new List<GuaranteeActionInfo>();
			}
			GeneralLogicTreeModel.Instance.GuaranteeActionsWhenLogicTreeRemove[treeIncId].Add(new GuaranteeActionInfo
			{
				Name = EGuaranteeAction.StopEffect,
				Params = @params
			});
		}
	}
}
