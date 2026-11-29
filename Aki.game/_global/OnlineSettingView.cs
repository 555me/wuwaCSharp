using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class OnlineSettingView : UiViewBase
{
	private enum EOnlineSettingView
	{
		SettingToggleGroup,
		SettingToggle,
		SettingConfirm
	}

	private const int SETTING_COUNT_ID = 4;

	private WorldEnterPermission EditSetting;

	private Dictionary<int, OnlineHallSettingButton>? SettingButtonType;

	public OnlineSettingView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickSettingConfirmBtn));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeShow()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		EditSetting = OnlineModel.Instance.CurrentPermissionsSetting;
		InitSettingToggle();
	}

	protected override void OnBeforeDestroy()
	{
		if (SettingButtonType != null)
		{
			SettingButtonType.Clear();
		}
		SettingButtonType = null;
	}

	private void InitSettingToggle()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Invalid comparison between I4 and Unknown
		SettingButtonType = new Dictionary<int, OnlineHallSettingButton>();
		UUIItem item = GetItem(1);
		UUIItem item2 = GetItem(0);
		CreateSettingButton(((UActorComponent)item).GetOwner(), 0);
		for (int i = 1; i < 4; i++)
		{
			UUIItem val = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)item2);
			CreateSettingButton(((UActorComponent)val).GetOwner(), i);
		}
		EditSetting = OnlineModel.Instance.CurrentPermissionsSetting;
		foreach (KeyValuePair<int, OnlineHallSettingButton> item3 in SettingButtonType)
		{
			if (item3.Key == (int)EditSetting)
			{
				item3.Value.SetSelected(bSelected: true);
			}
			else
			{
				item3.Value.SetSelected(bSelected: false);
			}
		}
	}

	private void CreateSettingButton(AActor uiContainerActor, int type)
	{
		OnlineHallSettingButton onlineHallSettingButton = new OnlineHallSettingButton(uiContainerActor, (WorldEnterPermission)type);
		onlineHallSettingButton.BindOnSettingButtonClickedCallback(OnClickSettingBtn);
		onlineHallSettingButton.BindCanToggleExecuteChange(CanToggleChange);
		SettingButtonType.Add(type, onlineHallSettingButton);
	}

	private bool CanToggleChange(WorldEnterPermission type)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return EditSetting != type;
	}

	private void OnClickSettingConfirmBtn()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		OnlineController.Instance.WorldEnterPermissionsRequest(EditSetting);
		CloseMe();
	}

	private void OnClickSettingBtn(WorldEnterPermission type)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between I4 and Unknown
		EditSetting = type;
		foreach (KeyValuePair<int, OnlineHallSettingButton> item in SettingButtonType)
		{
			if (item.Key == (int)EditSetting)
			{
				item.Value.SetSelected(bSelected: true);
			}
			else
			{
				item.Value.SetSelected(bSelected: false);
			}
		}
	}
}
