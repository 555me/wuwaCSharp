using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivityRegress30MainView : ActivitySubViewBase
{
	private class EComponents
	{
		public const int TitleItem = 0;

		public const int BattlePassBtn = 1;

		public const int SignBtn = 2;

		public const int CultivateBtn = 3;

		public const int NewVersionBtn = 4;

		public const int RoleBtn = 5;

		public const int StartUpBtn = 6;

		public const int QuestionnaireBtn = 7;

		public const int ShopBtn = 8;

		public const int RoleItem = 9;

		public const int BpLevelText = 10;

		public const int BpMaxText = 11;

		public const int SignRedDotItem = 12;

		public const int BpRedDotItem = 13;

		public const int TrialRoleRedDotItem = 14;

		public const int StartViewRedDotItem = 15;

		public const int QuestionBtnRedDotRedDotItem = 16;

		public const int ShopRedDotItem = 17;

		public const int RewardBtn = 18;

		public const int RewardBtnDotItem = 19;

		public const int RewardPopup = 20;

		public const int RewardBtnFinished = 21;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityRegress30MainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0277: Unknown result type (might be due to invalid IL or missing references)
			//IL_027c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0283: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_023f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0244: Unknown result type (might be due to invalid IL or missing references)
			//IL_0247: Unknown result type (might be due to invalid IL or missing references)
			//IL_024c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0260: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityRegress30MainView activityRegress30MainView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					val2 = ((UiPanelBase)activityRegress30MainView).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_007f;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007f;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00fc;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0178;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0202;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0202:
					val.GetResult();
					if (!ActivityRegressModel.Instance.DisposableReward)
					{
						ActivityRegressController.Instance.RegressDisposableRewardRequest();
					}
					activityRegress30MainView.RewardPopupInternal = new RegressRewardPopup();
					val2 = activityRegress30MainView.RewardPopupInternal.CreateByActorAsync(((UActorComponent)activityRegress30MainView.GetItem(20)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
					break;
					IL_007f:
					val.GetResult();
					activityRegress30MainView.ActivityRegressRoleItemInternal = new ActivityRegressRoleItem();
					val2 = activityRegress30MainView.ActivityRegressRoleItemInternal.CreateThenShowByActorAsync(((UActorComponent)activityRegress30MainView.GetItem(9)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_00fc;
					IL_0178:
					val.GetResult();
					activityRegress30MainView.SignItemInternal = new SignItem();
					val2 = activityRegress30MainView.SignItemInternal.CreateThenShowByActorAsync(((UActorComponent)((ULGUIBehaviour)activityRegress30MainView.GetButton(2)).RootUIComp.Get()).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_0202;
					IL_00fc:
					val.GetResult();
					activityRegress30MainView.TitleComponent = new ActivityTitleTypeA();
					val2 = activityRegress30MainView.TitleComponent.CreateThenShowByActorAsync(((UActorComponent)activityRegress30MainView.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_0178;
				}
				val.GetResult();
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

	private SignItem? SignItemInternal;

	private ActivityRegressRoleItem? ActivityRegressRoleItemInternal;

	private RegressRewardPopup? RewardPopupInternal;

	protected override void OnRegisterComponent()
	{
		int num = 22;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 9;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickBattlePassBtn));
		num++;
		span2[num] = (5, new Action(OnClickRoleBtnBtn));
		num++;
		span2[num] = (2, new Action(OnClickSignBtnBtn));
		num++;
		span2[num] = (4, new Action(OnClickNewVersionBtnBtn));
		num++;
		span2[num] = (3, new Action(OnClickCultivateBtnBtn));
		num++;
		span2[num] = (6, new Action(OnClickStartUpBtnBtn));
		num++;
		span2[num] = (7, new Action(OnClickQuestionnaireBtnBtn));
		num++;
		span2[num] = (8, new Action(OnClickShopBtnBtn));
		num++;
		span2[num] = (18, new Action(OnClickRewardBtn));
		BtnBindInfo = list2;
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

	protected override void OnTimer(float gap)
	{
		RefreshTitle();
	}

	private void RefreshTitle()
	{
		TitleComponent.SetActivityBaseData(ActivityBaseData);
		TitleComponent.SetTitleByText(ActivityBaseData.GetTitle());
		(bool, string, long) timeVisibleAndRemainTime = GetTimeVisibleAndRemainTime();
		TitleComponent.SetTimeTextVisible(timeVisibleAndRemainTime.Item1);
		if (timeVisibleAndRemainTime.Item1)
		{
			TitleComponent.SetTimeTextByText(timeVisibleAndRemainTime.Item2);
		}
	}

	protected override void OnRefreshView()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		base.OnRefreshView();
		int currentUseTrialRole = ((ActivityRegressData)ActivityBaseData).CurrentUseTrialRole;
		ActivityRegressRoleItemInternal?.RefreshItem(currentUseTrialRole);
		Nullable localConfig = ActivityBaseData.LocalConfig;
		Activity value = localConfig.Value;
		string descTheme = value.DescTheme;
		bool flag = !StringUtils.IsEmpty(descTheme);
		TitleComponent.SetSubTitleVisible(flag);
		if (flag)
		{
			TitleComponent.SetSubTitleByTextId(descTheme);
		}
		TitleComponent.SetActivityBaseData(ActivityBaseData);
		TitleComponent.SetTitleByText(ActivityBaseData.GetTitle());
		(bool, string, long) timeVisibleAndRemainTime = GetTimeVisibleAndRemainTime();
		TitleComponent.SetTimeTextVisible(timeVisibleAndRemainTime.Item1);
		if (timeVisibleAndRemainTime.Item1)
		{
			TitleComponent.SetTimeTextByText(timeVisibleAndRemainTime.Item2);
		}
		IRegressLevelProgressData curLevelProgressData = ActivityRegressModel.Instance.ActivityData.GetCurLevelProgressData();
		GetText(10).SetText("Lv." + curLevelProgressData.Level, true);
		GetText(11).SetText("/" + curLevelProgressData.MaxLevel, true);
		SignItemInternal?.RefreshSignItem(ActivityRegressModel.Instance.Grade == ERegressGrade.Hyper, ActivityRegressModel.Instance.HasSignRewardCanClaimed());
		OnRecallActivityInfoUpdate();
	}

	protected override void OnStart()
	{
		base.OnStart();
		RedDotController.Instance.BindRedDot(ERedDotName.ActivityRegressQuestionnaire, GetItem(16));
		RedDotController.Instance.BindRedDot(ERedDotName.ActivityRegressShopDiscount, GetItem(17));
		RedDotController.Instance.BindRedDot(ERedDotName.ActivityRecallSignEntry, GetItem(12));
		RedDotController.Instance.BindRedDot(ERedDotName.ActivityRegressDisposableReward, GetItem(15));
		RedDotController.Instance.BindRedDot(ERedDotName.ActivityRegressTrialRole, GetItem(14));
		RedDotController.Instance.BindRedDot(ERedDotName.ActivityRegressBp, GetItem(13));
		RedDotController.Instance.BindRedDot(ERedDotName.ActivityRegressRewardBtn, GetItem(19));
		EventSystem.Instance.Add(EEventName.RecallActivityInfoUpdate, (Action)OnRecallActivityInfoUpdate);
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Emit(EEventName.RecallActivityInfoUpdate);
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		RedDotController.Instance.UnBindGivenUi(ERedDotName.ActivityRegressQuestionnaire, GetItem(16));
		RedDotController.Instance.UnBindGivenUi(ERedDotName.ActivityRegressShopDiscount, GetItem(17));
		RedDotController.Instance.UnBindGivenUi(ERedDotName.ActivityRecallSignEntry, GetItem(12));
		RedDotController.Instance.UnBindGivenUi(ERedDotName.ActivityRegressDisposableReward, GetItem(15));
		RedDotController.Instance.UnBindGivenUi(ERedDotName.ActivityRegressTrialRole, GetItem(14));
		RedDotController.Instance.UnBindGivenUi(ERedDotName.ActivityRegressBp, GetItem(13));
		RedDotController.Instance.UnBindGivenUi(ERedDotName.ActivityRegressRewardBtn, GetItem(19));
		EventSystem.Instance.Remove(EEventName.RecallActivityInfoUpdate, (Action)OnRecallActivityInfoUpdate);
		if (RewardPopupInternal != null)
		{
			RewardPopupInternal = null;
		}
	}

	private void OnRecallActivityInfoUpdate()
	{
		GetItem(21).SetUIActive(ActivityRegressModel.Instance.DisposableReward);
	}

	private void OnClickBattlePassBtn()
	{
		IActivityRegressMainViewOpenData activityRegressMainViewOpenData = new IActivityRegressMainViewOpenData
		{
			SubView = EActivityMainSubViewNewType.BattlePass,
			OpenType = EActivityRegressMainViewOpenDataType.Regress
		};
		ActivityRegressHelper.ReportRecallLog1023New(EReportLogEventNewType.BattlePass);
		UiManager.Instance.OpenView(EUiViewName.ActivityRegressMainView, activityRegressMainViewOpenData);
	}

	private void OnClickRoleBtnBtn()
	{
		ActivityRegressHelper.ReportRecallLog1023New(EReportLogEventNewType.TrialRole);
		ActivityRegressController.Instance.OpenTrialRoleView();
		ActivityRegressModel.Instance.ActivityData.SetTrialRoleRedDotChecked(value: true);
	}

	private void OnClickSignBtnBtn()
	{
		IActivityRegressMainViewOpenData activityRegressMainViewOpenData = new IActivityRegressMainViewOpenData
		{
			SubView = EActivityMainSubViewNewType.Sign,
			OpenType = EActivityRegressMainViewOpenDataType.Regress
		};
		ActivityRegressHelper.ReportRecallLog1023New(EReportLogEventNewType.Sign);
		UiManager.Instance.OpenView(EUiViewName.ActivityRegressMainView, activityRegressMainViewOpenData);
	}

	private void OnClickNewVersionBtnBtn()
	{
		ActivityRegressHelper.ReportRecallLog1023New(EReportLogEventNewType.NewVersion);
		UiManager.Instance.OpenView(EUiViewName.ActivityRegressNewVersionMainView);
	}

	private void OnClickCultivateBtnBtn()
	{
		IActivityRegressMainViewOpenData activityRegressMainViewOpenData = new IActivityRegressMainViewOpenData
		{
			SubView = EActivityMainSubViewNewType.Adventure,
			OpenType = EActivityRegressMainViewOpenDataType.Regress
		};
		ActivityRegressHelper.ReportRecallLog1023New(EReportLogEventNewType.Adventure);
		UiManager.Instance.OpenView(EUiViewName.ActivityRegressMainView, activityRegressMainViewOpenData);
	}

	private void OnClickStartUpBtnBtn()
	{
		UiManager.Instance.OpenView(EUiViewName.ActivityRegressStartupView, true);
	}

	private void OnClickQuestionnaireBtnBtn()
	{
		UiManager.Instance.OpenView(EUiViewName.ActivityRegressQuestionnaireView);
	}

	private void OnClickShopBtnBtn()
	{
		SkipTaskManager.RunByConfigId(859201);
		ActivityRegressHelper.ReportRegressLog1060();
		ActivityRegressModel.Instance.ActivityData.SetShopRedDotChecked();
	}

	private void OnClickRewardBtn()
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		ActivityRegressModel.Instance.ActivityData.SetRegressRewardBtnReached();
		ERegressGrade grade = ActivityRegressModel.Instance.Grade;
		List<(InventoryDefine.IGetItemData, int)> regressRewardList = GetRegressRewardList(grade);
		List<RegressRewardTuple> list = new List<RegressRewardTuple>();
		foreach (var item in regressRewardList)
		{
			list.Add(new RegressRewardTuple
			{
				Id = item.Item1.ItemId,
				Num = item.Item2,
				Received = !ActivityRegressModel.Instance.ActivityData.CheckDisposableRewardRedDot()
			});
		}
		UUIItem mountItem = ((ULGUIBehaviour)GetButton(18)).RootUIComp.Get();
		RegressRewardPopupData data = new RegressRewardPopupData
		{
			RewardLists = list.ToArray(),
			MountItem = mountItem,
			PosBias = FVector.ZeroVector
		};
		RewardPopupInternal.Refresh(data);
	}

	public List<(InventoryDefine.IGetItemData, int)> GetRegressRewardList(ERegressGrade grade)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		Nullable regressDisposableReward = ActivityRegressConfig.Instance.GetRegressDisposableReward(ActivityRegressModel.Instance.ActivityId);
		List<(InventoryDefine.IGetItemData, int)> list = new List<(InventoryDefine.IGetItemData, int)>();
		if (!regressDisposableReward.HasValue)
		{
			return list;
		}
		RewardConfig instance = RewardConfig.Instance;
		RegressDisposableReward value;
		int id;
		if (grade != ERegressGrade.Hyper)
		{
			value = regressDisposableReward.Value;
			id = value.DropId;
		}
		else
		{
			value = regressDisposableReward.Value;
			id = value.HighDropId;
		}
		Nullable dropPackage = instance.GetDropPackage(id);
		if (!dropPackage.HasValue)
		{
			return list;
		}
		DropPackage value2 = dropPackage.Value;
		foreach (DicIntInt item in value2.DropPreviewIter())
		{
			DicIntInt current = item;
			list.Add((new InventoryDefine.GetItemData(current.Key, 0), current.Value));
		}
		return list;
	}

	protected override void OnBeforeHide()
	{
		base.OnBeforeHide();
		UUIItem? item = GetItem(21);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		RewardPopupInternal?.SetActive(visibility: false);
	}
}
