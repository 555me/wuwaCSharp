using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.DeadRevive;

public class ReviveItem : UiPanelBase
{
	private class EReviveItemDefine
	{
		public const int IconTexture = 1;

		public const int IconSprite = 2;

		public const int TextCount = 4;

		public const int Toggle = 9;

		public const int ItemCountDown = 14;

		public const int TextCountDown = 15;

		public const int SpriteCountDown = 16;
	}

	private int? ItemId;

	private TItemClickCallback ClickCallback = (int itemConfigId) =>
	{
		ItemController.Instance.OpenItemTipsByItemId(itemConfigId);
	};

	private UUIExtendToggle? Toggle;

	private TimerHandle? Timer;

	private double RemainCdTime = -1.0;

	private double TotalCdTime = 1.0;

	public ReviveItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	public void ShowReviveItem(int itemId, int itemCount)
	{
		ItemId = itemId;
		SetItemIcon(GetTexture(1), ItemId.Value);
		GetText(4).SetText("x" + itemCount, true);
		SetItemQualityIcon(GetSprite(2), ItemId.Value, null, (EQualityIconType)0);
		CountDownInit();
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIText));
		num2++;
		span[num2] = (16, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (9, new Action<EToggleState>(ToggleClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		Toggle = GetExtendToggle(9);
	}

	protected override void OnBeforeDestroy()
	{
		ItemId = null;
		Toggle = null;
		if (Timer != null)
		{
			Timer.Remove();
		}
		Timer = null;
		RemainCdTime = -1.0;
		TotalCdTime = 1.0;
	}

	protected void ToggleClick(EToggleState state)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if (ClickCallback != null && (int)state == 1)
		{
			ClickCallback(ItemId.Value);
		}
	}

	private void CountDownInit()
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected Obj, but got Unknown
		double buffItemRemainCdTime = BuffItemModel.Instance.GetBuffItemRemainCdTime(ItemId.Value);
		if (!(buffItemRemainCdTime <= 0.0))
		{
			RemainCdTime = buffItemRemainCdTime;
			TotalCdTime = BuffItemModel.Instance.GetBuffItemTotalCdTime(ItemId.Value);
			GetItem(14).SetUIActive(true);
			GetText(15).SetText(TimeUtil.Instance.GetCoolDown(RemainCdTime), true);
			GetSprite(16).SetFillAmount((float)(RemainCdTime / TotalCdTime));
			if (Timer != null)
			{
				Timer.Remove();
			}
			Timer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)TimerHandle, 20f, 1f, (Stat)null, (string)null, true);
		}
	}

	public void SetToggleState(bool bSelected, bool bFire = true)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(bSelected ? 1 : 0);
		Toggle.SetToggleState(val, bFire, false, false);
	}

	public void BindClickCallback(TItemClickCallback bindClickCallback)
	{
		ClickCallback = bindClickCallback;
	}

	private void TimerHandle(float delta)
	{
		if (RemainCdTime <= 0.0)
		{
			if (Timer != null)
			{
				Timer.Remove();
			}
			Timer = null;
			if (UiManager.Instance.IsViewShow(EUiViewName.UseReviveItemView))
			{
				GetItem(14).SetUIActive(false);
			}
		}
		else
		{
			GetText(15).SetText(TimeUtil.Instance.GetCoolDown(RemainCdTime), true);
			GetSprite(16).SetFillAmount((float)(RemainCdTime / TotalCdTime));
			RemainCdTime -= 0.02;
		}
	}
}
