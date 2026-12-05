using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;

public class GachaSceneView : UiTickViewBase
{
	protected UiCameraHandleData? UiCameraHandleData;

	public GachaSceneView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.CloseGachaSceneView, (Action)CloseViewEvent);
		AfterAddEventListener();
	}

	protected virtual void AfterAddEventListener()
	{
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.CloseGachaSceneView, (Action)CloseViewEvent);
		AfterRemoveEventListener();
	}

	protected virtual void AfterRemoveEventListener()
	{
	}

	protected void CloseViewEvent()
	{
		BindCloseUiScene();
	}

	protected override void OnBeforeShow()
	{
		OnAfterOpenUiScene();
	}

	protected virtual void OnAfterOpenUiScene()
	{
	}

	protected override void OnStart()
	{
		GachaModel.Instance.CanCloseView = false;
		OnAfterInitComponentsData();
	}

	private void BindCloseUiScene()
	{
		AfterCloseUiScene(ret: true);
	}

	private void AfterCloseUiScene(bool ret)
	{
		if (ret)
		{
			OnAfterCloseUiScene();
			GachaModel.Instance.CanCloseView = true;
			if (UiManager.Instance.IsViewShow(ViewInfo.Name))
			{
				CloseMe();
			}
			EventSystem.Instance.Emit(EEventName.AfterCloseGachaScene);
		}
	}

	protected virtual void OnAfterCloseUiScene()
	{
	}

	protected virtual void OnBeforeDestroyImplementImplement()
	{
	}

	protected override void OnBeforeDestroyImplement()
	{
		GachaModel.Instance.CanCloseView = true;
		OnBeforeDestroyImplementImplement();
	}

	protected virtual void OnAfterInitComponentsData()
	{
	}
}
