using System;
using Aki.Game.LevelGamePlay.SceneInteract;
using Aki.Game.LevelGamePlay.SceneInteract.Point;
using Aki.Game.LevelGamePlay.SceneInteractHook.MechaRangedCollect;
using AkiClient.Game.Aki.Character.Input.Structures;
using CSharpScript.Game.Input;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using Cysharp.Threading.Tasks;

namespace Aki.Game.NewWorld.Character.Common.Component.Input.Processor.MechaRangedCollect;

public sealed class MechaRangedCollectInputProcessor : SceneInteractHookProcessorBase<MechaRangedCollectSession, MechaRangedCollectPoint>, IMechaRangedCollectService
{
	private static readonly SceneInteractHookProcessorOptions Options = new SceneInteractHookProcessorOptions(1000f, 30000f, ESceneInteractHookSkillLifetimeMode.PlayerDrivenContinuous);

	protected override string FeatureName => "MechaRangedCollect";

	public override ESceneInteractType InteractType => ESceneInteractType.MechaRangedCollect;

	public MechaRangedCollectInputProcessor(int ownerEntityId)
		: base(ownerEntityId, Options)
	{
		Initialize();
	}

	public EMechaRangedCollectRequestResult RequestExecute(long sessionToken)
	{
		MechaRangedCollectSession currentSession = CurrentSession;
		if (currentSession == null || currentSession.Token != sessionToken)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("SessionToken", sessionToken);
			buffer[1] = ("CurrentSessionToken", currentSession?.Token);
			instance.Warn((ELogModule)31, (ELogAuthor)80, "[机甲远程采集] 执行采集请求失败,会话无效", (ReadOnlySpan<(string, object)>)buffer);
			return EMechaRangedCollectRequestResult.RejectedNoSession;
		}
		ESceneInteractHookSessionState state = currentSession.State;
		EMechaRangedCollectRequestResult eMechaRangedCollectRequestResult = currentSession.RequestExecute();
		if (currentSession.CanExecuteCollect)
		{
			eMechaRangedCollectRequestResult = ExecuteRequestedCollect(currentSession);
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray6<(string, object)> buffer2 = default;
		buffer2[0] = ("TargetEntityId", currentSession.Point.GetEntityHandle().Id);
		buffer2[1] = ("TargetEntityConfigId", currentSession.Point.GetCompatibilityBackend()?.EntityConfigId);
		buffer2[2] = ("SessionToken", currentSession.Token);
		buffer2[3] = ("RequestState", state);
		buffer2[4] = ("CurrentState", currentSession.State);
		buffer2[5] = ("Result", eMechaRangedCollectRequestResult);
		instance2.Info((ELogModule)31, (ELogAuthor)80, "[机甲远程采集] ExecuteRequested", (ReadOnlySpan<(string, object)>)buffer2);
		return eMechaRangedCollectRequestResult;
	}

	public EMechaRangedCollectRequestResult NotifyEffectHitTarget(long sessionToken, int targetEntityId)
	{
		MechaRangedCollectSession currentSession = CurrentSession;
		if (currentSession == null || currentSession.Token != sessionToken || currentSession.Point.GetEntityHandle().Id != targetEntityId)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("SessionToken", sessionToken);
			buffer[1] = ("CurrentSessionToken", currentSession?.Token);
			buffer[2] = ("TargetEntityId", targetEntityId);
			buffer[3] = ("TargetEntityConfigId", currentSession?.Point.GetCompatibilityBackend()?.EntityConfigId);
			buffer[4] = ("CurrentTargetEntityId", currentSession?.Point.GetEntityHandle().Id);
			instance.Warn((ELogModule)31, (ELogAuthor)80, "[机甲远程采集] 忽略无效的 EffectHit 通知", (ReadOnlySpan<(string, object)>)buffer);
			return EMechaRangedCollectRequestResult.RejectedNoSession;
		}
		EMechaRangedCollectRequestResult eMechaRangedCollectRequestResult = currentSession.MarkEffectHitTarget();
		if (currentSession.CanExecuteCollect)
		{
			eMechaRangedCollectRequestResult = ExecuteRequestedCollect(currentSession);
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray6<(string, object)> buffer2 = default;
		buffer2[0] = ("SessionToken", currentSession.Token);
		buffer2[1] = ("PointId", currentSession.PointId);
		buffer2[2] = ("TargetEntityId", targetEntityId);
		buffer2[3] = ("TargetEntityConfigId", currentSession.Point.GetCompatibilityBackend()?.EntityConfigId);
		buffer2[4] = ("State", currentSession.State);
		buffer2[5] = ("Result", eMechaRangedCollectRequestResult);
		instance2.Info((ELogModule)31, (ELogAuthor)80, "[机甲远程采集] EffectHit", (ReadOnlySpan<(string, object)>)buffer2);
		return eMechaRangedCollectRequestResult;
	}

	public void NotifyPresentationFinished(long sessionToken, int targetEntityId, string? reason = null)
	{
		MechaRangedCollectSession currentSession = CurrentSession;
		if (currentSession != null && currentSession.Token == sessionToken && currentSession.Point.GetEntityHandle().Id == targetEntityId)
		{
			currentSession.MarkPresentationFinished();
			LogSessionLifecycle(currentSession, "PresentationFinished", reason);
		}
	}

	public bool TryGetTargetSnapshot(out MechaRangedCollectTargetSnapshot snapshot)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		snapshot = default;
		MechaRangedCollectSession currentSession = CurrentSession;
		if (currentSession == null)
		{
			return false;
		}
		GrapplingHookPointComponent compatibilityBackend = currentSession.Point.GetCompatibilityBackend();
		bool presentationFinished = currentSession.PresentationFinished || (currentSession != null && currentSession.CollectAttempted && currentSession.CollectingWithProgress && (compatibilityBackend?.RangedCollectMoveFinished ?? false));
		snapshot = new MechaRangedCollectTargetSnapshot(currentSession.HookLocation, currentSession.CommitContext.CurrentRoleHandle.Id, currentSession.Point.GetEntityHandle().Id, currentSession.CollectingWithProgress, presentationFinished, currentSession.EffectBuffId, currentSession.Token, currentSession.CollectExecuted, currentSession.ReturnInitialSpeed, currentSession.SkillId);
		return true;
	}

	public bool TryGetTargetSnapshot(long sessionToken, out MechaRangedCollectTargetSnapshot snapshot)
	{
		if (TryGetTargetSnapshot(out snapshot))
		{
			return snapshot.SessionToken == sessionToken;
		}
		return false;
	}

	public override void OnPointRemoved(int pointId)
	{
		MechaRangedCollectSession currentSession = CurrentSession;
		if (currentSession == null || currentSession.PointId != pointId || !currentSession.CollectExecuted)
		{
			base.OnPointRemoved(pointId);
			return;
		}
		if (currentSession.CollectingWithProgress)
		{
			currentSession.MarkPresentationFinished();
		}
		LogSessionLifecycle(currentSession, "PointRemoved ignored", "Collect presentation continues independently");
	}

	public override SInputCommand? HandlePress(ISceneInteractPoint point, SceneInteractInputContext inputContext)
	{
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("State", CurrentSession?.State);
		buffer[1] = ("BestPointType", point.GetInteractType());
		instance.Info((ELogModule)31, (ELogAuthor)80, "[机甲远程采集] 开始处理交互输入", (ReadOnlySpan<(string, object)>)buffer);
		if (!(point is MechaRangedCollectPoint mechaRangedCollectPoint))
		{
			return null;
		}
		int? pointId = SceneInteractPointManager.Instance.GetPointId(point);
		EntityHandle currentRoleHandle = inputContext.CurrentRoleHandle;
		EntityHandle playerHandle = inputContext.PlayerHandle;
		Vector currentRoleLocation = inputContext.CurrentRoleLocation;
		int? num;
		if (currentRoleHandle != null)
		{
			WorldEntity? entity = currentRoleHandle.Entity;
			if (((entity == null) ? ((bool?)null) : ((Entity)entity).GetComponent<CreatureDataComponent>()?.IsMecha()) == true)
			{
				num = MechaRangedCollectConfig.GetSkillIdForRelease();
				goto IL_010e;
			}
		}
		num = null;
		goto IL_010e;
		IL_010e:
		int? num2 = num;
		if (!pointId.HasValue || currentRoleHandle == null || currentRoleHandle.Id != OwnerEntityId || !currentRoleHandle.Valid || playerHandle == null || !playerHandle.Valid || !num2.HasValue || currentRoleLocation == null || !MechaRangedCollectCommitValidator.CanCommit(mechaRangedCollectPoint, pointId.Value, currentRoleHandle, currentRoleLocation, num2.Value))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray8<(string, object)> buffer2 = default;
			buffer2[0] = ("TargetEntityId", mechaRangedCollectPoint.GetEntityHandle().Id);
			buffer2[1] = ("TargetEntityConfigId", mechaRangedCollectPoint.GetCompatibilityBackend()?.EntityConfigId);
			buffer2[2] = ("PointId", pointId);
			buffer2[3] = ("RoleEntityId", currentRoleHandle?.Id);
			buffer2[4] = ("RoleValid", currentRoleHandle?.Valid);
			buffer2[5] = ("PlayerHandleValid", playerHandle?.Valid);
			buffer2[6] = ("SkillId", num2);
			buffer2[7] = ("HasRoleLocation", currentRoleLocation != null);
			instance2.Warn((ELogModule)31, (ELogAuthor)80, "[机甲远程采集] 提交前置数据或门禁失败", (ReadOnlySpan<(string, object)>)buffer2);
			return InputLayer.GetSwallowCommand();
		}
		GrapplingHookPointComponent compatibilityBackend = mechaRangedCollectPoint.GetCompatibilityBackend();
		long num3 = compatibilityBackend?.ServerEntityId ?? 0;
		if (compatibilityBackend == null || !((EntityComponent)compatibilityBackend).Valid || num3 == 0L)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer3 = default;
			buffer3[0] = ("TargetEntityId", mechaRangedCollectPoint.GetEntityHandle().Id);
			buffer3[1] = ("TargetEntityConfigId", mechaRangedCollectPoint.GetCompatibilityBackend()?.EntityConfigId);
			buffer3[2] = ("BackendValid", (compatibilityBackend != null) ? new bool?(((EntityComponent)compatibilityBackend).Valid) : ((bool?)null));
			buffer3[3] = ("ServerEntityId", num3);
			instance3.Warn((ELogModule)31, (ELogAuthor)80, "[机甲远程采集] 提交失败,钩锁后端无效", (ReadOnlySpan<(string, object)>)buffer3);
			return InputLayer.GetSwallowCommand();
		}
		if (!TryPrepareSessionSlot(pointId.Value, num2.Value, "MechaRangedCollect input"))
		{
			return InputLayer.GetSwallowCommand();
		}
		long num4 = AllocateSessionToken();
		MechaRangedCollectNetGateway netGateway = new MechaRangedCollectNetGateway(num4);
		MechaRangedCollectSession mechaRangedCollectSession = new MechaRangedCollectSession(commitContext: new SceneInteractCommitContext(playerHandle, currentRoleHandle, num4), token: num4, pointId: pointId.Value, skillId: num2.Value, serverEntityId: num3, point: mechaRangedCollectPoint, netGateway: netGateway, hookLocation: compatibilityBackend.HookLocation.ToUeVector(false), collectingWithProgress: compatibilityBackend.RangedCollectWithProgress, effectBuffId: compatibilityBackend.GetHookEffectBuffId() ?? MechaRangedCollectConfig.DefaultEffectBuffId, returnInitialSpeed: compatibilityBackend.RangedCollectReturnInitialSpeed);
		UniTaskExtensions.Forget<bool>(PublishAndLaunchSessionAsync(mechaRangedCollectSession, new SkillParam
		{
			Target = (Entity?)(object)mechaRangedCollectSession.Point.GetEntityHandle().Entity,
			ExtraTargetLocation = mechaRangedCollectSession.HookLocation,
			SkipReplaceSkill = true,
			Reason = "MechaRangedCollect input"
		}));
		return InputLayer.GetSwallowCommand();
	}

	protected override void HandleSessionLifetimeWarning(MechaRangedCollectSession session, float timeoutMs)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray6<(string, object)> buffer = default;
		buffer[0] = ("SessionToken", session.Token);
		buffer[1] = ("State", session.State);
		buffer[2] = ("TargetEntityId", session.Point.GetEntityHandle().Id);
		buffer[3] = ("TargetEntityConfigId", session.Point.GetCompatibilityBackend()?.EntityConfigId);
		buffer[4] = ("SkillId", session.SkillId);
		buffer[5] = ("TimeoutMs", timeoutMs);
		instance.Error((ELogModule)31, (ELogAuthor)80, "[机甲远程采集] 有界执行阶段持续过久仍未收到结束或中断事件", (ReadOnlySpan<(string, object)>)buffer);
	}

	private EMechaRangedCollectRequestResult ExecuteRequestedCollect(MechaRangedCollectSession session)
	{
		if (!IsCurrentSession(session) || session.State != ESceneInteractHookSessionState.Active || !session.CanExecuteCollect)
		{
			return EMechaRangedCollectRequestResult.AcceptedPending;
		}
		if (!session.TryBeginCollect())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("SessionToken", session.Token);
			buffer[1] = ("TargetEntityId", session.Point.GetEntityHandle().Id);
			buffer[2] = ("TargetEntityConfigId", session.Point.GetCompatibilityBackend()?.EntityConfigId);
			instance.Warn((ELogModule)31, (ELogAuthor)80, "[机甲远程采集] 忽略同一会话内的重复采集执行", (ReadOnlySpan<(string, object)>)buffer);
			return EMechaRangedCollectRequestResult.AlreadyExecuted;
		}
		RestartSessionLifetimeWarning(session);
		LogSessionLifecycle(session, "开始 Execute", "ExecuteReady");
		bool flag = session.Point.TryExecuteRangedCollect(session.CommitContext, session.NetGateway, () => TryAcceptCollectSucceeded(session.Token), () => CanHandleCollectFailed(session.Token), () =>
		{
			OnCollectFailed(session.Token);
		});
		if (!IsCurrentSession(session))
		{
			return EMechaRangedCollectRequestResult.ExecutionFailed;
		}
		if (flag)
		{
			session.MarkCollectExecuted();
			LogSessionLifecycle(session, "执行启动成功", "ExecutorStarted");
		}
		else
		{
			session.TryMarkLogicalCollectFailed();
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
			buffer2[0] = ("SessionToken", session.Token);
			buffer2[1] = ("TargetEntityId", session.Point.GetEntityHandle().Id);
			buffer2[2] = ("TargetEntityConfigId", session.Point.GetCompatibilityBackend()?.EntityConfigId);
			buffer2[3] = ("Result", false);
			instance2.Error((ELogModule)31, (ELogAuthor)80, "[机甲远程采集] 执行启动失败,本会话不再重试", (ReadOnlySpan<(string, object)>)buffer2);
		}
		if (!flag)
		{
			return EMechaRangedCollectRequestResult.ExecutionFailed;
		}
		return EMechaRangedCollectRequestResult.Executed;
	}

	private bool TryAcceptCollectSucceeded(long token)
	{
		MechaRangedCollectSession currentSession = CurrentSession;
		bool flag = currentSession == null || currentSession.Token != token;
		if (!flag)
		{
			ESceneInteractHookSessionState state = currentSession.State;
			bool flag2 = (uint)(state - 3) <= 1u;
			flag = flag2;
		}
		if (flag)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("SessionToken", token);
			buffer[1] = ("CurrentSessionToken", currentSession?.Token);
			buffer[2] = ("State", currentSession?.State);
			buffer[3] = ("Result", false);
			instance.Warn((ELogModule)31, (ELogAuthor)80, "[机甲远程采集] 迟到 CollectFinished 响应被忽略", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (!currentSession.TryMarkLogicalCollectSucceeded())
		{
			return false;
		}
		LogSessionLifecycle(currentSession, "CollectFinished accepted", "CollectSucceeded");
		TryFinalizeResolvedSession(currentSession);
		return true;
	}

	private bool CanHandleCollectFailed(long token)
	{
		MechaRangedCollectSession currentSession = CurrentSession;
		bool flag = currentSession != null && currentSession.Token == token;
		if (flag)
		{
			ESceneInteractHookSessionState state = currentSession.State;
			bool flag2 = (uint)(state - 3) <= 1u;
			flag = !flag2;
		}
		return flag;
	}

	private void OnCollectFailed(long token)
	{
		MechaRangedCollectSession currentSession = CurrentSession;
		if (currentSession != null && currentSession.Token == token && currentSession.TryMarkLogicalCollectFailed())
		{
			LogSessionLifecycle(currentSession, "CollectFailed accepted", "CollectRequestFailed");
			TryFinalizeResolvedSession(currentSession);
		}
	}

	protected override void HandleSkillEnded(MechaRangedCollectSession session)
	{
		session.MarkSkillEnded();
		UnsubscribeRoleEvents(session);
		if (!session.CollectAttempted)
		{
			InterruptSession(session, endSkill: false, "MechaRangedCollect skill ended before collect started");
		}
		else
		{
			TryFinalizeResolvedSession(session);
		}
	}

	protected override bool ActivatePoint(MechaRangedCollectSession session)
	{
		return session.Point.ActivateSession(session.SkillId);
	}

	protected override void SendStartRequest(MechaRangedCollectSession session)
	{
		session.NetGateway.SendHookStart(session.ServerEntityId);
	}

	protected override void OnSessionActivated(MechaRangedCollectSession session)
	{
		ExecuteRequestedCollect(session);
	}

	private void TryFinalizeResolvedSession(MechaRangedCollectSession session)
	{
		if (IsCurrentSession(session) && session.SkillEnded && session.LogicalCollectResolved)
		{
			if (session.LogicalCollectSucceeded)
			{
				session.Point.ApplyCollectSuccess();
				CompleteSession(session);
			}
			else
			{
				session.Point.RollbackCollectFailure();
				InterruptSession(session, endSkill: false, "MechaRangedCollect collect request failed");
			}
		}
	}

	protected override void EndSkill(MechaRangedCollectSession session, string reason)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("RoleEntityId", session.CommitContext.CurrentRoleHandle.Id);
		buffer[1] = ("SkillId", session.SkillId);
		buffer[2] = ("Reason", reason);
		instance.Info((ELogModule)29, (ELogAuthor)80, "[机甲远程采集] End skill requested", (ReadOnlySpan<(string, object)>)buffer);
		WorldEntity? entity = session.CommitContext.CurrentRoleHandle.Entity;
		if (entity != null)
		{
			((Entity)entity).GetComponent<CharacterSkillComponent>()?.EndSkill(session.SkillId, reason);
		}
	}

	protected override void EndPointSession(MechaRangedCollectSession session, bool interrupted)
	{
		if (session.PointActivated)
		{
			if (!session.TryMarkPointEnded())
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("SessionToken", session.Token);
				buffer[1] = ("TargetEntityId", session.Point.GetEntityHandle().Id);
				buffer[2] = ("TargetEntityConfigId", session.Point.GetCompatibilityBackend()?.EntityConfigId);
				buffer[3] = ("Interrupted", interrupted);
				instance.Error((ELogModule)31, (ELogAuthor)80, "[机甲远程采集] 同一会话重复执行结束行为", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				session.Point.EndSession(interrupted, session.ServerEntityId, session.NetGateway);
			}
		}
	}

	protected override void LogSessionLifecycle(MechaRangedCollectSession session, string eventName, string? reason = null)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray10<(string, object)> buffer = default;
		buffer[0] = ("Event", eventName);
		buffer[1] = ("SessionToken", session.Token);
		buffer[2] = ("PointId", session.PointId);
		buffer[3] = ("TargetEntityId", session.Point.GetEntityHandle().Id);
		buffer[4] = ("TargetEntityConfigId", session.Point.GetCompatibilityBackend()?.EntityConfigId);
		buffer[5] = ("ServerEntityId", session.ServerEntityId);
		buffer[6] = ("RoleEntityId", session.CommitContext.CurrentRoleHandle.Id);
		buffer[7] = ("SkillId", session.SkillId);
		buffer[8] = ("State", session.State);
		buffer[9] = ("Reason", reason);
		instance.Info((ELogModule)31, (ELogAuthor)80, "[机甲远程采集] Session lifecycle", (ReadOnlySpan<(string, object)>)buffer);
	}
}
