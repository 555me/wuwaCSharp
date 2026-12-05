using Aki.TDConfigMgr.Action;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.MusicalInstrument;

namespace CSharpScript.Game.Module.UiNavigation;

public class ZitherCameraZoomComponent : HotKeyComponent
{
	public ZitherCameraZoomComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		GuqinSubController guqinSubController = MusicalInstrumentController.Instance.GetSubController((EInstrumentType)0) as GuqinSubController;
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, guqinSubController != null && Info.Instance.IsInGamepad());
	}

	protected override void OnInputAxis(string axisName, float value)
	{
		(MusicalInstrumentController.Instance.GetSubController((EInstrumentType)0) as GuqinSubController)?.OnGamepadCameraZoom(axisName, value);
	}
}
