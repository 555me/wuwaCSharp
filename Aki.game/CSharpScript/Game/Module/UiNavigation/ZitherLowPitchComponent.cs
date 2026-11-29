using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.MusicalInstrument;

namespace CSharpScript.Game.Module.UiNavigation;

public class ZitherLowPitchComponent : HotKeyComponent
{
	public ZitherLowPitchComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		GuqinSubController guqinSubController = MusicalInstrumentController.Instance.GetSubController((EInstrumentType)0) as GuqinSubController;
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, guqinSubController != null);
	}

	protected override void OnPress(HotKeyMap config)
	{
		if (MusicalInstrumentController.Instance.GetSubController((EInstrumentType)0) is GuqinSubController guqinSubController)
		{
			guqinSubController.GetView()?.OnGamepadPressPitch(EZitherGamepadPitchType.Low);
		}
	}

	protected override void OnRelease(HotKeyMap config)
	{
		if (MusicalInstrumentController.Instance.GetSubController((EInstrumentType)0) is GuqinSubController guqinSubController)
		{
			guqinSubController.GetView()?.OnGamepadReleasePitch(EZitherGamepadPitchType.Low);
		}
	}
}
