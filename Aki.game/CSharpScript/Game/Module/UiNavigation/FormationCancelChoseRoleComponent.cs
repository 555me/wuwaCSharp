using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class FormationCancelChoseRoleComponent : HotKeyComponent
{
	public FormationCancelChoseRoleComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
		FormationViewDragController.AddCustomShieldHotKeyComponentSetData(HotKeyMapIndex);
	}

	protected override void OnPress(HotKeyMap config)
	{
		if (FormationViewDragController.GamePadSelectModel)
		{
			FormationViewDragController.Instance.CancelDrag();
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
			else if (!FormationViewDragController.GetDragItemUiActive())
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
