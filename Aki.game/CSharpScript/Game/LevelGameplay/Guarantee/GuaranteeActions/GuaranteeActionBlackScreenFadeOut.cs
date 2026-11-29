using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.Plot;

namespace CSharpScript.Game.LevelGamePlay.Guarantee.GuaranteeActions;

public class GuaranteeActionBlackScreenFadeOut : GuaranteeActionBase
{
	protected override void OnExecute(ActionParams? @params = null)
	{
		if (BlackScreenFadeController.Instance.NeedGuarantee)
		{
			if (@params is IGuaranteeFadeInParams { KeepFadeAfterTreeRollBack: var keepFadeAfterTreeRollBack } && keepFadeAfterTreeRollBack == true)
			{
				GuaranteeContext? context = Context;
				if (context != null && context.GuaranteeReason == EGuaranteeReason.TreeRollback)
				{
					return;
				}
			}
			Log.Instance.Info((ELogModule)122, (ELogAuthor)46, "保底黑幕结束", default(ReadOnlySpan<(string, object)>));
			FadeBackgroundController.Instance.CloseFadeBackground();
			PlotModel.Instance.IsFadeIn = false;
			Global.CharacterCameraManager.FadeAmount = 0f;
			LevelLoadingController.Instance.CloseLoading(ELoadingReason.Common, "GuaranteeActionBlackScreenFadeOut", () =>
			{
				LoadingModel.Instance.ScreenEffect = EScreenEffectType.ScreenEffectNone;
			}, 1f);
		}
		else
		{
			Log.Instance.Info((ELogModule)122, (ELogAuthor)46, "执行到了保底黑幕结束,但因为不需要保底被return", default(ReadOnlySpan<(string, object)>));
		}
	}

	protected override void OnUnregister(ActionParams? @params = null, GeneralContext? instigatorContext = null)
	{
		if (instigatorContext is GeneralLogicTreeContext && instigatorContext is GeneralLogicTreeContext { TreeIncId: not 0L } generalLogicTreeContext && GeneralLogicTreeModel.Instance != null)
		{
			BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(generalLogicTreeContext.TreeIncId);
			if (behaviorTree != null && behaviorTree.GetRollbackPoint() == 0)
			{
				return;
			}
		}
		if (@params is IGuaranteeFadeInParams { KeepFadeAfterTreeRollBack: var keepFadeAfterTreeRollBack } && keepFadeAfterTreeRollBack == true && GeneralLogicTreeModel.Instance != null)
		{
			GeneralLogicTreeModel.Instance.AddGuaranteeActionsWhenLogicTreeRemove(EGuaranteeAction.ActionBlackScreenFadeOut, @params, instigatorContext);
		}
	}
}
