using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingDockView : UiViewBase
{
	private class EComponentDefine
	{
		public const int CaptionItem = 0;

		public const int ExpItem = 1;

		public const int QuestItem = 2;

		public const int RoleTalkItem = 3;

		public const int IllustratedRewardBtn = 4;

		public const int IllustratedRewardText = 5;

		public const int TimeLimitRewardBtn = 6;

		public const int TimeLimitRewardText = 7;

		public const int IllustratedBtn = 8;

		public const int IllustratedText = 9;

		public const int CabinBtn = 10;

		public const int CabinText = 11;

		public const int TechnologyBtn = 12;

		public const int TechnologyText = 13;

		public const int TransactionBtn = 14;

		public const int SailingBtn = 15;

		public const int RoleTalkText = 16;

		public const int TechRedDotItem = 17;

		public const int ShopRedDotItem = 18;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FishingDockView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0223: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0298: Unknown result type (might be due to invalid IL or missing references)
			//IL_029d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FishingDockView fishingDockView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				ActivityFishingData currentActivityData;
				UUIItem item;
				UUIItem item2;
				switch (num)
				{
				default:
					fishingDockView.FishingDockReputationItem = new FishingDockReputationItem();
					val2 = fishingDockView.FishingDockReputationItem.CreateThenShowByActorAsync(((UActorComponent)fishingDockView.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_00a1;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a1;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0121;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ad;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_023a;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_023a:
					val.GetResult();
					fishingDockView.AddChild(fishingDockView.PermanentRewardItem);
					fishingDockView.CaptionItem = new PopupCaptionItem(fishingDockView.GetItem(0));
					fishingDockView.CaptionItem.SetCloseCallBack(fishingDockView.OnClickBackBtn);
					fishingDockView.FishingCurrencyItem = new FishingCurrencyItem();
					val2 = fishingDockView.FishingCurrencyItem.CreateThenShowByResourceIdAsync("UIItem_CommonCurrencyItem", fishingDockView.CaptionItem.GetCostContent());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
						return;
					}
					break;
					IL_00a1:
					val.GetResult();
					fishingDockView.FishingDockQuestItem = new FishingDockQuestItem();
					val2 = fishingDockView.FishingDockQuestItem.CreateThenShowByActorAsync(((UActorComponent)fishingDockView.GetItem(2)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_0121;
					IL_01ad:
					val.GetResult();
					goto IL_01bd;
					IL_0121:
					val.GetResult();
					currentActivityData = ActivityFishingController.GetCurrentActivityData();
					item = fishingDockView.GetItem(6);
					if (currentActivityData != null)
					{
						fishingDockView.LimitTimeRewardItem = new FishingRewardLimitTimeButton(currentActivityData);
						val2 = fishingDockView.LimitTimeRewardItem.CreateByActorAsync(((UActorComponent)item).GetOwner());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
							return;
						}
						goto IL_01ad;
					}
					item.SetUIActive(false);
					goto IL_01bd;
					IL_01bd:
					item2 = fishingDockView.GetItem(4);
					fishingDockView.PermanentRewardItem = new FishingPermanentRewardButton();
					val2 = fishingDockView.PermanentRewardItem.CreateByActorAsync(((UActorComponent)item2).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_023a;
				}
				val.GetResult();
				fishingDockView.RoleTalkLevelSequencePlayer = new LevelSequencePlayer(fishingDockView.GetItem(3));
				FishingController.Instance.HideEffectInWorld();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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

	private PopupCaptionItem? CaptionItem;

	private FishingDockQuestItem? FishingDockQuestItem;

	private FishingDockReputationItem? FishingDockReputationItem;

	private FishingRewardLimitTimeButton? LimitTimeRewardItem;

	private FishingPermanentRewardButton? PermanentRewardItem;

	private LevelSequencePlayer? RoleTalkLevelSequencePlayer;

	private FishingCurrencyItem? FishingCurrencyItem;

	public FishingDockView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 19;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (15, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (16, typeof(UUIText));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 5;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (8, new Action(OnClickIllustratedBtn));
		num++;
		span2[num] = (10, new Action(OnClickCabinBtn));
		num++;
		span2[num] = (12, new Action(OnClickTechnologyBtn));
		num++;
		span2[num] = (14, new Action(OnClickTransactionBtn));
		num++;
		span2[num] = (15, new Action(OnClickSailingBtn));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.FishingRefreshBackpackData, (Action)FishingRefreshBackpackData);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.FishingRefreshBackpackData, (Action)FishingRefreshBackpackData);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		LimitTimeRewardItem?.RefreshActive();
		RoleTalkLevelSequencePlayer?.PlayLevelSequenceByName("Start");
		RedDotController.Instance.BindRedDot(ERedDotName.FishingTech, GetItem(17));
	}

	protected override void OnBeforeShow()
	{
		RefreshView();
		LimitTimeRewardItem?.RefreshActive();
		RefreshShopRedDot();
		RefreshTechRedDot();
		FishingCurrencyItem?.RefreshItem();
	}

	protected override void OnBeforeDestroy()
	{
		FishingModel.Instance.DockId = 0;
		RedDotController.Instance.UnBindGivenUi(ERedDotName.FishingTech, GetItem(17));
		FishingController.Instance.ShowEffectInWorld();
	}

	private void RefreshShopRedDot()
	{
		int shopId = DockyardModel.Instance.ShopId;
		bool uIActive = PayShopModel.Instance.CheckShopItemCheckFlag((PayShopDefine.EPayShopTabType)shopId);
		GetItem(18).SetUIActive(uIActive);
	}

	private void RefreshView()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		FishingDockQuestItem?.RefreshItem();
		FishingDockReputationItem?.RefreshItem();
		bool uIActive = FunctionModel.Instance.IsOpen(10077);
		UUIButtonComponent? button = GetButton(14);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(uIActive);
		}
		RefreshCabinText();
		bool uIActive2 = FunctionModel.Instance.IsOpen(10078);
		UUIButtonComponent? button2 = GetButton(12);
		if (button2 != null)
		{
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(uIActive2);
		}
		int allFishingTechCount = FishingModel.Instance.AllFishingTechCount;
		int unlockFishingTechCount = FishingModel.Instance.UnlockFishingTechCount;
		GetText(13).SetText(unlockFishingTechCount + "/" + allFishingTechCount, true);
		bool flag = FunctionModel.Instance.IsOpen(10079);
		UUIButtonComponent? button3 = GetButton(8);
		if (button3 != null)
		{
			((ULGUIBehaviour)button3).RootUIComp.Get().SetUIActive(flag);
		}
		PermanentRewardItem?.SetUiActive(flag);
		int allFishingItemCount = FishingModel.Instance.AllFishingItemCount;
		int unLockFishingItemCount = FishingModel.Instance.UnLockFishingItemCount;
		GetText(9).SetText(unLockFishingItemCount + "/" + allFishingItemCount, true);
		List<int> roleTalkIds = FishingModel.Instance.RoleTalkIds;
		roleTalkIds?.Sort((int a, int b) => b - a);
		if (roleTalkIds == null || roleTalkIds.Count == 0)
		{
			GetItem(3).SetUIActive(false);
			return;
		}
		GetItem(3).SetUIActive(true);
		FishingNotice fishingNotice = FishingConfig.Instance.GetFishingNotice(roleTalkIds[0]);
		LguiUtil.Instance.SetLocalTextNew(GetText(16), fishingNotice.AlertTip);
	}

	private void OnClickBackBtn()
	{
		if (FishingController.Instance.IsInFishingShip())
		{
			FishingController.Instance.ConfirmToTeleportToPort(() =>
			{
				FishingController.Instance.TeleportToPortPosition(FishingModel.Instance.DockId);
				UiManager.Instance.OpenView(EUiViewName.FishingLoadingView, false, (bool _, int _) =>
				{
					CloseMe();
				});
			});
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.FishingLoadingView, false, (bool _, int _) =>
			{
				CloseMe();
			});
		}
	}

	private void OnClickSailingBtn()
	{
		UiManager.Instance.OpenView(EUiViewName.SailingView);
	}

	private void OnClickIllustratedBtn()
	{
		FishingController.Instance.OpenFishingHandBookView();
	}

	private void OnClickCabinBtn()
	{
		FishingController.Instance.OpenDockyardView();
	}

	private void OnClickTechnologyBtn()
	{
		FishingController.Instance.OpenFishingTechRootView();
	}

	private void OnClickTransactionBtn()
	{
		FishingController.Instance.OpenDockyardShopView();
	}

	private void RefreshTechRedDot()
	{
		FishingModel.Instance.RefreshTechCanLevelUp();
	}

	private void FishingRefreshBackpackData()
	{
		RefreshCabinText();
	}

	private void RefreshCabinText()
	{
		int backpackSize = DockyardModel.Instance.BackpackSize;
		int backpackUseSize = DockyardModel.Instance.BackpackUseSize;
		bool flag = (float)backpackUseSize / (float)backpackSize * 100f >= (float)FishingModel.Instance.FishingBagRedPercentage;
		string text = "";
		text = ((!flag) ? StringUtils.Format("<color=#ffffff>{0}</color>", new string[1] { backpackUseSize.ToString() ?? "" }) : StringUtils.Format("<color=#c25757>{0}</color>", new string[1] { backpackUseSize.ToString() ?? "" }));
		GetText(11).SetText(text + "/" + backpackSize, true);
	}
}
