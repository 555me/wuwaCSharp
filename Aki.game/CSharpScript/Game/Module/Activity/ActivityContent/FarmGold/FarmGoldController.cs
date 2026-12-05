using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.View.InstanceEntrance;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Activity.ActivityContent.FarmGold;

[Controller(0)]
public class FarmGoldController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenDefaultFarmGoldView_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FarmGoldController _003C_003E4__this;

		private Dictionary<int, ActivityBaseData>.ValueCollection.Enumerator _003C_003E7__wrap1;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FarmGoldController farmGoldController = _003C_003E4__this;
			bool result;
			try
			{
				if (num != 0)
				{
					Dictionary<int, ActivityBaseData> allActivityMap = ActivityModel.Instance.GetAllActivityMap();
					_003C_003E7__wrap1 = allActivityMap.Values.GetEnumerator();
				}
				try
				{
					Awaiter<bool> val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00ae;
					}
					while (_003C_003E7__wrap1.MoveNext())
					{
						ActivityBaseData current = _003C_003E7__wrap1.Current;
						if (!(current is FarmGoldData))
						{
							continue;
						}
						val = farmGoldController.OpenFarmGoldEntranceView(current.Id).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenDefaultFarmGoldView_003Ed__21>(ref val, ref this);
							return;
						}
						goto IL_00ae;
					}
					goto end_IL_002e;
					IL_00ae:
					result = val.GetResult();
					goto end_IL_000e;
					end_IL_002e:;
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003C_003E7__wrap1/*cast due to constrained. prefix*/).Dispose();
					}
				}
				_003C_003E7__wrap1 = default;
				Log.Instance.Info((ELogModule)199, (ELogAuthor)28, "找不到FarmGold活动", default(ReadOnlySpan<(string, object)>));
				result = false;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenFarmGoldEntranceView_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int activityId;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					FarmGoldData farmGoldData = ActivityModel.Instance.GetActivityById(activityId) as FarmGoldData;
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, farmGoldData.Id);
					CustomPromise<bool> customPromise = new CustomPromise<bool>();
					UiManager.Instance.OpenView(EUiViewName.FarmGoldInstanceEntranceView, farmGoldData, (bool isSuccess, int _) =>
					{
						customPromise.SetResult(isSuccess);
					});
					val = customPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenFarmGoldEntranceView_003Ed__22>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	public bool IfLeaveInstanceDungeonWhenMainViewClose;

	private int EnterInstanceLevelIndex;

	private int InitLevelIndexInternal;

	private static FarmGoldController? _Instance;

	public int InitLevelIndex
	{
		get
		{
			int initLevelIndexInternal = InitLevelIndexInternal;
			InitLevelIndexInternal = 0;
			return initLevelIndexInternal;
		}
	}

	public static FarmGoldController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_FarmGoldMain";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new FarmGoldSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new FarmGoldData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.LeaveInstanceDungeonConfirm, (Action)OnLeaveInstanceDungeonConfirm);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.LeaveInstanceDungeonConfirm, (Action)OnLeaveInstanceDungeonConfirm);
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)24429, (Action<IMessage, CallbackStatus>)FarmGoldLevelNotify);
		Net.Instance.Register((ENotifyMessageId)20566, (Action<IMessage, CallbackStatus>)OnFarmGoldResultNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)24429);
		Net.Instance.UnRegister((ENotifyMessageId)20566);
	}

	private void OnLeaveInstanceDungeonConfirm()
	{
		if (InstanceDungeonEntranceModel.Instance.IsFarmGoldInstanceDungeon())
		{
			RequestExitDungeon();
		}
	}

	public void RequestExitDungeon()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		FarmGoldResultRequest val = new FarmGoldResultRequest();
		Net.Instance.Call((ERequestMessageId)20486, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			if ((int)(FarmGoldResultResponse)msg == 0)
			{
				InstanceDungeonEntranceController.Instance.LeaveInstanceDungeonRequest((LeaveInstWay)0);
			}
		}), 0);
	}

	public void RequestSetDifficulty(int activityId, int insId, int diff)
	{
		FarmGoldLevelDiffRequest val = FarmGoldLevelDiffRequest.Create();
		val.ActivityId = activityId;
		val.InstId = insId;
		val.Diff = diff;
		Net.Instance.Call((ERequestMessageId)19651, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			FarmGoldLevelDiffResponse val2 = (FarmGoldLevelDiffResponse)msg;
			if (val2 != null && (int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 26415);
			}
			(ActivityModel.Instance.GetActivityById(activityId) as FarmGoldData)?.SetInsDifficult(insId, diff);
			EventSystem.Instance.Emit(EEventName.OnRefreshInstancedRecommendLevel);
		}), 0);
	}

	private void FarmGoldLevelNotify(IMessage? msg, CallbackStatus? status = null)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		FarmGoldLevelNotify val = (FarmGoldLevelNotify)msg;
		if (ActivityModel.Instance.GetActivityById(val.ActivityId) is FarmGoldData farmGoldData)
		{
			if (val.LevelPlayTasks != null)
			{
				farmGoldData.RefreshLevelData(val.LevelPlayTasks);
			}
			farmGoldData.PhraseRewardInfo();
			if (UiManager.Instance.IsViewOpen(EUiViewName.ActivityRewardPopUpView))
			{
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRewardPopUpView, farmGoldData.GetRewardViewData());
			}
			EventSystem.Instance.Emit(EEventName.FarmGoldRefreshRewardRedDot, val.ActivityId);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, val.ActivityId);
		}
	}

	public void RequestFarmGoldPoint(int activityId, List<int> ids)
	{
		if (ids == null || ids.Count <= 0)
		{
			return;
		}
		FarmGoldPointRepeatedRequest val = FarmGoldPointRepeatedRequest.Create();
		val.ActivityId = activityId;
		val.Ids.AddRange((IEnumerable<int>)ids);
		Net.Instance.Call((ERequestMessageId)29763, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			FarmGoldPointRepeatedResponse val2 = (FarmGoldPointRepeatedResponse)msg;
			if (val2 != null && (int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 18879);
			}
			else if (val2 != null && (int)val2.ErrorCode == 0)
			{
				FarmGoldData farmGoldData = ActivityModel.Instance.GetActivityById(activityId) as FarmGoldData;
				farmGoldData?.AddFinishPointId(ids);
				if (UiManager.Instance.IsViewOpen(EUiViewName.ActivityRewardPopUpView))
				{
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRewardPopUpView, farmGoldData.GetRewardPopUpViewData());
				}
				EventSystem.Instance.Emit(EEventName.FarmGoldRefreshRewardRedDot, activityId);
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityId);
			}
		}), 0);
	}

	public void RequestFarmGoldLevelPlay(int activityId, List<int> instIds)
	{
		if (instIds == null || instIds.Count <= 0)
		{
			return;
		}
		FarmGoldLevelPlayRepeatedRequest val = FarmGoldLevelPlayRepeatedRequest.Create();
		val.ActivityId = activityId;
		val.InstIdList.AddRange((IEnumerable<int>)instIds);
		Net.Instance.Call((ERequestMessageId)21472, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			FarmGoldLevelPlayRepeatedResponse val2 = (FarmGoldLevelPlayRepeatedResponse)msg;
			if (val2 != null && (int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 16947);
			}
			else if (val2 != null && (int)val2.ErrorCode == 0)
			{
				FarmGoldData farmGoldData = ActivityModel.Instance.GetActivityById(activityId) as FarmGoldData;
				farmGoldData?.FinishLevelReward(instIds);
				if (UiManager.Instance.IsViewOpen(EUiViewName.ActivityRewardPopUpView))
				{
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRewardPopUpView, farmGoldData.GetRewardPopUpViewData());
				}
				EventSystem.Instance.Emit(EEventName.FarmGoldRefreshRewardRedDot, activityId);
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityId);
			}
		}), 0);
	}

	private void OnFarmGoldResultNotify(IMessage? msg, CallbackStatus? status = null)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		FarmGoldResultNotify val = (FarmGoldResultNotify)msg;
		bool flag = (int)val.ErrorCode > 0;
		if (flag)
		{
			ErrorCodeController.Instance.OpenErrorCodeTipView(val.ErrorCode, 20566);
		}
		Action onClickQuit = () =>
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon();
		};
		RewardExploreConfirmButtonData item = new RewardExploreConfirmButtonData
		{
			ButtonTextId = "ConfirmBox_217_ButtonText_0",
			DescriptionTextId = null,
			IsTimeDownCloseView = false,
			IsClickedCloseView = true,
			OnClickedCallback = (int _) =>
			{
				onClickQuit();
			}
		};
		Action onClickFight = () =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			InstanceDungeonController.Instance.SingleInstReChallengeRequest();
		};
		RewardExploreConfirmButtonData item2 = new RewardExploreConfirmButtonData
		{
			ButtonTextId = "ConfirmBox_217_ButtonText_1",
			DescriptionTextId = "FarmGoldHighestPoint",
			DescriptionArgs = new List<object> { val.HisPoint.ToString() },
			IsTimeDownCloseView = false,
			IsClickedCloseView = false,
			OnClickedCallback = (int _) =>
			{
				onClickFight();
			}
		};
		Action onClickBack = () =>
		{
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			FarmGoldData currentActivityData = GetCurrentActivityData();
			if (currentActivityData == null)
			{
				InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon();
			}
			else
			{
				IfLeaveInstanceDungeonWhenMainViewClose = true;
				InitLevelIndexInternal = EnterInstanceLevelIndex;
				FarmGoldMapMark farmGoldMarkByActivityId = FarmGoldConfig.Instance.GetFarmGoldMarkByActivityId(currentActivityData.Id);
				int entranceId = farmGoldMarkByActivityId.EntranceId;
				UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.EnterEntrance(entranceId));
			}
		};
		RewardExploreConfirmButtonData item3 = new RewardExploreConfirmButtonData
		{
			ButtonTextId = "Activity_103300004_DungeonEndButton",
			DescriptionTextId = null,
			IsTimeDownCloseView = false,
			IsClickedCloseView = true,
			OnClickedCallback = (int _) =>
			{
				onClickBack();
			}
		};
		RewardExploreRecordData rewardExploreRecordData = new RewardExploreRecordData
		{
			TitleTextId = "FarmGoldCurrentPoint",
			Record = val.CurPoint.ToString(),
			IsNewRecord = (val.CurPoint >= val.HisPoint)
		};
		ItemRewardController.Instance.OpenExploreRewardView(flag ? 3021 : 3022, !flag && val.Succ, null, flag ? null : rewardExploreRecordData, null, flag ? new List<IRewardExploreConfirmButton> { item } : new List<IRewardExploreConfirmButton> { item2, item3 });
	}

	[AsyncStateMachine(typeof(_003COpenDefaultFarmGoldView_003Ed__21))]
	public UniTask<bool> OpenDefaultFarmGoldView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenDefaultFarmGoldView_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenDefaultFarmGoldView_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenFarmGoldEntranceView_003Ed__22))]
	public UniTask<bool> OpenFarmGoldEntranceView(int activityId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenFarmGoldEntranceView_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.activityId = activityId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenFarmGoldEntranceView_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OpenTempFarmGoldEntranceView()
	{
		FarmGoldData activityData = CreateTempActivityData();
		ActivityInstanceEntranceData param = CreateViewData(activityData);
		UiManager.Instance.OpenView(EUiViewName.ActivityInstanceEntranceView, param);
	}

	private FarmGoldData CreateTempActivityData()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected Obj, but got Unknown
		FarmGoldData farmGoldData = new FarmGoldData();
		ActivityData val = new ActivityData
		{
			Id = 100805001,
			Type = (ActivityType)33
		};
		val.FarmGoldInfo = new FarmGoldInfo();
		foreach (FarmGoldActivity item in FarmGoldConfig.Instance.GetAllFarmGoldActivity())
		{
			FarmGoldActivity current = item;
			FarmGoldLevelPlayInfo val2 = new FarmGoldLevelPlayInfo
			{
				InstId = current.InstId,
				Point = 0,
				StartTime = 0,
				IsOpen = true,
				LevelRewardGet = false,
				Difficulty = 1
			};
			val.FarmGoldInfo.LevelPlayTasks.Add(val2);
		}
		farmGoldData.Init(val);
		farmGoldData.Phrase(val);
		return farmGoldData;
	}

	private ActivityInstanceEntranceData CreateViewData(FarmGoldData activityData)
	{
		ActivityEntrancePointData activityEntrancePointData = ActivityEntrancePointData.Create(activityData.GetCurrentFullScore(), 0, ERedDotName.FarmGoldReward, activityData.Id, activityData.GetRewardViewData(), activityData.GetScoreDesc, () =>
		{
			UiManager.Instance.OpenView(EUiViewName.ActivityRewardPopUpView, activityData.GetRewardPopUpViewData(), (bool success, int viewId) =>
			{
				UiManager.Instance.GetViewByName(EUiViewName.ActivityInstanceEntranceView)?.AddChildViewById(viewId);
			});
		});
		ActivityEntranceDescInfoData activityEntranceDescInfoData = ActivityEntranceDescInfoData.Create(activityData.GetLevelNameTextByIndex, activityData.GetLevelDescTextByIndex, activityData.GetLevelRecommendElementByIndex);
		string farmGoldEntranceName = FarmGoldConfig.Instance.GetFarmGoldEntranceName();
		string farmGoldEntranceSpritePath = FarmGoldConfig.Instance.GetFarmGoldEntranceSpritePath();
		int farmGoldEntranceHelpId = FarmGoldConfig.Instance.GetFarmGoldEntranceHelpId();
		ActivityEntranceCaptionItemData activityEntranceCaptionItemData = ActivityEntranceCaptionItemData.Create(farmGoldEntranceName, farmGoldEntranceSpritePath, farmGoldEntranceHelpId);
		List<ActivityEntranceSelectItemBaseData> list = new List<ActivityEntranceSelectItemBaseData>();
		List<FarmGoldLevelData> allLevelData = activityData.GetAllLevelData();
		for (int num = 0; num < allLevelData.Count; num++)
		{
			int num2 = num;
			ActivityEntranceSelectItemBaseData item = ActivityEntranceSelectItemBaseData.Create(num2, num2, null, activityData.GetLevelNameTextByIndex, activityData.GetLevelDescTextByIndex, activityData.GetLevelSubTitleTextByIndex, activityData.GetLevelLockStateByIndex, activityData.GetLevelInstanceDungeonIdByIndex, activityData.GetLevelUnlockTextByIndex, activityData.GetLevelFinishStateByIndex, activityData.GetLevelRecommendLevelByIndex, activityData.GetLevelDifficultIndexByIndex, activityData.GetLevelBgByIndex, (int dataIndex) =>
			{
				activityData.GetLevelDataByIndex(dataIndex)?.SaveOpenState();
			}, activityData.GetLevelRedDotStateByIndex);
			list.Add(item);
		}
		ActivityEntranceSelectItemData selectData = ActivityEntranceSelectItemData.Create(list);
		IReadOnlyList<FarmGoldDifficulty> allDifficultData = FarmGoldConfig.Instance.GetFarmGoldAllDifficult();
		List<ActivityEntranceDropDownContentData> list2 = new List<ActivityEntranceDropDownContentData>();
		for (int num3 = 0; num3 < allDifficultData.Count; num3++)
		{
			ActivityEntranceDropDownContentData item2 = ActivityEntranceDropDownContentData.Create(num3, (int dataIndex) =>
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				FarmGoldDifficulty val = allDifficultData[dataIndex];
				int id = val.Id;
				return activityData.GetDifficultTogText(id);
			}, (int dataIndex) =>
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				FarmGoldDifficulty val = allDifficultData[dataIndex];
				int id = val.Id;
				return activityData.GetDifficultTitle(id);
			}, (int dataIndex) =>
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				FarmGoldDifficulty val = allDifficultData[dataIndex];
				int id = val.Id;
				return activityData.GetDifficultRecommendLevel(id);
			}, (ActivityInstanceEntranceData entranceData, int dataIndex) =>
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				FarmGoldDifficulty val = allDifficultData[dataIndex];
				int id = val.Id;
				int valueOrDefault = (entranceData.GetActivityEntranceSelectItemData()?.GetCurrentSelectData()?.GetInstanceDungeonId()).GetValueOrDefault();
				RequestSetDifficulty(activityData.Id, valueOrDefault, id);
			});
			list2.Add(item2);
		}
		int instId = selectData.GetCurrentSelectData()?.GetInstanceDungeonId() ?? 0;
		FarmGoldLevelData levelInfoByInstId = activityData.GetLevelInfoByInstId(instId);
		ActivityEntranceDropDownData activityEntranceDropDownData = ActivityEntranceDropDownData.Create(list2.ToArray(), levelInfoByInstId?.GetSelectDifficultIndex() ?? 0);
		ActivityEntranceMonsterPreviewData activityEntranceMonsterPreviewData = ActivityEntranceMonsterPreviewData.Create((int dataIndex) => activityData.GetLevelDataByIndex(dataIndex)?.GetMonsterTips() ?? "", (int dataIndex) => activityData.GetLevelDataByIndex(dataIndex)?.GetMonsterPreviewState() ?? false, (int dataIndex) => activityData.GetLevelDataByIndex(dataIndex)?.GetInstId() ?? 0, (int dataIndex) =>
		{
			UiManager.Instance.OpenView(EUiViewName.InstanceDungeonMonsterPreView, activityData.GetLevelDataByIndex(dataIndex)?.GetInstId());
		});
		return ActivityInstanceEntranceData.Create(activityEntrancePointData, activityEntranceDescInfoData, selectData, activityEntranceCaptionItemData, activityEntranceDropDownData, activityEntranceMonsterPreviewData, () =>
		{
			ActivityEntranceItemData currentSelectData = selectData.GetCurrentSelectData();
			if (currentSelectData != null)
			{
				FarmGoldLevelData levelDataByIndex = activityData.GetLevelDataByIndex(currentSelectData.GetSelectDataIndex());
				if (levelDataByIndex != null)
				{
					HandleDoubleConfirmSoloEnterDungeon(levelDataByIndex);
				}
			}
		});
	}

	public void HandleDoubleConfirmSoloEnterDungeon(FarmGoldLevelData levelData)
	{
		InstanceDungeonModel.Instance.InstanceContinue = false;
		int instId = levelData.GetInstId();
		if (InstanceDungeonEntranceModel.Instance.IsDungeonArchiveActivate(instId) && InstanceDungeonEntranceModel.Instance.HasDungeonArchive(instId))
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.DungeonContinuePlayConfirm);
			Action value = () =>
			{
				InstanceDungeonModel.Instance.InstanceContinue = true;
				HandleSoloEnterDungeon(levelData);
			};
			Action value2 = () =>
			{
				HandleSoloEnterDungeon(levelData);
			};
			Action value3 = () =>
			{
				ConfirmBoxController.Instance.CloseConfirmBoxView();
			};
			confirmBoxDataNew.IsEscViewTriggerCallBack = false;
			confirmBoxDataNew.FunctionMap[2] = value;
			confirmBoxDataNew.FunctionMap[1] = value2;
			confirmBoxDataNew.FunctionMap[-1] = value3;
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			HandleSoloEnterDungeon(levelData);
		}
	}

	private void HandleSoloEnterDungeon(FarmGoldLevelData levelData)
	{
		EnterInstanceLevelIndex = levelData.GetIndex();
		int instId = levelData.GetInstId();
		InstanceDungeonEntranceModel.Instance.InstanceId = instId;
		FarmGoldData.CurrentSelectEntranceId = levelData.GetInstanceEntranceId();
		InstanceDungeonEntranceModel.Instance.EntranceId = levelData.GetInstanceEntranceId();
		InstanceDungeonEntranceController.Instance.ContinueEntranceFlow();
	}

	public bool CheckInFarmGold()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigInstanceDungeonById.GetConfig(CreatureModel.Instance.GetInstanceId(), true);
		if (config.HasValue)
		{
			InstanceDungeon value = config.Value;
			if (value.InstSubType == 25)
			{
				return GameModeController.Instance.IsInInstance();
			}
		}
		return false;
	}

	public FarmGoldData? GetCurrentActivityData()
	{
		List<ActivityBaseData> activitiesByType = ActivityModel.Instance.GetActivitiesByType(33);
		if (activitiesByType.Count <= 0)
		{
			return null;
		}
		return activitiesByType[0] as FarmGoldData;
	}

	public static FarmGoldController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new FarmGoldController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FarmGoldController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
