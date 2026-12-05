using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class SailingView : UiViewBase
{
	private class EComponentDefine
	{
		public const int TitleText = 0;

		public const int BackBtn = 1;

		public const int TimeHelpBtn = 2;

		public const int TimeText = 3;

		public const int TimeNowToggle = 4;

		public const int TimeDayToggle = 5;

		public const int TimeNightToggle = 6;

		public const int SkinBtn = 7;

		public const int SkinTexture = 8;

		public const int SkinNameText = 9;

		public const int SkinEffectText = 10;

		public const int DurabilityHelpBtn = 11;

		public const int DurabilityText = 12;

		public const int DurabilityFixText = 13;

		public const int AutoFixToggle = 14;

		public const int ConfirmBtn = 15;

		public const int FixItemTexture = 16;

		public const int FishingCurrencyItem = 17;

		public const int SkinRedDotItem = 18;

		public const int NightItem = 19;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SailingView _003C_003E4__this;

		private CommonCurrencyItem _003CcurrencyItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SailingView sailingView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CcurrencyItem_003E5__2 = new CommonCurrencyItem();
					UniTask val = _003CcurrencyItem_003E5__2.CreateThenShowByActorAsync(((UActorComponent)sailingView.GetItem(17)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				_003CcurrencyItem_003E5__2.RefreshTemp(FishingModel.Instance.FishingShipFixItem);
				_003CcurrencyItem_003E5__2.SetButtonActive(bActive: false);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcurrencyItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcurrencyItem_003E5__2 = null;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private UUIExtendToggle? CurrentToggle;

	public SailingView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 20;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (5, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (6, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (15, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (16, typeof(UUITexture));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 8;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickBackBtn));
		num++;
		span2[num] = (7, new Action(OnClickSkinBtn));
		num++;
		span2[num] = (2, new Action(OnClickTimeHelpBtn));
		num++;
		span2[num] = (4, new Action<EToggleState>(OnClickTimeNowToggle));
		num++;
		span2[num] = (5, new Action<EToggleState>(OnClickTimeDayToggle));
		num++;
		span2[num] = (6, new Action<EToggleState>(OnClickTimeNightToggle));
		num++;
		span2[num] = (11, new Action(OnClickDurabilityHelpBtn));
		num++;
		span2[num] = (15, new Action(OnClickConfirmBtn));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.FishingShipSkinChangeSuccess, (Action)FishingShipSkinChangeSuccess);
		EventSystem.Instance.Add(EEventName.FishingShipSkinClick, (Action)FishingShipSkinChangeSuccess);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.FishingShipSkinChangeSuccess, (Action)FishingShipSkinChangeSuccess);
		EventSystem.Instance.Remove(EEventName.FishingShipSkinClick, (Action)FishingShipSkinChangeSuccess);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		FishingModel.Instance.LocalSailingTime = ESailTime.Now;
		CurrentToggle = GetExtendToggle(4);
		UUIExtendToggle? currentToggle = CurrentToggle;
		if (currentToggle != null)
		{
			currentToggle.SetToggleStateForce((EToggleState)1, false, true, false);
		}
		if (LocalStorage.GetPlayer(ELocalStoragePlayerKey.SailingIsFix, defaultValue: false))
		{
			GetExtendToggle(14).SetToggleState((EToggleState)1, false, false, false);
		}
	}

	protected override void OnBeforeShow()
	{
		RefreshTimeItem();
		RefreshSkinItem();
		RefreshDurability();
	}

	private void RefreshTimeItem()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		string hourMinuteString = TimeOfDayModel.Instance.GameTime.HourMinuteString;
		GetText(3).SetText(hourMinuteString, true);
		int currentTraceEntrust = FishingQuestModel.Instance.CurrentTraceEntrust;
		if (currentTraceEntrust <= 0)
		{
			GetItem(19).SetUIActive(false);
			return;
		}
		Nullable fishingEntrust = FishingConfig.Instance.GetFishingEntrust(currentTraceEntrust);
		int num;
		if (fishingEntrust.HasValue)
		{
			FishingEntrust value = fishingEntrust.Value;
			num = (value.IsNight ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		bool uIActive = (byte)num != 0;
		GetItem(19).SetUIActive(uIActive);
	}

	private void RefreshSkinItem()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		int currentSkinId = FishingModel.Instance.GetShipData().GetCurrentSkinId();
		FishingShipSkin fishingShipSkinConfig = FishingConfig.Instance.GetFishingShipSkinConfig(currentSkinId);
		SetTextureByPath(fishingShipSkinConfig.IconTexture, GetTexture(8));
		LguiUtil.Instance.SetLocalTextNew(GetText(9), fishingShipSkinConfig.Name);
		LguiUtil.Instance.SetLocalTextNew(GetText(10), fishingShipSkinConfig.DesText);
		foreach (int item in FishingModel.Instance.UnlockShipSkin)
		{
			if (!NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.FishingShipSkinRecord, item))
			{
				GetItem(18).SetUIActive(true);
				return;
			}
		}
		GetItem(18).SetUIActive(false);
	}

	private void RefreshDurability()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		FishingShipData shipData = FishingModel.Instance.GetShipData();
		float currentHp = shipData.GetCurrentHp();
		float maxHp = shipData.GetMaxHp();
		GetText(12).SetText(currentHp + "/" + maxHp, true);
		Nullable config = ItemConfig.Instance.GetConfig(FishingModel.Instance.FishingShipFixItem);
		ItemInfo value = config.Value;
		SetTextureByPath(value.IconSmall, GetTexture(16));
		int fishingShipFixCost = FishingModel.Instance.FishingShipFixCost;
		float num = (maxHp - currentHp) * (float)fishingShipFixCost;
		GetText(13).SetText(num.ToString() ?? "", true);
	}

	private void OnClickBackBtn()
	{
		CloseMe();
	}

	private void OnClickSkinBtn()
	{
		UiManager.Instance.OpenView(EUiViewName.ShipSkinView);
	}

	private void OnClickTimeHelpBtn()
	{
		HelpController.Instance.OpenHelpById(185);
	}

	private void OnClickDurabilityHelpBtn()
	{
		HelpController.Instance.OpenHelpById(186);
	}

	private void OnClickTimeNowToggle(EToggleState toggleState)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? currentToggle = CurrentToggle;
		if (currentToggle != null)
		{
			currentToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		CurrentToggle = GetExtendToggle(4);
		FishingModel.Instance.LocalSailingTime = ESailTime.Now;
	}

	private void OnClickTimeDayToggle(EToggleState toggleState)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? currentToggle = CurrentToggle;
		if (currentToggle != null)
		{
			currentToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		CurrentToggle = GetExtendToggle(5);
		FishingModel.Instance.LocalSailingTime = ESailTime.Day;
	}

	private void OnClickTimeNightToggle(EToggleState toggleState)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? currentToggle = CurrentToggle;
		if (currentToggle != null)
		{
			currentToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		CurrentToggle = GetExtendToggle(6);
		FishingModel.Instance.LocalSailingTime = ESailTime.Night;
	}

	private void OnClickConfirmBtn()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		bool isAutoFix = (int)GetExtendToggle(14).ToggleState == 1;
		int currentTraceEntrust = FishingQuestModel.Instance.CurrentTraceEntrust;
		Nullable fishingEntrust = FishingConfig.Instance.GetFishingEntrust(currentTraceEntrust);
		if (fishingEntrust.HasValue)
		{
			FishingEntrust value = fishingEntrust.Value;
			if (value.IsNight && (FishingModel.Instance.LocalSailingTime == ESailTime.Day || (FishingModel.Instance.LocalSailingTime == ESailTime.Now && !FishingQuestModel.Instance.IsInNight())))
			{
				ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.FishingNightTraceSailingInDay);
				confirmBoxDataNew.FunctionMap.Add(1, () =>
				{
					FishingController.Instance.RequestFishingSailingRequest(isAutoFix, FishingModel.Instance.DockId, (int)FishingModel.Instance.LocalSailingTime);
				});
				confirmBoxDataNew.FunctionMap.Add(2, () =>
				{
					FishingController.Instance.RequestFishingSailingRequest(isAutoFix, FishingModel.Instance.DockId, 2);
				});
				confirmBoxDataNew.IsEscViewTriggerCallBack = false;
				ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
				return;
			}
		}
		FishingController.Instance.RequestFishingSailingRequest(isAutoFix, FishingModel.Instance.DockId, (int)FishingModel.Instance.LocalSailingTime);
	}

	private void FishingShipSkinChangeSuccess()
	{
		RefreshSkinItem();
	}
}
