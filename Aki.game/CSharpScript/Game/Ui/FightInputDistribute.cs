using System;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.SkillButtonUi;

namespace CSharpScript.Game.Ui;

public class FightInputDistribute : InputDistributeSetup
{
	private void HandleGamepadSwitchInteract()
	{
		if (Info.Instance.IsInGamepad())
		{
			SkillButtonUiModel instance = SkillButtonUiModel.Instance;
			if (instance != null && instance.GamepadData?.SwitchInteractData.IsSwitchInteractOpen == true)
			{
				Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]刷新战斗输入时，手柄开启了优化通用交互功能,添加分发类型 InteractionRootTag", default(ReadOnlySpan<(string, object)>));
				AddInputDistributeTag("InteractionRoot");
			}
		}
	}

	public override bool OnRefresh()
	{
		if (!UiLayer.Instance.UiRootItem.IsUIActiveSelf() && !UiLayer.Instance.WorldSpaceUiRootItem.IsUIActiveSelf())
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]尝试刷新战斗输入时，当任何界面都没显示时，只允许战斗输入", default(ReadOnlySpan<(string, object)>));
			SetInputDistributeTags(new string[1] { "FightInputRoot" });
			HandleGamepadSwitchInteract();
			return true;
		}
		BattleUiOnlyAllowFightInputHandle? onlyAllowFightInputHandle = BattleUiModel.Instance.OnlyAllowFightInputHandle;
		if (onlyAllowFightInputHandle != null && onlyAllowFightInputHandle.GetEnable())
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)17, "[InputDistribute]当前战斗界面处于只允许战斗输入的状态, 设置输入分发Tag为 FightInputRootTag", default(ReadOnlySpan<(string, object)>));
			SetInputDistributeTags(new string[1] { "FightInputRoot" });
			return true;
		}
		EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		object obj;
		if (getCurrentEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterInputComponent>() : null);
		}
		CharacterInputComponent characterInputComponent = (CharacterInputComponent)obj;
		if (characterInputComponent != null && characterInputComponent.IsOnlyAllowFightInput())
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)68, "[InputDistribute]当前角色处于只允许战斗输入的状态, 设置输入分发Tag为 FightInputRootTag", default(ReadOnlySpan<(string, object)>));
			SetInputDistributeTags(new string[1] { "FightInputRoot" });
			return true;
		}
		if (InputManager.Instance.IsShowMouseCursor() && Info.Instance.IsInKeyBoard())
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]刷新战斗输入时，处于键鼠设备并且在显示鼠标，设置输入分发Tag为 UiInputRootTag", default(ReadOnlySpan<(string, object)>));
			SetInputDistributeTag("UiInputRoot");
		}
		else
		{
			SetInputDistributeTags(new string[2] { "FightInputRoot", "UiInputRoot" });
			HandleGamepadSwitchInteract();
		}
		return true;
	}
}
