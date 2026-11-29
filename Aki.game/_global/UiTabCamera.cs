using System;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;

public class UiTabCamera : UiTabViewBehavior
{
	private Nullable TabData;

	public void SetTabData(EUiTabViewName tabViewName)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		TabData = DynamicTabConfig.Instance.GetViewTab(tabViewName);
	}

	public override void Init()
	{
	}

	public override void Begin()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		UiDynamicTab value = TabData.Value;
		DynamicTabCamera.PlayTabUiCamera((EUiTabViewName)value.ChildViewName);
		AddEvents();
	}

	public override void ShowFromToggle()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		UiDynamicTab value = TabData.Value;
		EUiTabViewName tabViewName = (EUiTabViewName)value.ChildViewName;
		value = TabData.Value;
		DynamicTabCamera.PlayTabUiCamera(tabViewName, value.BackViewBlendName);
	}

	public override void ShowFromView()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		UiDynamicTab value = TabData.Value;
		DynamicTabCamera.PlayTabUiCamera((EUiTabViewName)value.ChildViewName);
	}

	public override void Hide()
	{
	}

	public override void Destroy()
	{
		TabData = null;
		RemoveEvents();
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnPlayCameraAnimationFinish, (Delegate)new Action<UiCameraDefine.IFinishData>(OnPlayCameraAnimationFinish));
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnPlayCameraAnimationFinish, (Delegate)new Action<UiCameraDefine.IFinishData>(OnPlayCameraAnimationFinish));
	}

	private void OnPlayCameraAnimationFinish(UiCameraDefine.IFinishData finishData)
	{
		DynamicTabCamera.OnPlayCameraAnimationFinished(finishData);
	}
}
