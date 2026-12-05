using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class FormationChoseRoleComponent : HotKeyComponent
{
	public FormationChoseRoleComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
		FormationViewDragController.AddCustomShieldHotKeyComponentSetData(HotKeyMapIndex);
	}

	protected override void OnPress(HotKeyMap config)
	{
		if (!FormationViewDragController.GamePadSelectModel)
		{
			FormationViewDragController.OnGamePadPress();
		}
	}

	protected override void OnRelease(HotKeyMap config)
	{
		if (FormationViewDragController.DragStartMoveFirstRelease)
		{
			FormationViewDragController.DragStartMoveFirstRelease = false;
		}
		else if (FormationViewDragController.GamePadSelectModel)
		{
			FormationViewDragController.Instance.DragConfirm();
		}
		else
		{
			FormationViewDragController.OnGamePadRelease();
		}
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		string bindButtonTag = GetBindButtonTag();
		if (bindButtonTag != null && !StringUtils.IsEmpty(bindButtonTag))
		{
			TsUiNavigationBehaviorListener focusListener = viewHandle.GetFocusListener();
			if (focusListener == null)
			{
				SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
			}
			else if (!IsLinkListener(((UActorComponent)focusListener).GetOwner()))
			{
				SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
			}
			else
			{
				SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, (focusListener.TagArray?.FindIndex(ref bindButtonTag) ?? (-1)) >= 0);
			}
		}
	}
}
