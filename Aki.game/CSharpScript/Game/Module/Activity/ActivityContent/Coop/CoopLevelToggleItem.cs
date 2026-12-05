using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Coop;

public class CoopLevelToggleItem : UiPanelBase
{
	public CoopLevelData? Data;

	private Action<CoopLevelData>? OnClickTogCallBack;

	private Func<int, bool>? CanExecuteChangeFuncField;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickTogSelf)) };
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
		EventSystem.Instance.Add<int>(EEventName.OnCoopLevelToggleClick, HandleSelected);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnCoopLevelToggleClick, (Delegate)new Action<int>(HandleSelected));
	}

	public void SetClickCallBack(Action<CoopLevelData> func)
	{
		OnClickTogCallBack = func;
	}

	public void SetCanExecuteChangeFunc(Func<int, bool> func)
	{
		CanExecuteChangeFuncField = func;
	}

	private void OnClickTogSelf(EToggleState _)
	{
		if (OnClickTogCallBack != null)
		{
			OnClickTogCallBack(Data);
		}
	}

	private bool CanExecuteChange()
	{
		if (CanExecuteChangeFuncField != null)
		{
			return CanExecuteChangeFuncField(Data.Level);
		}
		return false;
	}

	public void Refresh(CoopLevelData data)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		Nullable coopConfigById = CoopConfig.Instance.GetCoopConfigById(data.LevelId);
		UpdateStatus(data.State);
		GetItem(6).SetUIActive(data.State == ECoopLevelStatus.Reward);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(5);
		object textStringId;
		if (!coopConfigById.HasValue)
		{
			textStringId = null;
		}
		else
		{
			CoopRoleLevel valueOrDefault = coopConfigById.GetValueOrDefault();
			textStringId = valueOrDefault.EventTitle;
		}
		instance.TrySetLocalTextNew(text, (string?)textStringId);
	}

	public void UpdateStatus(ECoopLevelStatus state)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		GetItem(10).SetUIActive(false);
		switch (state)
		{
		case ECoopLevelStatus.Lock:
			GetItem(3).SetUIActive(true);
			GetItem(4).SetUIActive(false);
			GetItem(7).SetUIActive(false);
			GetItem(8).SetUIActive(true);
			GetItem(9).SetUIActive(false);
			GetText(5).SetFontOutlineColor(FColor.FromHex("4836a0"));
			break;
		case ECoopLevelStatus.Doing:
			GetItem(3).SetUIActive(true);
			GetItem(4).SetUIActive(false);
			GetItem(7).SetUIActive(true);
			GetItem(8).SetUIActive(false);
			GetItem(9).SetUIActive(false);
			GetItem(10).SetUIActive(Data.IsShowDoingNew);
			GetText(5).SetFontOutlineColor(FColor.FromHex("4836a0"));
			break;
		case ECoopLevelStatus.Reward:
			GetItem(3).SetUIActive(false);
			GetItem(4).SetUIActive(true);
			GetItem(7).SetUIActive(false);
			GetItem(8).SetUIActive(false);
			GetItem(9).SetUIActive(true);
			GetText(5).SetFontOutlineColor(FColor.FromHex("52402c"));
			break;
		case ECoopLevelStatus.Done:
			GetItem(3).SetUIActive(false);
			GetItem(4).SetUIActive(true);
			GetItem(7).SetUIActive(false);
			GetItem(8).SetUIActive(false);
			GetItem(9).SetUIActive(true);
			GetText(5).SetFontOutlineColor(FColor.FromHex("52402c"));
			break;
		}
	}

	public void UnSelected()
	{
		SetToggleState(state: false);
	}

	private void HandleSelected(int id)
	{
		CoopLevelData? data = Data;
		if (data != null && data.LevelId == id)
		{
			OnSelected();
			UiNavigationNewController.Instance?.SetNavigationFocusForView(RootItem, checkDirty: true, waitListenerActive: true);
		}
		else
		{
			OnDeselected();
		}
	}

	public void SetRightPanelShow(bool isShow)
	{
		GetItem(1).SetUIActive(isShow);
		GetItem(2).SetUIActive(isShow);
	}

	private void OnSelected()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (Data.IsShowDoingNew)
		{
			ServerStorageSet obj = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)33) as ServerStorageSet;
			GetItem(10).SetUIActive(false);
			obj.Add(Data.LevelId);
			Nullable coopConfigById = CoopConfig.Instance.GetCoopConfigById(Data.LevelId);
			if (coopConfigById.HasValue)
			{
				EventSystem instance = EventSystem.Instance;
				CoopRoleLevel value = coopConfigById.Value;
				instance.Emit(EEventName.RefreshCommonActivityRedDot, value.ActivityId);
			}
		}
		SetToggleState(state: true);
	}

	private void OnDeselected()
	{
		SetToggleState(state: false);
	}

	private void SetToggleState(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(state ? 1 : 0);
		GetExtendToggle(0).SetToggleState(val, false, false, false);
	}
}
