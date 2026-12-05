using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivityHomePageRegressSubView : ActivitySubViewBase
{
	private class EComponents
	{
		public const int ActivityTitle = 0;

		public const int EntranceBtn1 = 1;

		public const int EntranceBtn2 = 2;

		public const int EntranceBtn3 = 3;

		public const int EntranceBtn4 = 4;

		public const int ProgressTxt = 5;

		public const int ActivityDescriptionTypeA = 6;

		public const int TexBar = 7;

		public const int BtnConfirmB = 8;

		public const int SignBtn = 9;

		public const int SignRedDot = 10;

		public const int ShopBtn = 11;

		public const int ShopBtnRedDot = 12;

		public const int QuestionBtn = 13;

		public const int QuestionBtnRedDot = 14;

		public const int ShopDiscountNode = 15;

		public const int ShopDiscountText = 16;

		public const int HyperConfirmBtnB = 17;

		public const int NormalCurrencyTexNode = 18;

		public const int HyperCurrencyTexNode = 19;

		public const int NormalSignCurrencyIcon = 20;

		public const int NormalSignCurrencyText = 21;

		public const int HyperSignBtn = 22;

		public const int HyperSignCurrencyIcon = 23;

		public const int HyperSignCurrencyText = 24;

		public const int HyperSignRedDot = 25;

		public const int NormalSignBubbleNode = 26;

		public const int HyperSignBubbleNode = 27;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityHomePageRegressSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityHomePageRegressSubView activityHomePageRegressSubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = activityHomePageRegressSubView.GetItem(0);
					activityHomePageRegressSubView.TitleComponent = new ActivityTitleTypeA();
					UUIItem item2 = activityHomePageRegressSubView.GetItem(8);
					UUIItem item3 = activityHomePageRegressSubView.GetItem(17);
					activityHomePageRegressSubView.RegressQuestBtnItem = new RegressGradeButtonItem(new ButtonItem(item2), new ButtonItem(item3));
					activityHomePageRegressSubView.RegressQuestBtnItem.Bind(activityHomePageRegressSubView.OnRegressQuestBtnClick);
					activityHomePageRegressSubView.RegressSignBtnItem = new RegressGradeSignItem(activityHomePageRegressSubView.GetRegressNormalGradeSignContext(), activityHomePageRegressSubView.GetRegressHyperGradeSignContext());
					activityHomePageRegressSubView.ActivityRecallEntryMap[EActivityRegressEntranceType.NewMainLine] = new ActivityRegressEntryItemPanel();
					activityHomePageRegressSubView.ActivityRecallEntryMap[EActivityRegressEntranceType.NewArea] = new ActivityRegressEntryItemPanel();
					activityHomePageRegressSubView.ActivityRecallEntryMap[EActivityRegressEntranceType.NewRole1] = new ActivityRegressEntryItemPanel();
					AActor owner = ((UActorComponent)activityHomePageRegressSubView.GetItem(3)).GetOwner();
					AActor owner2 = ((UActorComponent)activityHomePageRegressSubView.GetItem(2)).GetOwner();
					AActor owner3 = ((UActorComponent)activityHomePageRegressSubView.GetItem(4)).GetOwner();
					AActor owner4 = ((UActorComponent)activityHomePageRegressSubView.GetItem(6)).GetOwner();
					activityHomePageRegressSubView.ActivityDescriptionTypeA = new ActivityDescriptionTypeA();
					UniTask val = UniTask.WhenAll(new UniTask[6]
					{
						activityHomePageRegressSubView.TitleComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()),
						ActivityRegressController.Instance.RequestGachaInfo(),
						activityHomePageRegressSubView.ActivityDescriptionTypeA.CreateThenShowByActorAsync(owner4),
						activityHomePageRegressSubView.ActivityRecallEntryMap[EActivityRegressEntranceType.NewMainLine].CreateByActorAsync(owner),
						activityHomePageRegressSubView.ActivityRecallEntryMap[EActivityRegressEntranceType.NewArea].CreateByActorAsync(owner2),
						activityHomePageRegressSubView.ActivityRecallEntryMap[EActivityRegressEntranceType.NewRole1].CreateByActorAsync(owner3)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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

	private ActivityTitleTypeA? TitleComponent;

	private ActivityDescriptionTypeA? ActivityDescriptionTypeA;

	private RegressGradeButtonItem? RegressQuestBtnItem;

	private RegressGradeSignItem? RegressSignBtnItem;

	private readonly Dictionary<EActivityRegressEntranceType, ActivityRegressEntryItemPanel> ActivityRecallEntryMap = new Dictionary<EActivityRegressEntranceType, ActivityRegressEntryItemPanel>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(7, typeof(UUITexture)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIButtonComponent)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIButtonComponent)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIText)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIItem)),
			(19, typeof(UUIItem)),
			(20, typeof(UUITexture)),
			(23, typeof(UUITexture)),
			(21, typeof(UUIText)),
			(24, typeof(UUIText)),
			(22, typeof(UUIButtonComponent)),
			(25, typeof(UUIItem)),
			(26, typeof(UUIItem)),
			(27, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(9, new Action(OnSignBtnClick)),
			(22, new Action(OnSignBtnClick)),
			(11, new Action(OnShopBtnClick)),
			(13, new Action(OnQuestionBtnClick))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private IRegressGradeSignContext GetRegressNormalGradeSignContext()
	{
		return new IRegressGradeSignContext
		{
			Btn = GetButton(9),
			RedDotItem = GetItem(10),
			CurrencyTexNode = GetTexture(20),
			CurrencyText = GetText(21),
			BubbleNode = GetItem(26)
		};
	}

	private IRegressGradeSignContext GetRegressHyperGradeSignContext()
	{
		return new IRegressGradeSignContext
		{
			Btn = GetButton(22),
			RedDotItem = GetItem(25),
			CurrencyTexNode = GetTexture(23),
			CurrencyText = GetText(24),
			BubbleNode = GetItem(27)
		};
	}

	protected override void OnStart()
	{
		ActivityRegressModel.Instance.SetFirstShowChecked();
		ActivityDescriptionTypeA.SetContentByTextId("Activity_101800001_Desc");
		RegressQuestBtnItem.BindRedDot(ERedDotName.ActivityRecallTaskEntry);
		RegressSignBtnItem.BindRedDot(ERedDotName.ActivityRecallSignEntry);
		RedDotController.Instance.BindRedDot(ERedDotName.ActivityRegressQuestionnaire, GetItem(14));
		RedDotController.Instance.BindRedDot(ERedDotName.ActivityRegressShopDiscount, GetItem(12));
	}

	protected override void OnBeforeDestroy()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		RedDotController.Instance.UnBindGivenUi(ERedDotName.ActivityRegressQuestionnaire, GetItem(14));
		RedDotController.Instance.UnBindGivenUi(ERedDotName.ActivityRegressShopDiscount, GetItem(12));
		foreach (ActivityRegressEntryItemPanel value in ActivityRecallEntryMap.Values)
		{
			value.DestroyAsync();
		}
		ActivityRecallEntryMap.Clear();
		RegressSignBtnItem.Clear();
		RegressQuestBtnItem.Clear();
	}

	protected override void OnRefreshView()
	{
		RefreshTitle();
		RefreshEntrance();
		RefreshTaskProgress();
		RefreshGrade();
		RefreshSignBubble();
		RefreshDiscountBubble();
	}

	protected override void OnTimer(float gap)
	{
		RefreshTitle();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RecallActivityInfoUpdate, (Action)OnActivityUpdate);
		EventSystem.Instance.Add<int, int>(EEventName.OnCommonItemCountAnyChange, OnInventoryUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RecallActivityInfoUpdate, (Action)OnActivityUpdate);
		EventSystem.Instance.Remove<int, int>(EEventName.OnCommonItemCountAnyChange, OnInventoryUpdate);
	}

	private void OnSignBtnClick()
	{
		UiManager.Instance.OpenView(EUiViewName.ActivityRegressMainView, EActivityMainSubViewType.Sign);
	}

	private void OnShopBtnClick()
	{
		SkipTaskManager.RunByConfigId(859201);
		ActivityRegressHelper.ReportRegressLog1060();
		ActivityRegressModel.Instance.ActivityData.SetShopRedDotChecked();
	}

	private void OnQuestionBtnClick()
	{
		UiManager.Instance.OpenView(EUiViewName.ActivityRegressQuestionnaireView);
	}

	private void OnRegressQuestBtnClick(ERegressGrade grade)
	{
		UiManager.Instance.OpenView(EUiViewName.ActivityRegressTaskMainView, EActivityRegressTaskSubViewType.MainTask);
	}

	private void RefreshTitle()
	{
		TitleComponent.SetActivityBaseData(ActivityRegressModel.Instance.ActivityData);
		TitleComponent.SetTitleByText(ActivityRegressModel.Instance.ActivityData.GetTitle());
		var (flag, timeTextByText, _) = ActivityModel.Instance.GetTimeVisibleAndRemainTime(ActivityRegressModel.Instance.ActivityData);
		TitleComponent.SetTimeTextVisible(flag);
		if (flag)
		{
			TitleComponent.SetTimeTextByText(timeTextByText);
		}
	}

	private void RefreshTaskProgress()
	{
		double regressTaskProgressFloat = ActivityRegressModel.Instance.ActivityData.GetRegressTaskProgressFloat01();
		GetText(5).SetText((int)(regressTaskProgressFloat * 100.0) + "%", true);
		GetTexture(7).SetFillAmount((float)regressTaskProgressFloat);
	}

	private void RefreshGrade()
	{
		ERegressGrade grade = ActivityRegressModel.Instance.Grade;
		RegressQuestBtnItem.Grade = grade;
		RegressSignBtnItem.Grade = grade;
		GetItem(18).SetUIActive(grade == ERegressGrade.Normal);
		GetItem(19).SetUIActive(grade == ERegressGrade.Hyper);
	}

	private void RefreshEntrance()
	{
		RefreshSingleEntrance(EActivityRegressEntranceType.NewMainLine);
		RefreshSingleEntrance(EActivityRegressEntranceType.NewArea);
		RefreshRoleEntrance();
	}

	private void RefreshSingleEntrance(EActivityRegressEntranceType entryType)
	{
		Nullable regressEntrySingleConfigByType = ActivityRegressConfig.Instance.GetRegressEntrySingleConfigByType(entryType);
		ActivityRecallEntryMap[entryType].RefreshData(entryType, regressEntrySingleConfigByType);
	}

	private void RefreshRoleEntrance()
	{
		Nullable config = ActivityRegressConfig.Instance.GetSortedOpenRegressEntryConfigList()[0];
		ActivityRecallEntryMap[EActivityRegressEntranceType.NewRole1].RefreshData(EActivityRegressEntranceType.NewRole1, config);
	}

	private void OnActivityUpdate()
	{
		OnRefreshView();
	}

	private void OnInventoryUpdate(int configId, int count)
	{
		RefreshTaskProgress();
	}

	private void RefreshSignBubble()
	{
		bool flag = ActivityRegressModel.Instance.TodayFirstShowSign();
		bool flag2 = ActivityRegressModel.Instance.HasSignRewardCanClaimed();
		IRegressGradeSignContext activateContext = RegressSignBtnItem.GetActivateContext();
		bool flag3 = flag2 & flag;
		if (flag3)
		{
			IRegressRewardItemInfo latestSignRewardItemInfo = ActivityRegressModel.Instance.GetLatestSignRewardItemInfo();
			activateContext.CurrencyText.SetText("x" + latestSignRewardItemInfo.ItemCount, true);
		}
		RegressSignBtnItem.SetClaimRewardBubbleActive(flag3);
	}

	private void RefreshDiscountBubble()
	{
		GetItem(15).SetUIActive(false);
	}
}
