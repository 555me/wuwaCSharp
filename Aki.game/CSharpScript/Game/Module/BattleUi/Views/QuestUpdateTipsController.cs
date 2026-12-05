using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class QuestUpdateTipsController : MissionPanelControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowQuestUpdateTipsHandle_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ShowQuestUpdateTipsProcess process;

		public QuestUpdateTipsController _003C_003E4__this;

		private QuestUpdateTipsShowData _003Cinfo_003E5__2;

		private int _003CtargetQuestId_003E5__3;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0287: Unknown result type (might be due to invalid IL or missing references)
			//IL_028c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0294: Unknown result type (might be due to invalid IL or missing references)
			//IL_0375: Unknown result type (might be due to invalid IL or missing references)
			//IL_037a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0382: Unknown result type (might be due to invalid IL or missing references)
			//IL_044d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0452: Unknown result type (might be due to invalid IL or missing references)
			//IL_045a: Unknown result type (might be due to invalid IL or missing references)
			//IL_054b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0550: Unknown result type (might be due to invalid IL or missing references)
			//IL_0558: Unknown result type (might be due to invalid IL or missing references)
			//IL_040f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0414: Unknown result type (might be due to invalid IL or missing references)
			//IL_0418: Unknown result type (might be due to invalid IL or missing references)
			//IL_041d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0318: Unknown result type (might be due to invalid IL or missing references)
			//IL_032c: Expected Obj, but got Unknown
			//IL_0337: Unknown result type (might be due to invalid IL or missing references)
			//IL_033c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0340: Unknown result type (might be due to invalid IL or missing references)
			//IL_0345: Unknown result type (might be due to invalid IL or missing references)
			//IL_0249: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0252: Unknown result type (might be due to invalid IL or missing references)
			//IL_0257: Unknown result type (might be due to invalid IL or missing references)
			//IL_0432: Unknown result type (might be due to invalid IL or missing references)
			//IL_0434: Unknown result type (might be due to invalid IL or missing references)
			//IL_035a: Unknown result type (might be due to invalid IL or missing references)
			//IL_035c: Unknown result type (might be due to invalid IL or missing references)
			//IL_050d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0512: Unknown result type (might be due to invalid IL or missing references)
			//IL_0516: Unknown result type (might be due to invalid IL or missing references)
			//IL_051b: Unknown result type (might be due to invalid IL or missing references)
			//IL_026c: Unknown result type (might be due to invalid IL or missing references)
			//IL_026e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0530: Unknown result type (might be due to invalid IL or missing references)
			//IL_0532: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestUpdateTipsController CS_0024_003C_003E8__locals33 = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				Quest quest;
				bool flag;
				switch (num)
				{
				default:
					_003Cinfo_003E5__2 = process.Info;
					if (_003Cinfo_003E5__2 == null)
					{
						result = true;
					}
					else
					{
						_003CtargetQuestId_003E5__3 = _003Cinfo_003E5__2.QuestId;
						quest = QuestNewModel.Instance.GetQuest(_003CtargetQuestId_003E5__3);
						if (quest == null)
						{
							result = true;
						}
						else
						{
							quest.IsNewQuest = false;
							if (!_003Cinfo_003E5__2.IsSkipAnim)
							{
								Log.Instance.Info((ELogModule)6, (ELogAuthor)19, "MissionPanel: 开始执行任务更新提示流程", new ReadOnlySpan<(string, object)>(("questId", (object)_003CtargetQuestId_003E5__3)));
								CS_0024_003C_003E8__locals33.MissionSequenceType = EQuestUpdateTipsStep.QuestUpdateStart;
								if (!CS_0024_003C_003E8__locals33.CheckMissionItemViewShowEmptyHandle())
								{
									Log.Instance.Info((ELogModule)6, (ELogAuthor)19, "MissionPanel:QuestUpdateStart - MissionOut开始播放", new ReadOnlySpan<(string, object)>(("questId", (object)_003CtargetQuestId_003E5__3)));
									CS_0024_003C_003E8__locals33.SetQuestUpdateTipsViewVisible(bVisible: false);
									CS_0024_003C_003E8__locals33.QuestUpdateStartMissionOutPromise = new CustomPromise<bool>();
									CS_0024_003C_003E8__locals33.SequencePlayer.PlayLevelSequenceByName("MissionOut");
									val = CS_0024_003C_003E8__locals33.QuestUpdateStartMissionOutPromise.Promise.GetAwaiter();
									if (!val.IsCompleted)
									{
										num = (_003C_003E1__state = 0);
										_003C_003Eu__1 = val;
										_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CShowQuestUpdateTipsHandle_003Ed__20>(ref val, ref this);
										return;
									}
									goto IL_01b5;
								}
								goto IL_01bd;
							}
							QuestNewController.Instance.RequestTrackQuest(_003CtargetQuestId_003E5__3, bTrack: true, ERequestTrackOperate.None);
							CS_0024_003C_003E8__locals33.QuestUpdateTipsEnd(process);
							result = true;
						}
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01b5;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02a3;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0391;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0469;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0567;
					}
					IL_01b5:
					val.GetResult();
					goto IL_01bd;
					IL_01bd:
					quest = QuestNewModel.Instance.GetQuest(_003CtargetQuestId_003E5__3);
					if (quest != null)
					{
						Log.Instance.Info((ELogModule)6, (ELogAuthor)19, "MissionPanel:QuestUpdateStart - MISSION_IN开始播放", new ReadOnlySpan<(string, object)>(("questId", (object)_003CtargetQuestId_003E5__3)));
						CS_0024_003C_003E8__locals33.QuestUpdateTipsView.OnBeforePlayShowSequence(_003Cinfo_003E5__2);
						CS_0024_003C_003E8__locals33.SetQuestUpdateTipsViewVisible(bVisible: true);
						CS_0024_003C_003E8__locals33.QuestUpdateStartMissionInPromise = new CustomPromise<bool>();
						CS_0024_003C_003E8__locals33.SequencePlayer.PlayLevelSequenceByName("MissionIn");
						val = CS_0024_003C_003E8__locals33.QuestUpdateStartMissionInPromise.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CShowQuestUpdateTipsHandle_003Ed__20>(ref val, ref this);
							return;
						}
						goto IL_02a3;
					}
					CS_0024_003C_003E8__locals33.MissionSequenceType = EQuestUpdateTipsStep.QuestUpdateEnd;
					goto IL_047a;
					IL_0399:
					Log.Instance.Info((ELogModule)6, (ELogAuthor)19, "MissionPanel:QuestUpdateEnd - MISSION_OUT开始播放", new ReadOnlySpan<(string, object)>(("questId", (object)_003CtargetQuestId_003E5__3)));
					CS_0024_003C_003E8__locals33.MissionSequenceType = EQuestUpdateTipsStep.QuestUpdateEnd;
					CS_0024_003C_003E8__locals33.SetQuestUpdateTipsViewVisible(bVisible: true);
					CS_0024_003C_003E8__locals33.QuestUpdateTipsView.OnBeforePlayHideSequence();
					CS_0024_003C_003E8__locals33.QuestUpdateEndMissionOutPromise = new CustomPromise<bool>();
					CS_0024_003C_003E8__locals33.SequencePlayer.PlayLevelSequenceByName("MissionOut");
					val = CS_0024_003C_003E8__locals33.QuestUpdateEndMissionOutPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CShowQuestUpdateTipsHandle_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_0469;
					IL_0469:
					val.GetResult();
					goto IL_047a;
					IL_02a3:
					val.GetResult();
					if (!CS_0024_003C_003E8__locals33.QuestUpdateTipsTrackBtnClick)
					{
						CS_0024_003C_003E8__locals33.MissionSequenceType = EQuestUpdateTipsStep.QuestUpdateStay;
						Log.Instance.Info((ELogModule)6, (ELogAuthor)19, "MissionPanel:QuestUpdateStay", new ReadOnlySpan<(string, object)>(("questId", (object)_003CtargetQuestId_003E5__3)));
						float timerStayTime = CS_0024_003C_003E8__locals33.GetTimerStayTime(_003Cinfo_003E5__2.QuestId);
						CS_0024_003C_003E8__locals33.QuestUpdateStayPromise = new CustomPromise<bool>();
						CS_0024_003C_003E8__locals33.StayTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
						{
							CS_0024_003C_003E8__locals33.QuestUpdateStayPromise?.SetResult(true);
						}), timerStayTime, (Stat)null, (string)null, true, 1f);
						val = CS_0024_003C_003E8__locals33.QuestUpdateStayPromise.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CShowQuestUpdateTipsHandle_003Ed__20>(ref val, ref this);
							return;
						}
						goto IL_0391;
					}
					goto IL_0399;
					IL_0567:
					val.GetResult();
					break;
					IL_047a:
					Log.Instance.Info((ELogModule)6, (ELogAuthor)19, "MissionPanel:QuestUpdateEnd - MISSION_IN开始播放", new ReadOnlySpan<(string, object)>(("questId", (object)_003CtargetQuestId_003E5__3)));
					EventSystem.Instance.Emit(EEventName.QuestUpdateTipsEndSequenceStart);
					CS_0024_003C_003E8__locals33.SetQuestUpdateTipsViewVisible(bVisible: false);
					flag = CS_0024_003C_003E8__locals33.CheckMissionItemViewShowEmptyHandle();
					CS_0024_003C_003E8__locals33.SequencePlayer.PlayLevelSequenceByName("MissionIn");
					if (flag)
					{
						CS_0024_003C_003E8__locals33.SequencePlayer.EndSequenceLastFrame("MissionIn");
						break;
					}
					CS_0024_003C_003E8__locals33.QuestUpdateEndMissionInPromise = new CustomPromise<bool>();
					val = CS_0024_003C_003E8__locals33.QuestUpdateEndMissionInPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CShowQuestUpdateTipsHandle_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_0567;
					IL_0391:
					val.GetResult();
					goto IL_0399;
				}
				CS_0024_003C_003E8__locals33.QuestUpdateTipsEnd(process);
				Log.Instance.Info((ELogModule)6, (ELogAuthor)19, "MissionPanel: 任务更新提示流程执行结束", new ReadOnlySpan<(string, object)>(("questId", (object)_003CtargetQuestId_003E5__3)));
				result = true;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cinfo_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cinfo_003E5__2 = null;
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

	private EQuestUpdateTipsStep MissionSequenceType;

	private TimerHandle? StayTimer;

	private CustomPromise<bool>? QuestUpdateStartMissionOutPromise;

	private CustomPromise<bool>? QuestUpdateStartMissionInPromise;

	private CustomPromise<bool>? QuestUpdateStayPromise;

	private CustomPromise<bool>? QuestUpdateEndMissionOutPromise;

	private CustomPromise<bool>? QuestUpdateEndMissionInPromise;

	private bool QuestUpdateTipsTrackBtnClick;

	private readonly LevelSequencePlayer SequencePlayer;

	private readonly BattleQuestUpdateTipsView QuestUpdateTipsView;

	private readonly Func<bool> CheckMissionItemViewShowEmptyHandle;

	private readonly UUIItem MissionItemViewRootNode;

	protected override EMissionPanelControllerType ControllerType => EMissionPanelControllerType.QuestUpdateTipsController;

	public QuestUpdateTipsController(LevelSequencePlayer sequencePlayer, BattleQuestUpdateTipsView questUpdateTipsView, Func<bool> checkMissionItemViewShowEmptyHandle, UUIItem missionItemViewRootNode)
	{
		SequencePlayer = sequencePlayer;
		QuestUpdateTipsView = questUpdateTipsView;
		CheckMissionItemViewShowEmptyHandle = checkMissionItemViewShowEmptyHandle;
		MissionItemViewRootNode = missionItemViewRootNode;
		SequencePlayer.BindSequenceCloseEvent(OnSequenceClose);
	}

	public override void OnDestroy()
	{
		SequencePlayer.Clear();
		QuestUpdateTipsView.Destroy();
		if (StayTimer != null && TimerSystem.Instance.Has(StayTimer))
		{
			TimerHandle? stayTimer = StayTimer;
			if (stayTimer != null)
			{
				stayTimer.Remove();
			}
		}
	}

	public override void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.QuestUpdateTipsClickTrack, (Action)OnQuestUpdateTipsClickTrack);
	}

	public override void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.QuestUpdateTipsClickTrack, (Action)OnQuestUpdateTipsClickTrack);
	}

	public void OnPanelShow()
	{
		SequencePlayer.ResumeSequence();
		if (TimerSystem.Instance.Has(StayTimer) && TimerSystem.Instance.IsPause(StayTimer))
		{
			TimerSystem.Instance.Resume(StayTimer);
		}
	}

	public void OnPanelHide()
	{
		SequencePlayer.PauseSequence();
		if (TimerSystem.Instance.Has(StayTimer))
		{
			TimerSystem.Instance.Pause(StayTimer, (string)null);
		}
	}

	[AsyncStateMachine(typeof(_003CShowQuestUpdateTipsHandle_003Ed__20))]
	public UniTask<bool> ShowQuestUpdateTipsHandle(ShowQuestUpdateTipsProcess process)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CShowQuestUpdateTipsHandle_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.process = process;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowQuestUpdateTipsHandle_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetQuestUpdateTipsViewVisible(bool bVisible)
	{
		QuestUpdateTipsView.SetUiActive(bVisible);
		MissionItemViewRootNode.SetUIActive(!bVisible);
	}

	private float GetTimerStayTime(int questId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected I4, but got Unknown
		Quest quest = QuestNewModel.Instance.GetQuest(questId);
		if (quest == null)
		{
			return 20f;
		}
		int? questUpdateShowTime = QuestNewConfig.Instance.GetQuestUpdateShowTime((int)quest.Type);
		if (!questUpdateShowTime.HasValue)
		{
			return 20f;
		}
		return questUpdateShowTime.Value * 1000;
	}

	private void OnSequenceClose(string sequenceName)
	{
		if (!(sequenceName == "MissionIn"))
		{
			if (!(sequenceName == "MissionOut"))
			{
				return;
			}
			if (MissionSequenceType == EQuestUpdateTipsStep.QuestUpdateStart)
			{
				CustomPromise<bool>? questUpdateStartMissionOutPromise = QuestUpdateStartMissionOutPromise;
				if (questUpdateStartMissionOutPromise != null && questUpdateStartMissionOutPromise.IsPending)
				{
					QuestUpdateStartMissionOutPromise.SetResult(true);
				}
			}
			else if (MissionSequenceType == EQuestUpdateTipsStep.QuestUpdateEnd)
			{
				CustomPromise<bool>? questUpdateEndMissionOutPromise = QuestUpdateEndMissionOutPromise;
				if (questUpdateEndMissionOutPromise != null && questUpdateEndMissionOutPromise.IsPending)
				{
					QuestUpdateEndMissionOutPromise.SetResult(true);
				}
			}
		}
		else if (MissionSequenceType == EQuestUpdateTipsStep.QuestUpdateStart)
		{
			CustomPromise<bool>? questUpdateStartMissionInPromise = QuestUpdateStartMissionInPromise;
			if (questUpdateStartMissionInPromise != null && questUpdateStartMissionInPromise.IsPending)
			{
				QuestUpdateStartMissionInPromise.SetResult(true);
			}
		}
		else if (MissionSequenceType == EQuestUpdateTipsStep.QuestUpdateEnd)
		{
			CustomPromise<bool>? questUpdateEndMissionInPromise = QuestUpdateEndMissionInPromise;
			if (questUpdateEndMissionInPromise != null && questUpdateEndMissionInPromise.IsPending)
			{
				QuestUpdateEndMissionInPromise.SetResult(true);
			}
		}
	}

	private void QuestUpdateTipsEnd(ShowQuestUpdateTipsProcess process)
	{
		Log.Instance.Info((ELogModule)6, (ELogAuthor)19, "MissionPanel:QuestUpdateTipsEnd - AllOver", new ReadOnlySpan<(string, object)>(("processId", (object)process.Info.QuestId)));
		QuestUpdateTipsView.OnAfterPlayHideSequence();
		MissionSequenceType = EQuestUpdateTipsStep.None;
		QuestUpdateTipsTrackBtnClick = false;
	}

	private void OnQuestUpdateTipsClickTrack()
	{
		Log.Instance.Info((ELogModule)6, (ELogAuthor)19, "MissionPanel:Press Track", default(ReadOnlySpan<(string, object)>));
		switch (MissionSequenceType)
		{
		case EQuestUpdateTipsStep.QuestUpdateStart:
			SequencePlayer.StopCurrentSequence(needEvent: true, toLastFrame: true);
			break;
		case EQuestUpdateTipsStep.QuestUpdateStay:
			if (TimerSystem.Instance.Has(StayTimer))
			{
				TimerSystem.Instance.Remove(StayTimer);
			}
			QuestUpdateStayPromise?.SetResult(true);
			break;
		}
		QuestUpdateTipsTrackBtnClick = true;
	}
}
