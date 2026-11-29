using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WuWuLogisticsMissionView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WuWuLogisticsMissionView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WuWuLogisticsMissionView wuWuLogisticsMissionView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					wuWuLogisticsMissionView.PackRewardPanel = new WuWuLogisticsRewardPreviewPanel();
					AActor owner = ((UActorComponent)wuWuLogisticsMissionView.GetItem(9)).GetOwner();
					UniTask val = wuWuLogisticsMissionView.PackRewardPanel.CreateThenShowByActorAsync(owner);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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

	protected WuWuLogisticsActivityData? Data;

	private PopupCaptionItem? CaptionItem;

	private GenericLayout<WuWuLogisticsPackItem, int>? PackLayout;

	private GenericScrollViewNew<WuWuLogisticsMissionItem, int>? MissionScrollView;

	private GenericScrollViewNew<WuWuLogisticsInfoItem, IWuWuLogisticsInfoItemData>? LogisiticsInfoScrollView;

	private WuWuLogisticsRewardPreviewPanel? PackRewardPanel;

	private int CurSelectedPackCfgId = 1;

	protected TimerHandle? TickHandle;

	private UUIInturnAnimController? AnimationController;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIVerticalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIScrollViewWithScrollbarComponent)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIScrollViewWithScrollbarComponent)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIText)),
			(11, typeof(UUISprite)),
			(12, typeof(UUIVerticalLayout))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		InitCaption();
		PackLayout = new GenericLayout<WuWuLogisticsPackItem, int>((UUILayoutBase)(object)GetVerticalLayout(1), InitPackItem);
		MissionScrollView = new GenericScrollViewNew<WuWuLogisticsMissionItem, int>(GetScrollViewWithScrollbar(4), InitMissionItem);
		LogisiticsInfoScrollView = new GenericScrollViewNew<WuWuLogisticsInfoItem, IWuWuLogisticsInfoItemData>(GetScrollViewWithScrollbar(7), InitInfoItem);
		UActorComponent componentByClass = ((UActorComponent)GetVerticalLayout(12)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
		AnimationController = (UUIInturnAnimController?)(object)((componentByClass is UUIInturnAnimController) ? componentByClass : null);
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			rootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnPlaySequenceEvent);
		}
	}

	protected override void OnBeforeShow()
	{
		Data = WuWuLogisticsActivityController.Instance.GetActivityData();
		CaptionItem?.SetTitle(Data?.GetTitle());
		CurSelectedPackCfgId = Data?.GetDefaultOpenPackCfgId() ?? 0;
		UpdateCurSelectedContent();
		Data?.SetFirstUnlockPack();
	}

	protected override void OnBeforeDestroy()
	{
		StopUnlockTimeTimer();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.WuWuLogisticsTaskUpdate, (Action)UpdateCurSelectedContent);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.WuWuLogisticsTaskUpdate, (Action)UpdateCurSelectedContent);
	}

	private void OnPlaySequenceEvent(string sequenceName, string eventName)
	{
		if (eventName == "Sequence_Switch")
		{
			UpdateMissionInfo();
			UpdateInfoScroll();
			UpdatePackRewardPanel();
			SetCurIndexIcon();
		}
	}

	private void InitCaption()
	{
		UUIItem item = GetItem(0);
		if (item == null)
		{
			return;
		}
		CaptionItem = new PopupCaptionItem(item);
		CaptionItem.SetCloseCallBack(() =>
		{
			CloseMe();
		});
		CaptionItem.SetHelpCallBack(() =>
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			if (Data != null)
			{
				HelpController instance = HelpController.Instance;
				Activity value = Data.LocalConfig.Value;
				instance.OpenHelpById(value.HelpId);
			}
		});
		CaptionItem.SetCloseBtnActive(state: true);
	}

	private WuWuLogisticsPackItem InitPackItem()
	{
		WuWuLogisticsPackItem wuWuLogisticsPackItem = new WuWuLogisticsPackItem();
		wuWuLogisticsPackItem.SetClickCallback(OnClickPackItem);
		return wuWuLogisticsPackItem;
	}

	private WuWuLogisticsMissionItem InitMissionItem()
	{
		WuWuLogisticsMissionItem wuWuLogisticsMissionItem = new WuWuLogisticsMissionItem();
		wuWuLogisticsMissionItem.SetClickCallback(OnClickMissionItem);
		return wuWuLogisticsMissionItem;
	}

	private WuWuLogisticsInfoItem InitInfoItem()
	{
		return new WuWuLogisticsInfoItem();
	}

	private void OnClickPackItem(int cfgId)
	{
		if (cfgId != CurSelectedPackCfgId)
		{
			CurSelectedPackCfgId = cfgId;
			SetOtherPackTogglesInteractive(cfgId, interactive: false);
			UpdatePackLayout();
			PlaySequence("Switch", () =>
			{
				SetAllPackTogglesInteractive(interactive: true);
			});
			UUIInturnAnimController? animationController = AnimationController;
			if (animationController != null)
			{
				animationController.Play("Start", -1, false);
			}
		}
	}

	private void SetOtherPackTogglesInteractive(int clickedCfgId, bool interactive)
	{
		GenericLayout<WuWuLogisticsPackItem, int> packLayout = PackLayout;
		if (packLayout == null)
		{
			return;
		}
		IReadOnlyList<int> datas = packLayout.GetDatas();
		List<WuWuLogisticsPackItem> layoutItemList = packLayout.GetLayoutItemList();
		for (int i = 0; i < layoutItemList.Count; i++)
		{
			if (datas[i] != clickedCfgId)
			{
				layoutItemList[i].SetPackToggleInteractive(interactive);
			}
		}
	}

	private void SetAllPackTogglesInteractive(bool interactive)
	{
		List<WuWuLogisticsPackItem> list = PackLayout?.GetLayoutItemList();
		if (list == null)
		{
			return;
		}
		foreach (WuWuLogisticsPackItem item in list)
		{
			item.SetPackToggleInteractive(interactive);
		}
	}

	private void OnClickMissionItem(int taskId)
	{
		List<int> list = Data?.GetTargetPackCanReceiveTaskIds(CurSelectedPackCfgId);
		if (list != null && list.Count > 0)
		{
			WuWuLogisticsActivityController.Instance.RequestTaskReward(list);
		}
	}

	private void UpdateCurSelectedContent()
	{
		UpdatePackLayout();
		UpdateMissionInfo();
		UpdateInfoScroll();
		UpdatePackRewardPanel();
		SetCurIndexIcon();
	}

	private void UpdateInfoScroll()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		if (Data == null || CurSelectedPackCfgId == 0)
		{
			return;
		}
		Nullable taskPackageById = WuWuLogisticsConfig.Instance.GetTaskPackageById(CurSelectedPackCfgId);
		if (!taskPackageById.HasValue)
		{
			return;
		}
		WuWuLogisticsConfig instance = WuWuLogisticsConfig.Instance;
		WuWuTaskPackage value = taskPackageById.Value;
		IReadOnlyList<WuWuLogisticsDesc> descListByGroupId = instance.GetDescListByGroupId(value.DescGroupId);
		if (descListByGroupId == null)
		{
			return;
		}
		List<IWuWuLogisticsInfoItemData> infoDataList = new List<IWuWuLogisticsInfoItemData>();
		WuWuTaskPackData taskPackById = Data.GetTaskPackById(CurSelectedPackCfgId);
		if (taskPackById == null)
		{
			return;
		}
		WuWuLogisticsActivityData activityData = WuWuLogisticsActivityController.Instance.GetActivityData();
		if (activityData == null)
		{
			return;
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		foreach (WuWuLogisticsDesc item3 in descListByGroupId)
		{
			WuWuLogisticsDesc current = item3;
			long num = current.UnlockTime * TimeUtil.Instance.OneDaySeconds + activityData.BeginOpenTime;
			if (serverTime >= (double)num)
			{
				infoDataList.Add(new WuWuLogisticsInfoItemData
				{
					CfgId = current.Id,
					IsToday = false,
					Content = null
				});
			}
		}
		if (activityData.IsPackUnlocked(CurSelectedPackCfgId))
		{
			WuWuLogisticsInfoItemData item = new WuWuLogisticsInfoItemData
			{
				CfgId = 0,
				IsToday = false,
				Content = "Express_Delivery_Unlock"
			};
			infoDataList.Add(item);
		}
		if (taskPackById.HadReward)
		{
			WuWuLogisticsInfoItemData item2 = new WuWuLogisticsInfoItemData
			{
				CfgId = 0,
				IsToday = false,
				Content = "Express_Delivery_Finished"
			};
			infoDataList.Add(item2);
		}
		if (infoDataList.Count > 0)
		{
			infoDataList[infoDataList.Count - 1].IsToday = true;
		}
		LogisiticsInfoScrollView?.RefreshByData(infoDataList, () =>
		{
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Expected Obj, but got Unknown
			UUIItem lastItem = LogisiticsInfoScrollView?.GetItemByIndex(infoDataList.Count - 1);
			if (lastItem != null)
			{
				TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float delta) =>
				{
					LogisiticsInfoScrollView?.LateScrollTo(lastItem);
				}), 100f, (Stat)null, (string)null, true, 1f);
			}
		});
	}

	private void UpdatePackLayout()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<WuWuTaskPackage> allTaskPackage = WuWuLogisticsConfig.Instance.GetAllTaskPackage();
		if (allTaskPackage == null)
		{
			return;
		}
		List<int> list = new List<int>();
		int selectedIndex = 0;
		for (int i = 0; i < allTaskPackage.Count; i++)
		{
			WuWuTaskPackage val = allTaskPackage[i];
			if (val.Id == CurSelectedPackCfgId)
			{
				selectedIndex = i;
			}
			list.Add(val.Id);
		}
		PackLayout?.RefreshByData(list, () =>
		{
			PackLayout?.SelectGridProxy(selectedIndex);
		});
	}

	private void UpdateMissionInfo()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		if (Data == null || CurSelectedPackCfgId == 0 || Data.GetTaskPackById(CurSelectedPackCfgId) == null)
		{
			return;
		}
		bool flag = Data.IsPackUnlocked(CurSelectedPackCfgId);
		((ULGUIBehaviour)GetScrollViewWithScrollbar(4)).RootUIComp.Get().SetUIActive(flag);
		GetItem(6).SetUIActive(!flag);
		((UUIItem)GetText(3)).SetUIActive(flag);
		((ULGUIBehaviour)GetScrollViewWithScrollbar(4)).RootUIComp.Get().SetUIActive(flag);
		SetLockTips();
		if (!flag)
		{
			return;
		}
		List<int> list = new List<int>();
		IReadOnlyList<WuWuWeekTask> weekTaskByWrapId = WuWuLogisticsConfig.Instance.GetWeekTaskByWrapId(CurSelectedPackCfgId);
		if (weekTaskByWrapId != null)
		{
			int num = 0;
			foreach (WuWuWeekTask item in weekTaskByWrapId)
			{
				WuWuWeekTask current = item;
				list.Add(current.Id);
				WuWuTaskData taskById = Data.GetTaskById(current.Id);
				if (taskById != null && taskById.IsRewarded)
				{
					num++;
				}
			}
			UpdateCurProgressTitle(num, weekTaskByWrapId.Count);
		}
		MissionScrollView?.RefreshByData(list);
	}

	private void UpdateCurProgressTitle(int finishCount, int allMission)
	{
		string text = StringUtils.Format(TextConfig.Instance.GetMultiTextByKey("Express_Delivery_Task_Progress"), new string[2]
		{
			$"<color=#ffa200>{finishCount}</color>",
			$"{allMission}"
		});
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	private void UpdatePackRewardPanel()
	{
		PackRewardPanel?.SetPackConfigId(CurSelectedPackCfgId, Data);
		PackRewardPanel?.RefreshConfirmButtonRedPoint();
	}

	private void SetLockTips()
	{
		StopUnlockTimeTimer();
		WuWuTaskPackData taskPackById = Data.GetTaskPackById(CurSelectedPackCfgId);
		if (taskPackById == null)
		{
			return;
		}
		bool isUnlock = taskPackById.IsUnlock;
		bool flag = Data.IsPackUnlocked(CurSelectedPackCfgId);
		if (isUnlock & flag)
		{
			return;
		}
		if (!isUnlock)
		{
			StartUnlockTimeTimer(taskPackById.UnlockTime);
		}
		else if (!flag)
		{
			UUIText? text = GetText(10);
			if (text != null)
			{
				text.ShowTextNew("Express_Delivery_Delivered");
			}
		}
	}

	private void RefreshUnlockTimeText(long unlockTime)
	{
		double serverTime = TimeUtil.Instance.GetServerTime();
		if ((double)unlockTime - serverTime <= 0.0)
		{
			UpdateCurSelectedContent();
			StopUnlockTimeTimer();
			return;
		}
		string multiTextByKey = TextConfig.Instance.GetMultiTextByKey("Activity_Anniversary2_04_Time");
		string remainTimeText = ActivityModel.Instance.GetRemainTimeText(unlockTime, multiTextByKey);
		if (!string.IsNullOrEmpty(remainTimeText))
		{
			UUIText? text = GetText(10);
			if (text != null)
			{
				text.SetText(remainTimeText, true);
			}
		}
	}

	private void StartUnlockTimeTimer(long unlockTime)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected Obj, but got Unknown
		RefreshUnlockTimeText(unlockTime);
		TickHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float delta) =>
		{
			RefreshUnlockTimeText(unlockTime);
		}), 1000f, 1f, (Stat)null, (string)null, true);
	}

	private void StopUnlockTimeTimer()
	{
		if (TickHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TickHandle);
			TickHandle = null;
		}
	}

	private void SetCurIndexIcon()
	{
		string resourceId = $"SP_NumA0{CurSelectedPackCfgId}";
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetSpriteByPath(resourcePath, GetSprite(11), setSize: false);
	}
}
