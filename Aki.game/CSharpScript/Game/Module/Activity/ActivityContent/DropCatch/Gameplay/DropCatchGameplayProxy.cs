using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;
using CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Views;
using CSharpScript.Game.Module.Plot.PlotView;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay;

public class DropCatchGameplayProxy
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CStartGameplay_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DropCatchGameplayProxy _003C_003E4__this;

		public int gameplayId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DropCatchGameplayProxy CS_0024_003C_003E8__locals23 = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01f6;
					}
					CS_0024_003C_003E8__locals23.AddEvents();
					if (CS_0024_003C_003E8__locals23.GameplayViewModel == null)
					{
						CS_0024_003C_003E8__locals23.GameplayViewModel = new DropCatchGameplayViewModel();
					}
					else
					{
						if (CS_0024_003C_003E8__locals23.GameplayViewModel.GetCurGameplayId() == gameplayId)
						{
							DropCatchGameplayLogic? gameplayLogic = CS_0024_003C_003E8__locals23.GameplayLogic;
							if (gameplayLogic == null || gameplayLogic.GetGameplayState() != EDropCatchGameplayState.End)
							{
								CS_0024_003C_003E8__locals23.LogEndReport(EDropCatchGameplaySettleReason.Restart);
							}
						}
						CS_0024_003C_003E8__locals23.GameplayViewModel.Reset();
					}
					CS_0024_003C_003E8__locals23.GameplayViewModel.SetCurGameplayId(gameplayId);
					CS_0024_003C_003E8__locals23.GameplayViewModel.SetGameplayTimeStamp(string.Empty + TimeUtil.Instance.GetServerTimeStamp());
					if (CS_0024_003C_003E8__locals23.GameplayLogic == null)
					{
						CS_0024_003C_003E8__locals23.GameplayLogic = new DropCatchGameplayLogic();
					}
					CS_0024_003C_003E8__locals23.GameplayLogic.Init(CS_0024_003C_003E8__locals23);
					List<UniTask> list = new List<UniTask>();
					if (CS_0024_003C_003E8__locals23.GameplayView == null)
					{
						list.Add(UniTask<int?>.op_Implicit(UiManager.Instance.OpenViewAsync(EUiViewName.DropCatchGameplayView, CS_0024_003C_003E8__locals23)));
					}
					else
					{
						list.Add(CS_0024_003C_003E8__locals23.GameplayView.ResetView(isRestart: true));
						list.Add(CS_0024_003C_003E8__locals23.GameplayView.PlayStartSequence());
					}
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartGameplay_003Ed__6>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "DropCatchGameStart");
				val2 = CS_0024_003C_003E8__locals23.WaitAllPausePromises();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartGameplay_003Ed__6>(ref val, ref this);
					return;
				}
				goto IL_01f6;
				IL_01f6:
				val.GetResult();
				CS_0024_003C_003E8__locals23.GameplayLogic?.Ready();
				CS_0024_003C_003E8__locals23.GameplayView?.PlayCountDown(() =>
				{
					DropCatchGameplayLogic? gameplayLogic2 = CS_0024_003C_003E8__locals23.GameplayLogic;
					if (gameplayLogic2 != null && gameplayLogic2.GetGameplayState() == EDropCatchGameplayState.Ready)
					{
						CS_0024_003C_003E8__locals23.GameplayLogic?.Play();
					}
				});
				CS_0024_003C_003E8__locals23.LogStartReport();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CWaitAllPausePromises_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DropCatchGameplayProxy _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DropCatchGameplayProxy dropCatchGameplayProxy = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0097;
				}
				if (dropCatchGameplayProxy.PauseGate != null)
				{
					Log.Instance.Info((ELogModule)327, (ELogAuthor)88, "等待暂停状态", default(ReadOnlySpan<(string, object)>));
					UniTask promise = dropCatchGameplayProxy.PauseGate.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitAllPausePromises_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_0097;
				}
				goto end_IL_000e;
				IL_0097:
				val.GetResult();
				dropCatchGameplayProxy.PauseGate = null;
				Log.Instance.Info((ELogModule)327, (ELogAuthor)88, "暂停状态结束", default(ReadOnlySpan<(string, object)>));
				end_IL_000e:;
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

	private DropCatchGameplayLogic? GameplayLogic;

	private DropCatchGameplayView? GameplayView;

	private DropCatchGameplayViewModel? GameplayViewModel;

	private readonly HashSet<string> PauseReason = new HashSet<string>();

	private CustomPromise? PauseGate;

	public void RegisterView(DropCatchGameplayView view)
	{
		GameplayView = view;
	}

	[AsyncStateMachine(typeof(_003CStartGameplay_003Ed__6))]
	public UniTask StartGameplay(int gameplayId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CStartGameplay_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.gameplayId = gameplayId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartGameplay_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void PauseGameplay(string reason)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected Obj, but got Unknown
		PauseReason.Add(reason);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("reason", reason);
		buffer[1] = ("PauseCount", PauseReason.Count);
		instance.Info((ELogModule)327, (ELogAuthor)88, "外部调用暂停游戏", (ReadOnlySpan<(string, object)>)buffer);
		if (PauseReason.Count == 1)
		{
			PauseGate = new CustomPromise();
			GameplayLogic?.Pause();
			GameplayView?.Pause();
			Log.Instance.Info((ELogModule)327, (ELogAuthor)88, "暂停游戏逻辑", default(ReadOnlySpan<(string, object)>));
		}
	}

	public void ResumeGameplay(string reason)
	{
		PauseReason.Remove(reason);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("reason", reason);
		buffer[1] = ("PauseCount", PauseReason.Count);
		instance.Info((ELogModule)327, (ELogAuthor)88, "外部调用恢复游戏", (ReadOnlySpan<(string, object)>)buffer);
		if (PauseReason.Count == 0)
		{
			CustomPromise? pauseGate = PauseGate;
			if (pauseGate != null)
			{
				pauseGate.SetResult();
			}
			GameplayLogic?.Resume();
			GameplayView?.Resume();
			Log.Instance.Info((ELogModule)327, (ELogAuthor)88, "恢复游戏逻辑", default(ReadOnlySpan<(string, object)>));
		}
	}

	public void SettleGameplay(EDropCatchGameplaySettleReason reason)
	{
		GameplayLogic?.End();
		UiManager.Instance.OpenView(EUiViewName.DropCatchGameplayResultView, this);
		DropCatchGameplayController.Instance.SettleGameplay(new IDropCatchSettleGameplay
		{
			GameplayId = GameplayViewModel.GetCurGameplayId(),
			Score = GameplayViewModel.GetCurScore()
		}, () =>
		{
			LogEndReport(reason);
		});
	}

	public void OnGameplayViewDestroyed()
	{
		RemoveEvents();
		GameplayLogic?.Destroy();
		GameplayLogic = null;
		GameplayViewModel = null;
		GameplayView = null;
	}

	public void EndGameplay()
	{
		if (GameplayView != null)
		{
			UiManager.Instance.CloseView(EUiViewName.DropCatchGameplayView);
			GameplayView = null;
		}
	}

	public void UseRoleSkill()
	{
		GameplayLogic?.UseRoleSkill();
		GameplayViewModel?.AddSkillTimes();
	}

	public void AddScore(float score)
	{
		float score2 = score * GameplayLogic.GetAddScoreRate();
		GameplayViewModel?.AddScore(score2);
		GameplayView?.UpdateScore();
	}

	public float GetCurScore()
	{
		return GameplayViewModel?.GetCurScore() ?? 0f;
	}

	public int GetCurGameplayId()
	{
		return GameplayViewModel?.GetCurGameplayId() ?? 0;
	}

	public Dictionary<int, int>? GetDropItemRecord()
	{
		return GameplayViewModel?.GetDropItemRecord();
	}

	public void AddDropItemRecord(int itemId)
	{
		GameplayViewModel?.AddDropItemRecord(itemId);
	}

	public Nullable GetGameplayConfig()
	{
		int? num = GameplayViewModel?.GetCurGameplayId();
		if (!num.HasValue || num == 0)
		{
			return null;
		}
		return DropCatchConfig.Instance.GetDropCatchGameplayById(num.Value);
	}

	public DropCatchGameplayLogic? GetGameplayLogic()
	{
		return GameplayLogic;
	}

	public DropCatchGameplayViewModel? GetGameplayViewModel()
	{
		return GameplayViewModel;
	}

	public DropCatchGameplayView? GetGameplayView()
	{
		return GameplayView;
	}

	public bool GetEnableDebug()
	{
		return DropCatchGameplayController.Instance.EnableDebug;
	}

	private void LogStartReport()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (GameplayViewModel == null)
		{
			return;
		}
		int curGameplayId = GameplayViewModel.GetCurGameplayId();
		Nullable dropCatchGameplayById = DropCatchConfig.Instance.GetDropCatchGameplayById(curGameplayId);
		int? num;
		if (!dropCatchGameplayById.HasValue)
		{
			num = null;
		}
		else
		{
			DropCatchGameplay valueOrDefault = dropCatchGameplayById.GetValueOrDefault();
			num = valueOrDefault.ActivityId;
		}
		int? num2 = num;
		if (!num2.HasValue || !(ActivityModel.Instance.GetActivityById(num2.Value) is DropCatchActivityData dropCatchActivityData))
		{
			return;
		}
		DropCatchLevelData levelData = dropCatchActivityData.GetLevelData(curGameplayId);
		if (levelData == null)
		{
			return;
		}
		DropCatchGameplayStartReport dropCatchGameplayStartReport = new DropCatchGameplayStartReport();
		dropCatchGameplayStartReport.i_activity_id = num2.Value;
		dropCatchGameplayStartReport.i_inst_id = curGameplayId;
		if (ActivityModel.Instance.GetActivityCacheData(dropCatchActivityData.Id, 0, curGameplayId, 0, 0) == 0)
		{
			dropCatchGameplayStartReport.i_first_pass = -1;
		}
		else
		{
			int highestScore = levelData.HighestScore;
			int num3 = 0;
			foreach (float scoreLevel in GameplayViewModel.GetScoreLevels())
			{
				if ((float)highestScore >= scoreLevel)
				{
					num3++;
				}
			}
			dropCatchGameplayStartReport.i_first_pass = num3;
		}
		dropCatchGameplayStartReport.s_trace_id = GameplayViewModel.GetGameplayTimeStamp();
		LogReportController.Instance.LogReport(dropCatchGameplayStartReport);
	}

	private void LogEndReport(EDropCatchGameplaySettleReason reason)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		if (GameplayViewModel == null || GameplayLogic == null)
		{
			return;
		}
		int curGameplayId = GameplayViewModel.GetCurGameplayId();
		Nullable dropCatchGameplayById = DropCatchConfig.Instance.GetDropCatchGameplayById(curGameplayId);
		int? num;
		if (!dropCatchGameplayById.HasValue)
		{
			num = null;
		}
		else
		{
			DropCatchGameplay valueOrDefault = dropCatchGameplayById.GetValueOrDefault();
			num = valueOrDefault.ActivityId;
		}
		int? num2 = num;
		if (!num2.HasValue || !(ActivityModel.Instance.GetActivityById(num2.Value) is DropCatchActivityData dropCatchActivityData))
		{
			return;
		}
		DropCatchLevelData levelData = dropCatchActivityData.GetLevelData(curGameplayId);
		if (levelData == null)
		{
			return;
		}
		DropCatchGameplayEndReport dropCatchGameplayEndReport = new DropCatchGameplayEndReport();
		dropCatchGameplayEndReport.i_activity_id = num2.Value;
		dropCatchGameplayEndReport.i_inst_id = curGameplayId;
		int highestScore = levelData.HighestScore;
		float curScore = GameplayViewModel.GetCurScore();
		int num3 = 0;
		int num4 = 0;
		foreach (float scoreLevel in GameplayViewModel.GetScoreLevels())
		{
			if ((float)highestScore >= scoreLevel)
			{
				num3++;
			}
			if (curScore >= scoreLevel)
			{
				num4++;
			}
		}
		dropCatchGameplayEndReport.i_first_pass = ((num4 > num3) ? 1 : 0);
		dropCatchGameplayEndReport.s_trace_id = GameplayViewModel.GetGameplayTimeStamp();
		dropCatchGameplayEndReport.i_result = num4;
		dropCatchGameplayEndReport.i_reason = (int)reason;
		dropCatchGameplayEndReport.i_get_score = (int)curScore;
		dropCatchGameplayEndReport.i_skill_times = (int)GameplayViewModel.GetSkillTimes();
		dropCatchGameplayEndReport.i_cost_time = (int)((double)GameplayLogic.GetGameplayTimeMgr().GetTime() * TimeUtil.Instance.Millisecond);
		dropCatchGameplayEndReport.i_add_time = (int)GameplayViewModel.GetAddTime();
		Dictionary<int, int> dropItemRecord = GameplayViewModel.GetDropItemRecord();
		dropCatchGameplayEndReport.o_item_report = new List<int> { 0, 0, 0, 0 };
		foreach (KeyValuePair<int, int> item in dropItemRecord)
		{
			int key = item.Key;
			int value = item.Value;
			switch (key)
			{
			case 1:
				dropCatchGameplayEndReport.o_item_report[0] = value;
				continue;
			case 2:
				dropCatchGameplayEndReport.o_item_report[1] = value;
				continue;
			}
			Nullable dropCatchDropItemById = DropCatchConfig.Instance.GetDropCatchDropItemById(key);
			if (dropCatchDropItemById.HasValue)
			{
				DropCatchDropItem valueOrDefault2 = dropCatchDropItemById.GetValueOrDefault();
				if (valueOrDefault2.EffectType == 0)
				{
					dropCatchGameplayEndReport.o_item_report[2] = value;
					continue;
				}
			}
			dropCatchGameplayEndReport.o_item_report[3] = value;
		}
		LogReportController.Instance.LogReport(dropCatchGameplayEndReport);
		ActivityModel.Instance.SaveActivityData(dropCatchActivityData.Id, curGameplayId, 0, 0, 1);
	}

	[AsyncStateMachine(typeof(_003CWaitAllPausePromises_003Ed__25))]
	private UniTask WaitAllPausePromises()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitAllPausePromises_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitAllPausePromises_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void AddEvents()
	{
		if (!EventSystem.Instance.Has(EEventName.GuideGroupOpening, (Delegate)new Action<int, bool>(OnGuideGroupOpening)))
		{
			EventSystem.Instance.Add<int, bool>(EEventName.GuideGroupOpening, OnGuideGroupOpening);
		}
		if (!EventSystem.Instance.Has(EEventName.GuideGroupFinished, (Delegate)new Action<int>(OnGuideGroupFinished)))
		{
			EventSystem.Instance.Add<int>(EEventName.GuideGroupFinished, OnGuideGroupFinished);
		}
		if (!EventSystem.Instance.Has(EEventName.GuideGroupRest, (Delegate)new Action<int>(OnGuideGroupRest)))
		{
			EventSystem.Instance.Add<int>(EEventName.GuideGroupRest, OnGuideGroupRest);
		}
	}

	private void OnGuideGroupOpening(int groupId, bool isPreExecute)
	{
		PauseGameplay($"Guide_{groupId}");
	}

	private void OnGuideGroupFinished(int groupId)
	{
		ResumeGameplay($"Guide_{groupId}");
	}

	private void OnGuideGroupRest(int groupId)
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.GuideTutorialView) || UiManager.Instance.IsViewOpen(EUiViewName.GuideTutorialPopView))
		{
			Log.Instance.Info((ELogModule)327, (ELogAuthor)88, "引导组重置,需要等待引导界面关闭", new ReadOnlySpan<(string, object)>(("groupId", (object)groupId)));
			EventSystem.Instance.Once(EEventName.CloseView, (EUiViewName viewName, int viewId) =>
			{
				if (viewName == EUiViewName.GuideTutorialView || viewName == EUiViewName.GuideTutorialPopView)
				{
					ResumeGameplay($"Guide_{groupId}");
				}
			});
		}
		else
		{
			ResumeGameplay($"Guide_{groupId}");
		}
	}

	private void RemoveEvents()
	{
		if (EventSystem.Instance.Has(EEventName.GuideGroupOpening, (Delegate)new Action<int, bool>(OnGuideGroupOpening)))
		{
			EventSystem.Instance.Remove(EEventName.GuideGroupOpening, (Delegate)new Action<int, bool>(OnGuideGroupOpening));
		}
		if (EventSystem.Instance.Has(EEventName.GuideGroupFinished, (Delegate)new Action<int>(OnGuideGroupFinished)))
		{
			EventSystem.Instance.Remove(EEventName.GuideGroupFinished, (Delegate)new Action<int>(OnGuideGroupFinished));
		}
		if (EventSystem.Instance.Has(EEventName.GuideGroupRest, (Delegate)new Action<int>(OnGuideGroupRest)))
		{
			EventSystem.Instance.Remove(EEventName.GuideGroupRest, (Delegate)new Action<int>(OnGuideGroupRest));
		}
	}

	public void PlayFlow(string[] flowId)
	{
		ChatPopViewData param = new ChatPopViewData
		{
			FlowId = new List<string>(flowId)
		};
		UiManager.Instance.OpenView(EUiViewName.DropCatchChatPopView, param);
	}
}
