using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.UiNavigation;

public class KujiLongTimeToTriggerComponent : LongTimeToTriggerComponent
{
	public KujiLongTimeToTriggerComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	private IKujiTearGamepadHandler? GetTearView()
	{
		return (UiManager.Instance.GetViewByName(EUiViewName.SolarSchoolPrizeDrawingTearView) as IKujiTearGamepadHandler) ?? (UiManager.Instance.GetViewByName(EUiViewName.PrizeDrawingTearView) as IKujiTearGamepadHandler);
	}

	protected override void OnHandleLongPressRefresh(float percent)
	{
		GetTearView()?.OnGamepadHold(percent);
	}

	protected override void OnPressAction()
	{
		GetTearView()?.OnGamepadPress();
	}

	protected override void OnReleaseAction()
	{
		GetTearView()?.OnGamepadRelease();
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		IKujiTearGamepadHandler tearView = GetTearView();
		if (tearView == null)
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
		}
		else
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, tearView.GetGamepadCanPress());
		}
	}
}
