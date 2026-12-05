using System;
using CSharpScript.Core.Common;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

[TickController(0)]
public class PhotographQuickController : ControllerBase
{
	private static PhotographQuickController? _Instance;

	public PhotographQuickModel Model => PhotographQuickModel.Instance;

	public static PhotographQuickController Instance => _Instance;

	protected override bool OnInit()
	{
		OnAddEvents();
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		Reset();
		return true;
	}

	protected override bool OnClear()
	{
		OnRemoveEvents();
		return true;
	}

	protected void OnAddEvents()
	{
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		EventSystem.Instance.Add<int>(EEventName.CharOnRoleDead, OnRoleDead);
		EventSystem.Instance.Add<FGameplayTag>(EEventName.CheckClientEvent, OnCheckClientEvent);
		InputDistributeController.Instance.BindAxis("UiLookUp", OnInputUiLookUp);
		InputDistributeController.Instance.BindAxis("UiTurn", OnInputUiTurn);
	}

	protected void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole));
		EventSystem.Instance.Remove(EEventName.CharOnRoleDead, (Delegate)new Action<int>(OnRoleDead));
		EventSystem.Instance.Remove(EEventName.CheckClientEvent, (Delegate)new Action<FGameplayTag>(OnCheckClientEvent));
		InputDistributeController.Instance.UnBindAxis("UiLookUp", OnInputUiLookUp);
		InputDistributeController.Instance.UnBindAxis("UiTurn", OnInputUiTurn);
	}

	private void OnInputUiLookUp(string axisName, float value, InputIdentification _)
	{
		if (value != 0f)
		{
			PhotoCameraHandler handler = Model.GetHandler();
			if (handler != null && Info.Instance.IsInGamepad() && !UiManager.Instance.IsViewShow(EUiViewName.PhotoSaveView))
			{
				handler.AddPitchInput(0f - value);
			}
		}
	}

	private void OnInputUiTurn(string axisName, float value, InputIdentification _)
	{
		if (value != 0f)
		{
			PhotoCameraHandler handler = Model.GetHandler();
			if (handler != null && Info.Instance.IsInGamepad() && !UiManager.Instance.IsViewShow(EUiViewName.PhotoSaveView))
			{
				handler.AddYawInput(value);
			}
		}
	}

	protected override void OnTick(float delta)
	{
		if (Model.GetHandler() != null)
		{
			Model.GetHandler().ApplyCameraDelta();
		}
	}

	private void OnChangeRole(EntityHandle newEntityHandle, EntityHandle? oldEntityHandle)
	{
		Close();
	}

	private void OnRoleDead(int charId)
	{
		Close();
	}

	public void Close(bool bCloseFromSavePhoto = false)
	{
		Model.ClearHandler();
	}

	public void Reset()
	{
		Model.ClearHandler();
	}

	public void SetFov(float v)
	{
		Model.GetHandler()?.SetFov(v);
	}

	public void InitHandlerForCaptureCollect()
	{
		Model.InitHandlerForCaptureCollect();
	}

	private void OnCheckClientEvent(FGameplayTag tag)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		int num = GameplayTagExtensions.TagId(tag);
		if (num == GameplayTagDefine.EGameplayTagId["功能.功能制作.拍照.拍照并收集物品.开启"])
		{
			if (!UiManager.Instance.IsViewShow(EUiViewName.CaptureCollectView))
			{
				UiManager.Instance.OpenView(EUiViewName.CaptureCollectView);
			}
		}
		else if (num == GameplayTagDefine.EGameplayTagId["功能.功能制作.拍照.拍照并收集物品.关闭"] && UiManager.Instance.IsViewShow(EUiViewName.CaptureCollectView))
		{
			UiManager.Instance.CloseView(EUiViewName.CaptureCollectView);
		}
	}

	public static PhotographQuickController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new PhotographQuickController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PhotographQuickController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
