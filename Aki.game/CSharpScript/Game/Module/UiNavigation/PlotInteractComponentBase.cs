using System;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Plot;

namespace CSharpScript.Game.Module.UiNavigation;

public class PlotInteractComponentBase : HotKeyComponent
{
	protected const float ZOOM_RATE = 30f;

	protected const float MOVE_RATE = 0.7f;

	private TsUiNavigationBehaviorListener? Listener;

	public PlotInteractComponentBase(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.PlotEnableControlView, (Delegate)new Action<bool>(PlotEnableControlView));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.PlotEnableControlView, (Delegate)new Action<bool>(PlotEnableControlView));
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		string bindButtonTag = GetBindButtonTag();
		if (!StringUtils.IsEmpty(bindButtonTag))
		{
			TsUiNavigationBehaviorListener activeListenerByTag = viewHandle.GetActiveListenerByTag(bindButtonTag);
			Listener = activeListenerByTag;
			bool flag = Listener?.IsListenerActive() ?? false;
			bool flag2 = PlotModel.Instance.CanControlView && CheckAxisCanInput() && CheckCameraMode();
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, flag & flag2);
		}
	}

	private void PlotEnableControlView(bool isActive)
	{
		bool flag = isActive && CheckAxisCanInput() && CheckCameraMode();
		bool flag2 = Listener?.IsListenerActive() ?? false;
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, flag2 & flag);
	}

	private bool CheckCameraMode()
	{
		return CameraModel.Instance.MainModel.CameraMode == ECustomCameraMode.LockOn;
	}

	protected virtual bool CheckAxisCanInput()
	{
		return true;
	}
}
