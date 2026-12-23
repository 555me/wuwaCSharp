using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Game.LevelGamePlay.SceneInteract;
using Aki.Game.LevelGamePlay.SceneInteract.Point;
using Aki.Game.LevelGamePlay.SceneInteractHook;
using Aki.Game.NewWorld.Player.Component;
using AkiClient.Game.Aki.Character.Input.Structures;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace Aki.Game.NewWorld.Character.Common.Component.Input.Processor;

public abstract class SceneInteractHookProcessorBase<TSession, TPoint>(int ownerEntityId, SceneInteractHookProcessorOptions options) : ISceneInteractInputProcessor where TSession : SceneInteractHookSessionBase<TPoint> where TPoint : class, IEntitySceneInteractPoint
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass20_0
	{
		public SceneInteractHookProcessorBase<TSession, TPoint> _003C_003E4__this;

		public TSession session;

		internal void _003CPublishAndLaunchSessionAsync_003Eb__0(float _)
		{
			_003C_003E4__this.OnSkillLaunchTimeout(session.Token);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPublishAndLaunchSessionAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public SceneInteractHookProcessorBase<TSession, TPoint> _003C_003E4__this;

		public TSession session;

		public ISkillParam skillParam;

		private _003C_003Ec__DisplayClass20_0 _003C_003E8__1;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_044e: Unknown result type (might be due to invalid IL or missing references)
			//IL_046b: Expected Obj, but got Unknown
			int num = _003C_003E1__state;
			SceneInteractHookProcessorBase<TSession, TPoint> sceneInteractHookProcessorBase = _003C_003E4__this;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_0174;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass20_0();
				_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
				_003C_003E8__1.session = session;
				sceneInteractHookProcessorBase.LogSessionLifecycle(_003C_003E8__1.session, "Session 创建", "AsyncCommitAccepted");
				CharacterSkillComponent characterSkillComponent = default;
				if (!sceneInteractHookProcessorBase.PublishSession(_003C_003E8__1.session))
				{
					sceneInteractHookProcessorBase.InterruptSession(_003C_003E8__1.session, endSkill: false, sceneInteractHookProcessorBase.FeatureName + " failed to retain prepared session");
					result = false;
				}
				else
				{
					_003C_003E8__1.session.BeginSkillLaunch();
					sceneInteractHookProcessorBase.LogSessionLifecycle(_003C_003E8__1.session, "Session Launching", "BeginSkillAsync");
					WorldEntity? entity = _003C_003E8__1.session.CommitContext.CurrentRoleHandle.Entity;
					characterSkillComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterSkillComponent>() : null);
					if (characterSkillComponent == null)
					{
						sceneInteractHookProcessorBase.InterruptSession(_003C_003E8__1.session, endSkill: false, sceneInteractHookProcessorBase.FeatureName + " skill component invalid");
						result = false;
					}
					else
					{
						if (sceneInteractHookProcessorBase.IsCurrentSession(_003C_003E8__1.session))
						{
							sceneInteractHookProcessorBase.LaunchingSkillTokens[_003C_003E8__1.session.SkillId] = _003C_003E8__1.session.Token;
							goto IL_0174;
						}
						result = false;
					}
				}
				goto end_IL_000e;
				IL_0174:
				bool result2;
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = characterSkillComponent.BeginSkillAsync(_003C_003E8__1.session.SkillId, skillParam).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPublishAndLaunchSessionAsync_003Ed__20>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					result2 = val.GetResult();
				}
				catch (Exception item)
				{
					sceneInteractHookProcessorBase.ClearLaunchingSkill(_003C_003E8__1.session);
					if (sceneInteractHookProcessorBase.IsCurrentSession(_003C_003E8__1.session))
					{
						Log instance = Log.Instance;
						string text = "[" + sceneInteractHookProcessorBase.FeatureName + "] 异步启动技能时发生异常";
						_003C_003Ey__InlineArray4<(string, object)> buffer = default;
						buffer[0] = ("SessionToken", _003C_003E8__1.session.Token);
						buffer[1] = ("SkillId", _003C_003E8__1.session.SkillId);
						buffer[2] = ("State", _003C_003E8__1.session.State);
						buffer[3] = ("Exception", item);
						instance.Error((ELogModule)31, (ELogAuthor)80, text, (ReadOnlySpan<(string, object)>)buffer);
						if (_003C_003E8__1.session.State == ESceneInteractHookSessionState.LaunchingSkill)
						{
							sceneInteractHookProcessorBase.AbortSkillLaunch(_003C_003E8__1.session, sceneInteractHookProcessorBase.FeatureName + " async skill launch exception");
						}
						else
						{
							sceneInteractHookProcessorBase.InterruptSession(_003C_003E8__1.session, endSkill: true, sceneInteractHookProcessorBase.FeatureName + " async skill launch exception");
						}
					}
					else
					{
						sceneInteractHookProcessorBase.EndOrphanSkill(_003C_003E8__1.session, sceneInteractHookProcessorBase.FeatureName + " overwritten session launch exception");
					}
					result = false;
					goto end_IL_000e;
				}
				if (!sceneInteractHookProcessorBase.IsCurrentSession(_003C_003E8__1.session))
				{
					sceneInteractHookProcessorBase.ClearLaunchingSkill(_003C_003E8__1.session);
					if (result2)
					{
						sceneInteractHookProcessorBase.EndOrphanSkill(_003C_003E8__1.session, sceneInteractHookProcessorBase.FeatureName + " overwritten session started late");
					}
					result = false;
				}
				else if (!result2)
				{
					sceneInteractHookProcessorBase.ClearLaunchingSkill(_003C_003E8__1.session);
					sceneInteractHookProcessorBase.InterruptSession(_003C_003E8__1.session, endSkill: false, sceneInteractHookProcessorBase.FeatureName + " async skill launch failed");
					result = false;
				}
				else
				{
					if (_003C_003E8__1.session.State == ESceneInteractHookSessionState.LaunchingSkill)
					{
						_003C_003E8__1.session.SkillLaunchWatchdog = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
						{
							_003C_003E8__1._003C_003E4__this.OnSkillLaunchTimeout(_003C_003E8__1.session.Token);
						}), sceneInteractHookProcessorBase.options.SkillLaunchTimeoutMs, (Stat)null, (string)null, true, 1f);
					}
					result = true;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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

	private readonly Dictionary<int, long> LaunchingSkillTokens = new Dictionary<int, long>();

	protected TSession? CurrentSession;

	protected int OwnerEntityId { get; } = ownerEntityId;

	protected abstract string FeatureName { get; }

	public abstract ESceneInteractType InteractType { get; }

	public abstract SInputCommand? HandlePress(ISceneInteractPoint point, SceneInteractInputContext inputContext);

	public virtual void OnPointRemoved(int pointId)
	{
		TSession currentSession = CurrentSession;
		if (currentSession != null && currentSession.PointId == pointId)
		{
			RequestInterrupt(currentSession, endSkill: true, FeatureName + " point removed");
		}
	}

	public virtual void OnRoleChanged(EntityHandle? newRole, EntityHandle? oldRole)
	{
	}

	public void Clear()
	{
		TSession currentSession = CurrentSession;
		if (currentSession != null)
		{
			InterruptSession(currentSession, endSkill: true, FeatureName + " input processor cleared");
		}
		LaunchingSkillTokens.Clear();
		EventSystem.Instance.Remove<VehiclePassengerInfo, bool>(EEventName.OnEnterVehicle, OnEnterVehicle);
	}

	protected void Initialize()
	{
		EventSystem.Instance.Add<VehiclePassengerInfo, bool>(EEventName.OnEnterVehicle, OnEnterVehicle);
	}

	protected long AllocateSessionToken()
	{
		return SceneInteractHookSessionTokenAllocator.Allocate();
	}

	protected bool PublishSession(TSession session)
	{
		if (SceneInteractPointManager.Instance.GetPoint(session.PointId) != session.Point)
		{
			return false;
		}
		CurrentSession = session;
		SubscribeRoleEvents(session);
		return true;
	}

	protected bool TryPrepareSessionSlot(int pointId, int skillId, string reason)
	{
		TSession currentSession = CurrentSession;
		bool flag = LaunchingSkillTokens.ContainsKey(skillId);
		if (currentSession == null)
		{
			if (!flag)
			{
				return true;
			}
			Log instance = Log.Instance;
			string text = "[" + FeatureName + "] 忽略交互输入,技能仍在启动中";
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("SkillId", skillId);
			buffer[1] = ("PointId", pointId);
			buffer[2] = ("Reason", reason);
			instance.Info((ELogModule)31, (ELogAuthor)80, text, (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (currentSession.PointId == pointId)
		{
			Log instance2 = Log.Instance;
			string text2 = "[" + FeatureName + "] 忽略交互输入,目标与当前会话相同";
			_003C_003Ey__InlineArray5<(string, object)> buffer2 = default;
			buffer2[0] = ("SkillId", skillId);
			buffer2[1] = ("PointId", pointId);
			buffer2[2] = ("SessionToken", currentSession.Token);
			buffer2[3] = ("State", currentSession.State);
			buffer2[4] = ("Reason", reason);
			instance2.Info((ELogModule)31, (ELogAuthor)80, text2, (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		if (currentSession.State == ESceneInteractHookSessionState.LaunchingSkill)
		{
			Log instance3 = Log.Instance;
			string text3 = "[" + FeatureName + "] 忽略交互输入,当前会话技能尚未启动";
			_003C_003Ey__InlineArray6<(string, object)> buffer3 = default;
			buffer3[0] = ("SkillId", skillId);
			buffer3[1] = ("PointId", pointId);
			buffer3[2] = ("SessionPointId", currentSession.PointId);
			buffer3[3] = ("SessionToken", currentSession.Token);
			buffer3[4] = ("State", currentSession.State);
			buffer3[5] = ("Reason", reason);
			instance3.Info((ELogModule)31, (ELogAuthor)80, text3, (ReadOnlySpan<(string, object)>)buffer3);
			return false;
		}
		Log instance4 = Log.Instance;
		string text4 = "[" + FeatureName + "] 交互目标变更,结束旧会话后提交新会话";
		_003C_003Ey__InlineArray6<(string, object)> buffer4 = default;
		buffer4[0] = ("SkillId", skillId);
		buffer4[1] = ("PointId", pointId);
		buffer4[2] = ("SessionPointId", currentSession.PointId);
		buffer4[3] = ("SessionToken", currentSession.Token);
		buffer4[4] = ("State", currentSession.State);
		buffer4[5] = ("Reason", reason);
		instance4.Info((ELogModule)31, (ELogAuthor)80, text4, (ReadOnlySpan<(string, object)>)buffer4);
		InterruptSession(currentSession, endSkill: true, reason);
		return CurrentSession == null;
	}

	private void EndOrphanSkill(TSession session, string reason)
	{
		if (CurrentSession == null)
		{
			EndSkill(session, reason);
		}
	}

	[AsyncStateMachine(typeof(SceneInteractHookProcessorBase<, >._003CPublishAndLaunchSessionAsync_003Ed__20))]
	protected UniTask<bool> PublishAndLaunchSessionAsync(TSession session, ISkillParam skillParam)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPublishAndLaunchSessionAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.session = session;
		obj.skillParam = skillParam;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPublishAndLaunchSessionAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnCharUseSkill(int entityId, int skillId, bool _)
	{
		TSession currentSession = CurrentSession;
		if (currentSession == null || entityId != currentSession.CommitContext.CurrentRoleHandle.Id || skillId != currentSession.SkillId || currentSession.State != ESceneInteractHookSessionState.LaunchingSkill)
		{
			return;
		}
		ClearSkillLaunchWatchdog(currentSession);
		ClearLaunchingSkill(currentSession);
		currentSession.MarkSkillStarted();
		LogSessionLifecycle(currentSession, "Skill started", "CharUseSkill");
		if (currentSession.InterruptedWhileLaunching)
		{
			ConsumeLaunchInterrupt(currentSession, FeatureName + " interrupted while launching skill");
		}
		else
		{
			if (!IsCurrentSession(currentSession))
			{
				return;
			}
			WorldEntity? entity = currentSession.CommitContext.PlayerHandle.Entity;
			PlayerSceneInteractComponent obj = ((entity != null) ? ((Entity)entity).GetComponent<PlayerSceneInteractComponent>() : null);
			if (obj == null || !obj.AddInteractingPoint(currentSession.Point, new SceneInteractLease(currentSession.CommitContext.CurrentRoleHandle.Id, InteractType, currentSession.Token)).HasValue)
			{
				InterruptSession(currentSession, endSkill: true, FeatureName + " failed to retain active point");
			}
			else if (!TryAcquireProtocolLease(currentSession))
			{
				InterruptSession(currentSession, endSkill: true, FeatureName + " protocol lease acquisition failed");
			}
			else if (!currentSession.TryMarkPointActivated())
			{
				InterruptSession(currentSession, endSkill: true, FeatureName + " duplicate point activation");
			}
			else if (!ActivatePoint(currentSession))
			{
				currentSession.ClearPointActivated();
				InterruptSession(currentSession, endSkill: true, FeatureName + " point activation failed");
			}
			else
			{
				if (!IsCurrentSession(currentSession))
				{
					return;
				}
				if (currentSession.InterruptedWhileLaunching)
				{
					ConsumeLaunchInterrupt(currentSession, FeatureName + " interrupted while activating point");
					return;
				}
				if (!IsPointStillActive(currentSession))
				{
					InterruptSession(currentSession, endSkill: true, FeatureName + " point invalidated while activating");
					return;
				}
				SendStartRequest(currentSession);
				if (!IsCurrentSession(currentSession))
				{
					return;
				}
				currentSession.Activate();
				LogSessionLifecycle(currentSession, "Session Active", "PointActivated");
				if (options.SkillLifetimeMode == ESceneInteractHookSkillLifetimeMode.Finite)
				{
					ArmSessionLifetimeWarning(currentSession);
				}
				if (currentSession.InterruptedWhileLaunching)
				{
					ConsumeLaunchInterrupt(currentSession, FeatureName + " interrupted while activating point");
					return;
				}
				OnSessionActivated(currentSession);
				if (IsCurrentSession(currentSession) && currentSession.EndedWhileLaunching)
				{
					LogSessionLifecycle(currentSession, "消费同步 End", "OnSkillEnd");
					HandleSkillEnded(currentSession);
				}
			}
		}
	}

	private void OnSkillLaunchTimeout(long token)
	{
		TSession currentSession = CurrentSession;
		if (currentSession != null && currentSession.Token == token && currentSession.State == ESceneInteractHookSessionState.LaunchingSkill)
		{
			currentSession.SkillLaunchWatchdog = null;
			Log instance = Log.Instance;
			string text = "[" + FeatureName + "] 技能启动超时未收到 CharUseSkill";
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("SessionToken", currentSession.Token);
			buffer[1] = ("SkillId", currentSession.SkillId);
			buffer[2] = ("State", currentSession.State);
			instance.Error((ELogModule)31, (ELogAuthor)80, text, (ReadOnlySpan<(string, object)>)buffer);
			AbortSkillLaunch(currentSession, FeatureName + " skill launch timeout");
		}
	}

	private void AbortSkillLaunch(TSession session, string reason)
	{
		if (IsCurrentSession(session) && session.State == ESceneInteractHookSessionState.LaunchingSkill && session.TryBeginTerminal())
		{
			WorldEntity? entity = session.CommitContext.CurrentRoleHandle.Entity;
			CharacterSkillComponent obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterSkillComponent>() : null);
			bool num = obj != null && obj.GetSkill(session.SkillId)?.Active == true;
			UnsubscribeRoleEvents(session);
			if (num)
			{
				EndSkill(session, reason);
			}
			CloseSession(session, reason);
		}
	}

	private static void ClearSkillLaunchWatchdog(TSession session)
	{
		TimerHandle? skillLaunchWatchdog = session.SkillLaunchWatchdog;
		if (skillLaunchWatchdog != null && skillLaunchWatchdog.Valid())
		{
			session.SkillLaunchWatchdog.Remove();
		}
		session.SkillLaunchWatchdog = null;
	}

	private void ClearLaunchingSkill(TSession session)
	{
		if (LaunchingSkillTokens.TryGetValue(session.SkillId, out var value) && value == session.Token)
		{
			LaunchingSkillTokens.Remove(session.SkillId);
		}
	}

	protected bool IsCurrentSession(TSession session)
	{
		return CurrentSession == session;
	}

	protected static bool IsPointStillActive(TSession session)
	{
		TPoint point = session.Point;
		WorldEntity entity = point.GetEntityHandle().Entity;
		if (SceneInteractPointManager.Instance.GetPoint(session.PointId) == point && point.GetEntityHandle().Valid)
		{
			if (entity == null)
			{
				return false;
			}
			return ((ObjectBase)entity).Valid;
		}
		return false;
	}

	protected void RequestInterrupt(TSession session, bool endSkill, string reason)
	{
		LogSessionLifecycle(session, "Interrupt requested", reason);
		if (session.State == ESceneInteractHookSessionState.LaunchingSkill)
		{
			session.MarkSkillInterruptedWhileLaunching(endSkill, reason);
		}
		else
		{
			InterruptSession(session, endSkill, reason);
		}
	}

	protected void CompleteSession(TSession session)
	{
		if (IsCurrentSession(session) && session.TryBeginTerminal())
		{
			LogSessionLifecycle(session, "Complete", "Completed");
			EndPointSession(session, interrupted: false);
			CloseSession(session, "completed");
		}
	}

	protected void InterruptSession(TSession session, bool endSkill, string reason)
	{
		if (IsCurrentSession(session) && session.TryBeginTerminal())
		{
			LogSessionLifecycle(session, "Interrupt", reason);
			EndPointSession(session, interrupted: true);
			if (endSkill && session.SkillStarted)
			{
				UnsubscribeRoleEvents(session);
				EndSkill(session, reason);
			}
			CloseSession(session, reason);
		}
	}

	protected void CloseSession(TSession session, string reason)
	{
		if (IsCurrentSession(session))
		{
			DisarmSessionLifetimeWarning(session);
			ClearSkillLaunchWatchdog(session);
			ClearLaunchingSkill(session);
			if (session.PointActivated && !session.PointEnded)
			{
				Log instance = Log.Instance;
				string text = "[" + FeatureName + "] 会话关闭时缺少配对的结束行为";
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("SessionToken", session.Token);
				buffer[1] = ("State", session.State);
				buffer[2] = ("TargetEntityId", session.Point.GetEntityHandle().Id);
				buffer[3] = ("Reason", reason);
				instance.Error((ELogModule)31, (ELogAuthor)80, text, (ReadOnlySpan<(string, object)>)buffer);
			}
			UnsubscribeRoleEvents(session);
			WorldEntity? entity = session.CommitContext.PlayerHandle.Entity;
			if (entity != null)
			{
				((Entity)entity).GetComponent<PlayerSceneInteractComponent>()?.RemoveInteractingPoint(session.PointId, new SceneInteractLease(session.CommitContext.CurrentRoleHandle.Id, InteractType, session.Token));
			}
			session.Close();
			ReleaseProtocolLease(session);
			LogSessionLifecycle(session, "Close", reason);
			CurrentSession = null;
		}
	}

	private bool TryAcquireProtocolLease(TSession session)
	{
		if (!(session.Point is ISceneInteractHookSelectable sceneInteractHookSelectable))
		{
			return true;
		}
		return sceneInteractHookSelectable.GetRuntimeState()?.TryAcquireProtocolLease(session.Token) ?? true;
	}

	private void ReleaseProtocolLease(TSession session)
	{
		if (session.Point is ISceneInteractHookSelectable sceneInteractHookSelectable)
		{
			sceneInteractHookSelectable.GetRuntimeState()?.ReleaseProtocolLease(session.Token);
		}
	}

	protected void UnsubscribeRoleEvents(TSession session)
	{
		if (session.TryConsumeRoleEventsSubscribed())
		{
			WorldEntity entity = session.CommitContext.CurrentRoleHandle.Entity;
			if (entity != null)
			{
				EventSystem.Instance.RemoveWithTarget<int, int>(entity, EEventName.CharInterruptSkill, OnSkillInterrupt);
				EventSystem.Instance.RemoveWithTarget<int, int>(entity, EEventName.OnSkillEnd, OnSkillEnd);
				EventSystem.Instance.RemoveWithTarget<int, int, bool>(entity, EEventName.CharUseSkill, OnCharUseSkill);
			}
		}
	}

	protected void EndSkillWithoutHandlingEvent(TSession session, string reason)
	{
		if (session.SkillStarted)
		{
			UnsubscribeRoleEvents(session);
			EndSkill(session, reason);
		}
	}

	protected abstract void EndPointSession(TSession session, bool interrupted);

	protected abstract void EndSkill(TSession session, string reason);

	protected abstract bool ActivatePoint(TSession session);

	protected virtual void SendStartRequest(TSession session)
	{
	}

	protected abstract void HandleSkillEnded(TSession session);

	protected abstract void HandleSessionLifetimeWarning(TSession session, float timeoutMs);

	protected abstract void LogSessionLifecycle(TSession session, string eventName, string? reason = null);

	protected virtual void OnSessionActivated(TSession session)
	{
	}

	protected void ArmSessionLifetimeWarning(TSession session)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected Obj, but got Unknown
		if (IsCurrentSession(session) && session.State == ESceneInteractHookSessionState.Active && session.SessionLifetimeWarningWatchdog == null)
		{
			session.SessionLifetimeWarningWatchdog = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				OnSessionLifetimeWarning(session.Token);
			}), options.SessionLifetimeWarningMs, (Stat)null, (string)null, true, 1f);
		}
	}

	protected void DisarmSessionLifetimeWarning(TSession session)
	{
		TimerHandle? sessionLifetimeWarningWatchdog = session.SessionLifetimeWarningWatchdog;
		if (sessionLifetimeWarningWatchdog != null && sessionLifetimeWarningWatchdog.Valid())
		{
			session.SessionLifetimeWarningWatchdog.Remove();
		}
		session.SessionLifetimeWarningWatchdog = null;
	}

	protected void RestartSessionLifetimeWarning(TSession session)
	{
		DisarmSessionLifetimeWarning(session);
		ArmSessionLifetimeWarning(session);
	}

	private void ConsumeLaunchInterrupt(TSession session, string fallbackReason)
	{
		LogSessionLifecycle(session, "消费同步 Interrupt", session.LaunchInterruptReason);
		InterruptSession(session, session.EndSkillAfterLaunch, session.LaunchInterruptReason ?? fallbackReason);
	}

	private void OnSkillEnd(int entityId, int skillId)
	{
		TSession currentSession = CurrentSession;
		if (currentSession != null && entityId == currentSession.CommitContext.CurrentRoleHandle.Id && skillId == currentSession.SkillId)
		{
			if (currentSession.State == ESceneInteractHookSessionState.LaunchingSkill)
			{
				LogSessionLifecycle(currentSession, "OnSkillEnd while launching", "SkillEnded");
				currentSession.MarkSkillEndedWhileLaunching();
			}
			else
			{
				LogSessionLifecycle(currentSession, "OnSkillEnd", "SkillEnded");
				HandleSkillEnded(currentSession);
			}
		}
	}

	private void OnSkillInterrupt(int entityId, int skillId)
	{
		TSession currentSession = CurrentSession;
		if (currentSession != null && entityId == currentSession.CommitContext.CurrentRoleHandle.Id && skillId == currentSession.SkillId)
		{
			if (currentSession.State == ESceneInteractHookSessionState.LaunchingSkill)
			{
				LogSessionLifecycle(currentSession, "OnSkillInterrupt while launching", "SkillInterrupted");
				currentSession.MarkSkillInterruptedWhileLaunching();
			}
			else
			{
				LogSessionLifecycle(currentSession, "OnSkillInterrupt", "SkillInterrupted");
				InterruptSession(currentSession, endSkill: false, FeatureName + " skill interrupted");
			}
		}
	}

	private void OnSessionLifetimeWarning(long token)
	{
		TSession currentSession = CurrentSession;
		if (currentSession != null && currentSession.Token == token && currentSession.State == ESceneInteractHookSessionState.Active)
		{
			currentSession.SessionLifetimeWarningWatchdog = null;
			HandleSessionLifetimeWarning(currentSession, options.SessionLifetimeWarningMs);
		}
	}

	private void OnEnterVehicle(VehiclePassengerInfo info, bool byChangeRole)
	{
		TSession currentSession = CurrentSession;
		if (currentSession != null && info.IsDriver && ((ObjectBase)(info.PassengerEntity?)).Id == currentSession.CommitContext.CurrentRoleHandle.Id)
		{
			RequestInterrupt(currentSession, endSkill: true, FeatureName + " driver entered vehicle");
		}
	}

	private void SubscribeRoleEvents(TSession session)
	{
		WorldEntity entity = session.CommitContext.CurrentRoleHandle.Entity;
		if (entity != null && session.TryMarkRoleEventsSubscribed())
		{
			EventSystem.Instance.AddWithTarget<int, int>(entity, EEventName.CharInterruptSkill, OnSkillInterrupt);
			EventSystem.Instance.AddWithTarget<int, int>(entity, EEventName.OnSkillEnd, OnSkillEnd);
			EventSystem.Instance.AddWithTarget<int, int, bool>(entity, EEventName.CharUseSkill, OnCharUseSkill);
		}
	}
}
