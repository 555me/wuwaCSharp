using System;
using Aki.Game.LevelGamePlay.SceneInteractEntityPart.View;
using CSharpScript.Core.Common;
using CSharpScript.Game.LevelGamePlay.LevelPickControl;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.Interaction;
using CSharpScript.Game.NewWorld.Pawn.Component;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class InteractionInputDistribute : InputDistributeSetup
{
	public override bool OnRefresh()
	{
		if (InteractionModel.Instance.IsInteractionTurning || TsInteractionUtils.IsInteractWaitOpenViewName)
		{
			if (InputManager.Instance.IsShowMouseCursor() && Info.Instance.IsInKeyBoard())
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("IsInteractionTurning", InteractionModel.Instance.IsInteractionTurning);
				buffer[1] = ("IsInteractWaitOpenViewName", TsInteractionUtils.IsInteractWaitOpenViewName);
				instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]刷新交互列表输入Tag时,鼠标处于显示状态，并且在键鼠设备", (ReadOnlySpan<(string, object)>)buffer);
				SetInputDistributeTags(new string[3] { "UiInputRoot.MouseInputTag", "UiInputRoot.Navigation", "InteractionRoot" });
			}
			else
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("IsInteractionTurning", InteractionModel.Instance.IsInteractionTurning);
				buffer2[1] = ("IsInteractWaitOpenViewName", TsInteractionUtils.IsInteractWaitOpenViewName);
				instance2.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]刷新交互列表输入Tag时,鼠标处于显示状态，并且不是键鼠设备", (ReadOnlySpan<(string, object)>)buffer2);
				SetInputDistributeTags(new string[2] { "UiInputRoot.Navigation", "InteractionRoot" });
			}
			return true;
		}
		if (InteractionModel.Instance.LockInteractionEntity.HasValue)
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)37, "[InputDistribute]刷新交互列表输入Tag时,处于交互锁定状态", default(ReadOnlySpan<(string, object)>));
			SetInputDistributeTags(new string[3] { "UiInputRoot.MouseInputTag", "UiInputRoot.Navigation", "InteractionRoot" });
			return true;
		}
		int? currentInteractEntityId = InteractionModel.Instance.CurrentInteractEntityId;
		Entity val = EntitySystem.Instance.Get(currentInteractEntityId.GetValueOrDefault());
		PawnInteractNewComponent pawnInteractNewComponent = ((val != null) ? val.GetComponent<PawnInteractNewComponent>() : null);
		if (pawnInteractNewComponent != null && !pawnInteractNewComponent.GetClientCanInteraction())
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]刷新交互列表输入Tag时,当前交互实体在执行交互,禁用热键", default(ReadOnlySpan<(string, object)>));
			SetInputDistributeTags(new string[4] { "FightInputRoot", "UiInputRoot.MouseInputTag", "UiInputRoot.Navigation", "InteractionRoot" });
			return true;
		}
		if (LevelPickInteractController.Instance.InPickInteractModel)
		{
			SetInputDistributeTags(new string[2] { "UiInputRoot.MouseInputTag", "UiInputRoot.Navigation" });
			return true;
		}
		if (!UiManager.Instance.IsViewOpen(EUiViewName.InteractionHintView) && !BattleUiModel.Instance.ExistBattleInteract() && !EntityPartMultiPointViewController.Instance.HasInteractionInput())
		{
			return false;
		}
		if (TsInteractionUtils.IsInteractionOpenView())
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]刷新交互列表输入Tag时,当前通过交互打开了界面", new ReadOnlySpan<(string, object)>(("viewName", (object)TsInteractionUtils.GetCurrentOpenViewName())));
			return false;
		}
		UUIItem layerRootUiItem = UiLayer.Instance.GetLayerRootUiItem(ELayerType.HUD);
		if (layerRootUiItem == null || !layerRootUiItem.bIsUIActive)
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]刷新交互列表输入Tag时,Hud层没有显示", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (InputManager.Instance.IsShowMouseCursor())
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]刷新交互列表输入Tag时,鼠标处于显示状态", default(ReadOnlySpan<(string, object)>));
			SetInputDistributeTags(new string[6] { "FightInputRoot.FightInput.AxisInput.MoveInput", "FightInputRoot.FightInput.AxisInput.CameraInput.CameraRotation", "UiInputRoot.ShortcutKeyTag", "UiInputRoot.MouseInputTag", "UiInputRoot.Navigation", "InteractionRoot" });
			return false;
		}
		if (UiManager.Instance.IsViewOpen(EUiViewName.PhantomExploreView))
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]刷新交互列表输入Tag时,探索轮盘界面在打开中，只允许角色输入，界面快捷键，鼠标输入，界面导航输入", default(ReadOnlySpan<(string, object)>));
			SetInputDistributeTags(new string[4] { "FightInputRoot.FightInput.AxisInput.MoveInput", "UiInputRoot.ShortcutKeyTag", "UiInputRoot.MouseInputTag", "UiInputRoot.Navigation" });
			return true;
		}
		if (Info.Instance.IsInGamepad() || Info.Instance.IsInTouch())
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]刷新交互列表输入Tag时,鼠标处于隐藏状态并且在用手柄或手机输入", default(ReadOnlySpan<(string, object)>));
			SetInputDistributeTags(new string[5] { "FightInputRoot", "UiInputRoot.ShortcutKeyTag", "UiInputRoot.MouseInputTag", "UiInputRoot.Navigation", "InteractionRoot" });
			return true;
		}
		Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]刷新交互列表输入Tag时,鼠标处于隐藏状态", default(ReadOnlySpan<(string, object)>));
		SetInputDistributeTags(new string[7] { "FightInputRoot.FightInput.ActionInput", "FightInputRoot.FightInput.AxisInput.MoveInput", "FightInputRoot.FightInput.AxisInput.CameraInput.CameraRotation", "UiInputRoot.ShortcutKeyTag", "UiInputRoot.MouseInputTag", "UiInputRoot.Navigation", "InteractionRoot" });
		return true;
	}
}
