using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity;

public class GuQinActivityMainViewSubToggleItem : UiPanelBase
{
	private class EComponent
	{
		public const int Toggle = 0;

		public const int TexIcon = 1;

		public const int TexNum = 2;

		public const int TextDay = 3;

		public const int PnlLock = 4;

		public const int RedDot = 5;

		public const int PnlDone = 6;
	}

	public GuQinActivityTaskData Data;

	public Action<GuQinActivityMainViewSubToggleItem, GuQinActivityTaskData> SelectCallback;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).bLockStateOnSelect = true;
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)CanExecuteCallback);
		SetToggleState((EToggleState)0, fireEvent: true);
	}

	private bool CanExecuteCallback()
	{
		if (Data.GetStatus() == EGuQinActivityTaskStatus.Lock)
		{
			ScrollingTipsController.Instance.ShowTipsByText(Data.GetLockTip());
			return false;
		}
		return true;
	}

	private void OnToggleClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state != 0)
		{
			SelectCallback(this, Data);
		}
	}

	public void SetToggleState(EToggleState state, bool fireEvent)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleStateForce(state, fireEvent, false, false);
	}

	public void Refresh(GuQinActivityTaskData data)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		GuQinActivityTask config = data.GetConfig();
		string text = ((PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Female) ? config.FemaleTabBgPath : config.TabBgPath);
		if (!StringUtils.IsBlank(text))
		{
			TrySetTextureByPath(text, GetTexture(1));
		}
		if (!StringUtils.IsBlank(config.TabNumTexturePath))
		{
			TrySetTextureByPath(config.TabNumTexturePath, GetTexture(2));
		}
		if (!StringUtils.IsBlank(config.TabNumTxt))
		{
			LguiUtil.Instance.TrySetLocalTextNew(GetText(3), config.TabNumTxt);
		}
		EGuQinActivityTaskStatus status = data.GetStatus();
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(status == EGuQinActivityTaskStatus.Lock);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(status == EGuQinActivityTaskStatus.Completed);
		}
		UUIItem? item3 = GetItem(5);
		if (item3 != null)
		{
			item3.SetUIActive(data.GetIsRedDot());
		}
	}

	public void RefreshRedDot()
	{
		if (Data != null)
		{
			UUIItem? item = GetItem(5);
			if (item != null)
			{
				item.SetUIActive(Data.GetIsRedDot());
			}
		}
	}
}
