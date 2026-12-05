using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Activity;

[Controller(0)]
public class ActivityMatchThreeController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnOpenSubView_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public EUiViewName viewName;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<int?> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0085;
				}
				if (viewName == EUiViewName.MatchThreeSelectLevelView)
				{
					val = UiManager.Instance.OpenViewAsync(EUiViewName.MatchThreeSelectLevelView).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COnOpenSubView_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_0085;
				}
				result = false;
				goto end_IL_0007;
				IL_0085:
				result = val.GetResult().HasValue;
				end_IL_0007:;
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

	public int ActivityId;

	private bool StartRequestPending;

	private int StartRequestGeneration;

	private static ActivityMatchThreeController? _Instance;

	public static ActivityMatchThreeController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override void OnRegisterNetEvent()
	{
	}

	protected override void OnUnRegisterNetEvent()
	{
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<IReadOnlySet<int>>(EEventName.OnActivityClose, OnActivityClose);
		EventSystem.Instance.Add(EEventName.OnResetToBattleView, (Action)OnResetToBattleView);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<IReadOnlySet<int>>(EEventName.OnActivityClose, OnActivityClose);
		EventSystem.Instance.Remove(EEventName.OnResetToBattleView, (Action)OnResetToBattleView);
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_Match3GameActivityMain";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivityMatchThreeSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		ActivityId = data.Id;
		return new ActivityMatchThreeData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		if (!UiManager.Instance.IsViewOpen(EUiViewName.MatchThreeSelectLevelView) && !UiManager.Instance.IsViewOpen(EUiViewName.MatchThreeLevelDetailView) && !UiManager.Instance.IsViewOpen(EUiViewName.MatchThreeRoleSelectView) && !UiManager.Instance.IsViewOpen(EUiViewName.MatchThreePopupInfoView) && !UiManager.Instance.IsViewOpen(EUiViewName.MatchThreeGameplayView) && !UiManager.Instance.IsViewOpen(EUiViewName.MatchThreeTargetPopView) && !UiManager.Instance.IsViewOpen(EUiViewName.MatchThreeSuccessPopView) && !UiManager.Instance.IsViewOpen(EUiViewName.MatchThreeFailPopView))
		{
			return UiManager.Instance.IsViewOpen(EUiViewName.MatchThreeConfirmBoxView);
		}
		return true;
	}

	[AsyncStateMachine(typeof(_003COnOpenSubView_003Ed__12))]
	protected override UniTask<bool> OnOpenSubView(EUiViewName viewName, int activityId = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnOpenSubView_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.viewName = viewName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnOpenSubView_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public ActivityMatchThreeData? GetMatchThreeData()
	{
		List<ActivityBaseData> currentActivitiesByType = ActivityModel.Instance.GetCurrentActivitiesByType((ActivityType)116);
		if (currentActivitiesByType.Count > 0)
		{
			return currentActivitiesByType[0] as ActivityMatchThreeData;
		}
		return null;
	}

	public IReadOnlyList<MatchThreeChapterSelectData> GetAllLevelSelectData()
	{
		return GetMatchThreeData()?.GetChapterSelectDataList() ?? Array.Empty<MatchThreeChapterSelectData>();
	}

	public void OpenLevelDetail(MatchThreeChapterSelectData chapterData)
	{
		ActivityMatchThreeData matchThreeData = GetMatchThreeData();
		if (matchThreeData != null)
		{
			UiManager.Instance.OpenView(EUiViewName.MatchThreeLevelDetailView, new MatchThreeLevelDetailViewModel
			{
				ChapterData = chapterData,
				DifficultyIndex = ResolveDefaultDifficultyIndex(chapterData, matchThreeData)
			});
		}
	}

	public static int ResolveDefaultDifficultyIndex(MatchThreeChapterSelectData chapterData, ActivityMatchThreeData activityData)
	{
		if (chapterData.IsEndless || chapterData.HardLevelId <= 0 || chapterData.NormalLevelId <= 0 || !activityData.CheckChallengeComplete(chapterData.NormalLevelId) || activityData.CheckChallengeComplete(chapterData.HardLevelId))
		{
			return 0;
		}
		return 1;
	}

	public void OpenPopupInfo(MatchThreePopupInfoViewParams? param = null)
	{
		UiManager.Instance.OpenView(EUiViewName.MatchThreePopupInfoView, param ?? new MatchThreePopupInfoViewParams());
	}

	public void OpenPopupInfoByLevel(int levelId, int roleId = 0, bool includeTiles = true, int focusTileId = 0, int focusEnvId = 0)
	{
		MatchThreePopupInfoViewParams matchThreePopupInfoViewParams = ActivityMatchThreeConfig.Instance.BuildPopupInfoParams(levelId, roleId, includeTiles, focusTileId, focusEnvId);
		if (matchThreePopupInfoViewParams.HasAny)
		{
			OpenPopupInfo(matchThreePopupInfoViewParams);
		}
	}

	public void OpenRoleSelect(MatchThreeRoleSelectViewParams param)
	{
		UiManager.Instance.OpenView(EUiViewName.MatchThreeRoleSelectView, param);
	}

	public void OpenRoleInfo(int roleId, Action? onClosed = null)
	{
		if (roleId > 0)
		{
			OpenRoleSelect(new MatchThreeRoleSelectViewParams
			{
				Mode = EMatchThreeRolePopupMode.Info,
				FocusRoleId = roleId,
				OnClosed = onClosed
			});
		}
	}

	public void OpenRoleUnlock(int roleId, Action? onClosed = null)
	{
		if (roleId > 0)
		{
			OpenRoleSelect(new MatchThreeRoleSelectViewParams
			{
				Mode = EMatchThreeRolePopupMode.Unlock,
				FocusRoleId = roleId,
				OnClosed = onClosed
			});
		}
	}

	public void TryShowPendingRoleUnlockTips(Action? onAllClosed = null)
	{
		ActivityMatchThreeData matchThreeData = GetMatchThreeData();
		if (matchThreeData == null)
		{
			onAllClosed?.Invoke();
			return;
		}
		IReadOnlyList<int> pendingUnlockTipRoleIds = matchThreeData.GetPendingUnlockTipRoleIds();
		if (pendingUnlockTipRoleIds.Count == 0)
		{
			onAllClosed?.Invoke();
		}
		else
		{
			ShowUnlockTipAt(matchThreeData, pendingUnlockTipRoleIds, 0, onAllClosed);
		}
	}

	private void ShowUnlockTipAt(ActivityMatchThreeData data, IReadOnlyList<int> pending, int index, Action? onAllClosed)
	{
		if (index < 0 || index >= pending.Count)
		{
			onAllClosed?.Invoke();
			return;
		}
		int roleId = pending[index];
		OpenRoleUnlock(roleId, () =>
		{
			data.MarkRoleUnlockTipShown(roleId);
			ShowUnlockTipAt(data, pending, index + 1, onAllClosed);
		});
	}

	public void TryEnterLevel(int levelId, int roleId, Action<bool>? onFinished = null)
	{
		if (levelId <= 0 || StartRequestPending || MatchThreeController.Instance.CurrentPresenter != null)
		{
			onFinished?.Invoke(obj: false);
			return;
		}
		int requestGeneration = StartRequestGeneration;
		StartRequestPending = true;
		SendStartRequest(levelId, roleId, (string? traceId) =>
		{
			if (requestGeneration == StartRequestGeneration)
			{
				StartRequestPending = false;
				if (string.IsNullOrEmpty(traceId))
				{
					onFinished?.Invoke(obj: false);
				}
				else
				{
					MatchThreeController.Instance.Start(new MatchThreeGameplayContext(levelId, traceId, roleId));
					onFinished?.Invoke(obj: true);
				}
			}
		});
	}

	public void SendStartRequest(int levelId, int roleId, Action<string?> callback)
	{
		int requestGeneration = StartRequestGeneration;
		MatchThreeStarRequest val = MatchThreeStarRequest.Create();
		val.LevelId = levelId;
		val.JoinRole = roleId;
		Net.Instance.Call((ERequestMessageId)19959, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Expected Obj, but got Unknown
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			if (requestGeneration != StartRequestGeneration)
			{
				callback?.Invoke(null);
			}
			else
			{
				MatchThreeStarResponse val2 = (MatchThreeStarResponse)msg;
				if (val2 == null)
				{
					callback?.Invoke(null);
				}
				else if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 28482);
					callback?.Invoke(null);
				}
				else
				{
					callback?.Invoke(val2.TraceId);
					ReportLevelEnterLog(levelId, roleId, val2.TraceId);
				}
			}
		}), 0);
	}

	private void OnResetToBattleView()
	{
		InvalidateStartRequest();
		MatchThreeController instance = MatchThreeController.Instance;
		if (instance.CurrentPresenter != null || instance.Context != null)
		{
			instance.End(closeGameplayView: false);
		}
	}

	private void OnActivityClose(IReadOnlySet<int> closeActivities)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		foreach (int closeActivity in closeActivities)
		{
			ActivityBaseData? activityById = ActivityModel.Instance.GetActivityById(closeActivity);
			if (activityById != null && (int)activityById.Type == 116)
			{
				InvalidateStartRequest();
				break;
			}
		}
	}

	private void InvalidateStartRequest()
	{
		StartRequestGeneration++;
		StartRequestPending = false;
	}

	private void ReportLevelEnterLog(int levelId, int roleId, string? traceId)
	{
		if (!string.IsNullOrEmpty(traceId))
		{
			MatchThreeLevelEnterLogData logData = new MatchThreeLevelEnterLogData
			{
				i_activity_id = ActivityId,
				i_activity_type = 116,
				i_level_id = levelId,
				i_inst_diff = ActivityMatchThreeConfig.Instance.GetReportDifficulty(levelId),
				s_trace_id = traceId,
				i_role_id = roleId,
				i_i_first_pass = ((GetMatchThreeData()?.CheckChallengeComplete(levelId) ?? false) ? 1 : 0)
			};
			LogReportController.Instance.LogReport(logData);
		}
	}

	public void SendCompleteRequest(int levelId, string traceId, Dictionary<EGoalCondType, int> results, Action<bool>? callback = null)
	{
		MatchThreeEndRequest val = MatchThreeEndRequest.Create();
		val.LevelId = levelId;
		val.TraceId = traceId;
		foreach (KeyValuePair<EGoalCondType, int> result in results)
		{
			val.Results[(int)result.Key] = result.Value;
		}
		Net.Instance.Call((ERequestMessageId)29259, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			MatchThreeEndResponse val2 = (MatchThreeEndResponse)msg;
			if (val2 == null)
			{
				callback?.Invoke(obj: false);
			}
			else if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 20119);
				callback?.Invoke(obj: false);
			}
			else
			{
				if (val2.Success)
				{
					ApplyLevelCompleteLocalState(levelId, results);
				}
				callback?.Invoke(val2.Success);
			}
		}), 0);
	}

	private void ApplyLevelCompleteLocalState(int levelId, Dictionary<EGoalCondType, int> results)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		ActivityMatchThreeData matchThreeData = GetMatchThreeData();
		if (matchThreeData == null)
		{
			return;
		}
		matchThreeData.UpdateChallengeFirstPass(levelId, firstPass: true);
		Nullable levelConfig = matchThreeData.GetLevelConfig(levelId);
		if (levelConfig.HasValue)
		{
			MatchThreeLevel valueOrDefault = levelConfig.GetValueOrDefault();
			if (valueOrDefault.EndLess && results.TryGetValue(EGoalCondType.Score, out var value))
			{
				MatchThreeLevelInfo levelInfo = matchThreeData.GetLevelInfo(levelId);
				if (levelInfo == null || !levelInfo.HasScore || value > levelInfo.Score)
				{
					matchThreeData.UpdateEndlessScore(levelId, value);
				}
			}
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, matchThreeData.Id);
	}

	public static ActivityMatchThreeController GetOrCreateInstance()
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
		_Instance = new ActivityMatchThreeController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityMatchThreeController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
