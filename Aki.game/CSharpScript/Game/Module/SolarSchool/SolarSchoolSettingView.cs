using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolSettingView : UiTickViewBase
{
	private class EComponent
	{
		public const int Caption = 0;

		public const int BtnSet = 1;

		public const int PnlListItem = 2;

		public const int ItemQuestBig = 3;

		public const int BtnLimitTimeReward = 4;

		public const int BtnNormalReward = 5;

		public const int BtnLookBack = 6;

		public const int BtnSave = 7;

		public const int BtnTuJian = 8;

		public const int BtnExit = 9;

		public const int ItemQuestSmall = 10;

		public const int PnlEmpty = 11;

		public const int TxtQuestEmpty = 12;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolSettingView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolSettingView solarSchoolSettingView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					solarSchoolSettingView.Caption = new SolarSchoolCaptionItem();
					solarSchoolSettingView.Caption.SetNavCallbacks(null, solarSchoolSettingView.CloseSelf);
					list.Add(solarSchoolSettingView.Caption.CreateThenShowByActorAsync(((UActorComponent)solarSchoolSettingView.GetItem(0)).GetOwner()));
					solarSchoolSettingView.NormalRewardButtonItem = new SolarSchoolEntranceBtnItem();
					list.Add(solarSchoolSettingView.NormalRewardButtonItem.CreateThenShowByActorAsync(((UActorComponent)solarSchoolSettingView.GetItem(5)).GetOwner()));
					solarSchoolSettingView.NormalRewardButtonItem.SetClickCallback(solarSchoolSettingView.OnBtnNormalRewardClick);
					solarSchoolSettingView.LimitTimeRewardButtonItem = new SolarSchoolEntranceBtnItem();
					list.Add(solarSchoolSettingView.LimitTimeRewardButtonItem.CreateThenShowByActorAsync(((UActorComponent)solarSchoolSettingView.GetItem(4)).GetOwner()));
					solarSchoolSettingView.LimitTimeRewardButtonItem.SetClickCallback(solarSchoolSettingView.OnBtnLimitTimeRewardClick);
					solarSchoolSettingView.GalleryBtnItem = new SolarSchoolEntranceBtnItem();
					list.Add(solarSchoolSettingView.GalleryBtnItem.CreateThenShowByActorAsync(((UActorComponent)solarSchoolSettingView.GetItem(8)).GetOwner()));
					solarSchoolSettingView.GalleryBtnItem.SetClickCallback(solarSchoolSettingView.OnBtnTuJianClick);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val2, ref this);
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
				solarSchoolSettingView.Caption.SetCloseVisible(visible: true);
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

	private SolarSchoolActivityData? ActivityData;

	private SolarSchoolCaptionItem? Caption;

	private MultiTemplateComponent? QuestList;

	private readonly List<IMultiTemplateGridData> QuestDataList = new List<IMultiTemplateGridData>();

	private SolarSchoolEntranceBtnItem? LimitTimeRewardButtonItem;

	private SolarSchoolEntranceBtnItem? NormalRewardButtonItem;

	private SolarSchoolEntranceBtnItem? GalleryBtnItem;

	private SolarSchoolSettingViewParam? SettingParam => OpenParam as SolarSchoolSettingViewParam;

	public SolarSchoolSettingView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnBtnSetClick));
		num++;
		span2[num] = (6, new Action(OnBtnLookBackClick));
		num++;
		span2[num] = (7, new Action(OnBtnSaveClick));
		num++;
		span2[num] = (9, new Action(OnBtnExitClick));
		BtnBindInfo = list2;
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
		Dictionary<int, UUIItem> templateItems = new Dictionary<int, UUIItem>
		{
			[0] = GetItem(3),
			[1] = GetItem(10)
		};
		QuestList = new MultiTemplateComponent(GetItem(2), templateItems);
		int activityId = SolarSchoolGamePlayModel.Instance.ActivityId;
		ActivityData = SolarSchoolModel.Instance.GetActivityData(activityId);
	}

	protected override void OnBeforeShow()
	{
		RefreshBtnsInfo();
		RefreshMissionList();
		RefreshLimitRewardTimeText();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.SolarSchoolGalleryUpdate, (Action)RefreshBtnsInfo);
		EventSystem.Instance.Add<int>(EEventName.SolarSchoolQuestUnlocked, OnQuestChanged);
		EventSystem.Instance.Add<int>(EEventName.SolarSchoolQuestProgressChanged, OnQuestChanged);
		EventSystem.Instance.Add<int>(EEventName.SolarSchoolQuestRewardClaimed, OnQuestChanged);
		EventSystem.Instance.Add(EEventName.SolarSchoolTimeChanged, (Action)RefreshMissionList);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.SolarSchoolGalleryUpdate, (Action)RefreshBtnsInfo);
		EventSystem.Instance.Remove<int>(EEventName.SolarSchoolQuestUnlocked, OnQuestChanged);
		EventSystem.Instance.Remove<int>(EEventName.SolarSchoolQuestProgressChanged, OnQuestChanged);
		EventSystem.Instance.Remove<int>(EEventName.SolarSchoolQuestRewardClaimed, OnQuestChanged);
		EventSystem.Instance.Remove(EEventName.SolarSchoolTimeChanged, (Action)RefreshMissionList);
	}

	private void RefreshBtnsInfo()
	{
		SolarSchoolActivityData activityData = ActivityData;
		LimitTimeRewardButtonItem.SetNumText(activityData.GetAllFinishTaskNumTextByType((SolarSchoolTaskType)1));
		LimitTimeRewardButtonItem.SetRedDotVisible(activityData.HasLimitTimeReward());
		SolarSchoolEntranceBtnItem? normalRewardButtonItem = NormalRewardButtonItem;
		SolarSchoolSettingViewParam? settingParam = SettingParam;
		normalRewardButtonItem.SetUiActive(settingParam == null || !settingParam.HideNormalRewardButton);
		NormalRewardButtonItem.SetNumText(activityData.GetAllFinishTaskNumTextByType((SolarSchoolTaskType)0));
		NormalRewardButtonItem.SetRedDotVisible(activityData.GetTaskHasReward((SolarSchoolTaskType)0));
		SolarSchoolEntranceBtnItem? galleryBtnItem = GalleryBtnItem;
		SolarSchoolSettingViewParam? settingParam2 = SettingParam;
		galleryBtnItem.SetUiActive((settingParam2 == null || !settingParam2.HideGalleryButton) && activityData.IsUnlockGallery);
		GalleryBtnItem.SetNumText(activityData.GetAllGalleryNumTextByType(SolarSchoolGalleryType.Ending));
		GalleryBtnItem.SetRedDotVisible(activityData.HasAnyGalleryRedDot());
	}

	private void RefreshMissionList()
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		List<int> unfinishedShowingQuestIdList = SolarSchoolGamePlayModel.Instance.QuestData.GetUnfinishedShowingQuestIdList();
		int num = Math.Min(unfinishedShowingQuestIdList.Count, 2);
		bool flag = num <= 0;
		UUIItem? item = GetItem(11);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		if (flag)
		{
			Nullable questDisplayByDayIndex = SolarSchoolConfig.Instance.GetQuestDisplayByDayIndex(SolarSchoolGamePlayModel.Instance.ActivityId, SolarSchoolGamePlayModel.Instance.TimeData.DayIndex);
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(12);
			object textStringId;
			if (!questDisplayByDayIndex.HasValue)
			{
				textStringId = null;
			}
			else
			{
				SolarSchoolQuestDisplay valueOrDefault = questDisplayByDayIndex.GetValueOrDefault();
				textStringId = valueOrDefault.NoQuestTips;
			}
			instance.SetLocalTextNew(text, (string?)textStringId);
		}
		QuestDataList.Clear();
		for (int i = 0; i < num; i++)
		{
			IMultiTemplateGridData multiTemplateGridData = SolarSchoolQuestNodeGridData.Create(unfinishedShowingQuestIdList[i], OnQuestClick);
			if (multiTemplateGridData != null)
			{
				QuestDataList.Add(multiTemplateGridData);
			}
		}
		QuestList?.RefreshByData(QuestDataList);
	}

	private void OnQuestChanged(int questId)
	{
		RefreshMissionList();
	}

	private void OnQuestClick(int questId)
	{
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolQuestDetailView, new SolarSchoolQuestDetailViewParam
		{
			QuestId = questId
		});
	}

	private void OnBtnTuJianClick()
	{
		Hide();
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolGalleryView);
	}

	private void OnBtnSetClick()
	{
		Hide();
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolVolumeView);
	}

	private void OnBtnSaveClick()
	{
		OpenSaveView(ESolarSchoolSaveViewMode.Save);
	}

	private void OnBtnLookBackClick()
	{
		OpenSaveView(ESolarSchoolSaveViewMode.Load);
	}

	private void OpenSaveView(ESolarSchoolSaveViewMode mode)
	{
		Hide();
		SolarSchoolSaveViewParam param = new SolarSchoolSaveViewParam(SolarSchoolGamePlayModel.Instance.ActivityId, mode, returnToSettingOnClose: true);
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolSaveView, param);
	}

	private void OnBtnLimitTimeRewardClick()
	{
		Hide();
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolLimitTimeRewardView, ActivityData);
	}

	private void OnBtnNormalRewardClick()
	{
		Hide();
		int activityId = SolarSchoolGamePlayModel.Instance.ActivityId;
		SolarSchoolModel.Instance.GetActivityData(activityId);
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolNormalRewardView, ActivityData);
	}

	private void OnBtnExitClick()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.SolarSchoolExitConfirm);
		confirmBoxDataNew.FunctionMap[2] = DoExit;
		if (!ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew))
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 退出活动确认框弹出失败，检查 ConfirmBox 配表", new ReadOnlySpan<(string, object)>(("configId", (object)595)));
		}
	}

	private void DoExit()
	{
		CloseSelf();
		if (!SolarSchoolGamePlayModel.Instance.IsInGamePlay)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 点击退出时局内已结束，跳过状态机切换", default(ReadOnlySpan<(string, object)>));
			return;
		}
		SolarSchoolGamePlayModel.Instance.LogReporter.ReportStageSettle(ESolarSchoolStageSettleType.Exit);
		SolarSchoolGamePlayModel.Instance.ChangeState(ESolarSchoolStageStateType.GameExit);
	}

	protected override void OnTick(float delta)
	{
		RefreshLimitRewardTimeText();
	}

	private void RefreshLimitRewardTimeText()
	{
		bool flag = ActivityData?.CheckIfInRewardTime() ?? false;
		SolarSchoolEntranceBtnItem? limitTimeRewardButtonItem = LimitTimeRewardButtonItem;
		if (limitTimeRewardButtonItem != null)
		{
			SolarSchoolSettingViewParam? settingParam = SettingParam;
			limitTimeRewardButtonItem.SetUiActive((settingParam == null || !settingParam.HideLimitTimeRewardButton) & flag);
		}
		if (flag)
		{
			var (flag2, timeText, _) = ActivityModel.Instance.GetTimeVisibleAndRemainTime(ActivityData, "{0}");
			if (flag2)
			{
				LimitTimeRewardButtonItem?.SetTimeText(timeText);
			}
			LimitTimeRewardButtonItem?.SetTimeTextVisible(flag2);
		}
	}
}
