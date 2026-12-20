using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Game.LevelGamePlay.SceneInteract;
using Aki.Game.LevelGamePlay.SceneInteract.Point;
using Aki.Game.LevelGamePlay.SceneInteractHook.FixedHook;
using Aki.Game.NewWorld.Character.Role.Mecha.Stunt;
using Aki.Game.NewWorld.Player.Component;
using AkiClient.Game.Aki.Character.Input.Structures;
using CSharpScript.Game.Input;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.NewWorld.Character.Common.Component.Input.Processor.FixedHook;

public sealed class FixedHookInputProcessor : SceneInteractHookProcessorBase<FixedHookSession, FixedHookPoint>, IFixedHookService
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLaunchSessionAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FixedHookInputProcessor _003C_003E4__this;

		public FixedHookSession session;

		public string reason;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FixedHookInputProcessor fixedHookInputProcessor = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = fixedHookInputProcessor.PublishAndLaunchSessionAsync(session, new SkillParam
					{
						Target = (Entity?)(object)session.Point.GetEntityHandle().Entity,
						SkipReplaceSkill = true,
						Reason = reason
					}).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLaunchSessionAsync_003Ed__11>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (!val.GetResult())
				{
					result = false;
				}
				else
				{
					WorldEntity? entity = session.CommitContext.CurrentRoleHandle.Entity;
					if (entity != null)
					{
						((Entity)entity).GetComponent<CharacterSkillComponent>()?.SetSkillAcceptInput(isCanBeInterrupt: true);
					}
					result = true;
				}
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
	private struct _003CTryBeginFromHandoffAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public SceneInteractInputContext inputContext;

		public FixedHookInputProcessor _003C_003E4__this;

		public FixedHookHandoff handoff;

		public long leaseToken;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FixedHookInputProcessor fixedHookInputProcessor = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01b8;
				}
				EntityHandle currentRoleHandle = inputContext.CurrentRoleHandle;
				if (currentRoleHandle == null || currentRoleHandle.Id != fixedHookInputProcessor.OwnerEntityId || !currentRoleHandle.Valid)
				{
					goto IL_0073;
				}
				EntityHandle? playerHandle = inputContext.PlayerHandle;
				if (playerHandle == null || !playerHandle.Valid || !FixedHookCommitValidator.CanHandoff(handoff.Point, handoff.PointId, currentRoleHandle))
				{
					goto IL_0073;
				}
				int skillId = fixedHookInputProcessor.ResolveSkillId(handoff.Point);
				if (fixedHookInputProcessor.TryBuildSession(handoff.Point, handoff.PointId, inputContext, skillId, out FixedHookSession session) && fixedHookInputProcessor.TryPrepareSessionSlot(handoff.PointId, skillId, "MechaPreInteractTransform handoff"))
				{
					if (leaseToken != 0L)
					{
						handoff.Point.GetRuntimeState()?.TryTransferProtocolLease(leaseToken, session.Token);
					}
					val = fixedHookInputProcessor.LaunchSessionAsync(session, "MechaPreInteractTransform handoff").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTryBeginFromHandoffAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_01b8;
				}
				if (leaseToken != 0L)
				{
					handoff.Point.GetRuntimeState()?.ReleaseProtocolLease(leaseToken);
				}
				result = false;
				goto end_IL_000e;
				IL_01b8:
				result = val.GetResult();
				goto end_IL_000e;
				IL_0073:
				if (leaseToken != 0L)
				{
					handoff.Point.GetRuntimeState()?.ReleaseProtocolLease(leaseToken);
				}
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

	private static readonly SceneInteractHookProcessorOptions Options = new SceneInteractHookProcessorOptions(1000f, 30000f, ESceneInteractHookSkillLifetimeMode.Finite);

	protected override string FeatureName => "FixedHook";

	public override ESceneInteractType InteractType { get; }

	public FixedHookInputProcessor(int ownerEntityId, ESceneInteractType interactType)
		: base(ownerEntityId, Options)
	{
		InteractType = interactType;
		Initialize();
	}

	public bool TryGetTargetSnapshot(out FixedHookTargetSnapshot snapshot)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		snapshot = default;
		FixedHookPoint fixedHookPoint = CurrentSession?.Point;
		if (fixedHookPoint == null)
		{
			return false;
		}
		GrapplingHookPointComponent compatibilityBackend = fixedHookPoint.GetCompatibilityBackend();
		WorldEntity entity = fixedHookPoint.GetEntityHandle().Entity;
		if (compatibilityBackend == null || !((EntityComponent)compatibilityBackend).Valid || entity == null || !((ObjectBase)entity).Valid)
		{
			return false;
		}
		Vector location = fixedHookPoint.GetLocation();
		if (location == null)
		{
			return false;
		}
		Vector burrowTargetPos = fixedHookPoint.GetBurrowTargetPos();
		snapshot = new FixedHookTargetSnapshot(location.ToUeVector(false), (burrowTargetPos != null) ? burrowTargetPos.ToUeVector(false) : default(FVectorDouble), CurrentSession.CommitContext.CurrentRoleHandle.Id, ((ObjectBase)entity).Id, CurrentSession.Token, fixedHookPoint.GetMechHookAcceleration(), compatibilityBackend.GetHookEffectBuffId(), CurrentSession.SkillId);
		return true;
	}

	[AsyncStateMachine(typeof(_003CTryBeginFromHandoffAsync_003Ed__8))]
	public UniTask<bool> TryBeginFromHandoffAsync(FixedHookHandoff handoff, SceneInteractInputContext inputContext, long leaseToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CTryBeginFromHandoffAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.handoff = handoff;
		obj.inputContext = inputContext;
		obj.leaseToken = leaseToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryBeginFromHandoffAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private int ResolveSkillId(FixedHookPoint hook)
	{
		int num = InteractType switch
		{
			ESceneInteractType.FixedHook => 100020, 
			ESceneInteractType.MechaFixedHook => 71014501, 
			ESceneInteractType.MechaBurrowHook => 71014502, 
			_ => 0, 
		};
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("TargetEntityId", hook.GetEntityHandle().Id);
		buffer[1] = ("InteractType", InteractType);
		buffer[2] = ("SkillId", num);
		instance.Info((ELogModule)31, (ELogAuthor)80, "[定点钩锁] Resolve SkillId", (ReadOnlySpan<(string, object)>)buffer);
		return num;
	}

	public override SInputCommand? HandlePress(ISceneInteractPoint point, SceneInteractInputContext inputContext)
	{
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("State", CurrentSession?.State);
		buffer[1] = ("RequestType", "HandlePress");
		instance.Info((ELogModule)31, (ELogAuthor)80, "[定点钩锁] 开始处理交互输入", (ReadOnlySpan<(string, object)>)buffer);
		if (!(point is FixedHookPoint fixedHookPoint))
		{
			return null;
		}
		if (fixedHookPoint.GetInteractType() != InteractType)
		{
			return null;
		}
		int? pointId = SceneInteractPointManager.Instance.GetPointId(point);
		if (!pointId.HasValue || !TryCreateSession(fixedHookPoint, pointId.Value, inputContext, out FixedHookSession session))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
			buffer2[0] = ("TargetEntityId", fixedHookPoint.GetEntityHandle().Id);
			buffer2[1] = ("TargetEntityConfigId", fixedHookPoint.GetCompatibilityBackend()?.EntityConfigId);
			buffer2[2] = ("PointId", pointId);
			buffer2[3] = ("RoleEntityId", inputContext.CurrentRoleHandle?.Id);
			instance2.Warn((ELogModule)31, (ELogAuthor)80, "[定点钩锁] 提交前置数据或门禁失败", (ReadOnlySpan<(string, object)>)buffer2);
			return InputLayer.GetSwallowCommand();
		}
		UniTaskExtensions.Forget<bool>(LaunchSessionAsync(session, "FixedHook input"));
		return InputLayer.GetSwallowCommand();
	}

	[AsyncStateMachine(typeof(_003CLaunchSessionAsync_003Ed__11))]
	private UniTask<bool> LaunchSessionAsync(FixedHookSession session, string reason)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLaunchSessionAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.session = session;
		obj.reason = reason;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLaunchSessionAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool TryCreateSession(FixedHookPoint hook, int pointId, SceneInteractInputContext inputContext, out FixedHookSession session)
	{
		session = null;
		EntityHandle currentRoleHandle = inputContext.CurrentRoleHandle;
		EntityHandle playerHandle = inputContext.PlayerHandle;
		Vector currentRoleLocation = inputContext.CurrentRoleLocation;
		int? num = ((currentRoleHandle != null && currentRoleHandle.Valid && currentRoleHandle.Entity != null) ? new int?(ResolveSkillId(hook)) : ((int?)null));
		if (currentRoleHandle == null || currentRoleHandle.Id != OwnerEntityId || !currentRoleHandle.Valid || playerHandle == null || !playerHandle.Valid || !num.HasValue || currentRoleLocation == null || !FixedHookCommitValidator.CanCommit(hook, pointId, currentRoleHandle, currentRoleLocation, num.Value))
		{
			return false;
		}
		if (!TryBuildSession(hook, pointId, inputContext, num.Value, out FixedHookSession session2) || !TryPrepareSessionSlot(pointId, num.Value, "FixedHook input"))
		{
			return false;
		}
		session = session2;
		return true;
	}

	private bool TryBuildSession(FixedHookPoint hook, int pointId, SceneInteractInputContext inputContext, int skillId, out FixedHookSession session)
	{
		session = null;
		EntityHandle currentRoleHandle = inputContext.CurrentRoleHandle;
		EntityHandle playerHandle = inputContext.PlayerHandle;
		if (currentRoleHandle == null || playerHandle == null || skillId == 0)
		{
			return false;
		}
		GrapplingHookPointComponent compatibilityBackend = hook.GetCompatibilityBackend();
		long num = compatibilityBackend?.ServerEntityId ?? 0;
		if (compatibilityBackend == null || !((EntityComponent)compatibilityBackend).Valid || num == 0L)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("TargetEntityId", hook.GetEntityHandle().Id);
			buffer[1] = ("TargetEntityConfigId", hook.GetCompatibilityBackend()?.EntityConfigId);
			buffer[2] = ("BackendValid", (compatibilityBackend != null) ? new bool?(((EntityComponent)compatibilityBackend).Valid) : ((bool?)null));
			buffer[3] = ("ServerEntityId", num);
			instance.Warn((ELogModule)31, (ELogAuthor)80, "[定点钩锁] 提交失败,钩锁后端无效", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		long token = AllocateSessionToken();
		FixedHookNetGateway netGateway = new FixedHookNetGateway(token, () =>
		{
			OnLockFailure(token);
		});
		session = new FixedHookSession(commitContext: new SceneInteractCommitContext(playerHandle, currentRoleHandle, token), token: token, pointId: pointId, skillId: skillId, serverEntityId: num, point: hook, netGateway: netGateway);
		return true;
	}

	private void OnLockFailure(long token)
	{
		FixedHookSession currentSession = CurrentSession;
		if (currentSession != null && currentSession.Token == token)
		{
			LogSessionLifecycle(currentSession, "Lock failure", "FixedHook lock request failed");
			InterruptSession(currentSession, endSkill: true, "FixedHook lock request failed");
		}
	}

	protected override void HandleSessionLifetimeWarning(FixedHookSession session, float timeoutMs)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray6<(string, object)> buffer = default;
		buffer[0] = ("SessionToken", session.Token);
		buffer[1] = ("State", session.State);
		buffer[2] = ("TargetEntityId", session.Point.GetEntityHandle().Id);
		buffer[3] = ("TargetEntityConfigId", session.Point.GetCompatibilityBackend()?.EntityConfigId);
		buffer[4] = ("SkillId", session.SkillId);
		buffer[5] = ("TimeoutMs", timeoutMs);
		instance.Error((ELogModule)31, (ELogAuthor)80, "[定点钩锁] Active 阶段持续过久仍未收到结束或中断事件", (ReadOnlySpan<(string, object)>)buffer);
	}

	protected override void HandleSkillEnded(FixedHookSession session)
	{
		MechStuntConfig mechStuntConfig = ((InteractType == ESceneInteractType.MechaFixedHook) ? session.Point.GetMechBehaviorConfig() : null);
		WorldEntity entity = session.CommitContext.PlayerHandle.Entity;
		int id = session.Point.GetEntityHandle().Id;
		CompleteSession(session);
		if (mechStuntConfig != null)
		{
			MechaStuntSessionComponent mechaStuntSessionComponent = ((entity != null) ? ((Entity)entity).GetComponent<MechaStuntSessionComponent>() : null);
			if (mechaStuntSessionComponent == null || !mechaStuntSessionComponent.BeginStunt(mechStuntConfig))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray6<(string, object)> buffer = default;
				buffer[0] = ("SessionToken", session.Token);
				buffer[1] = ("PointId", session.PointId);
				buffer[2] = ("TargetEntityId", id);
				buffer[3] = ("PlayerEntityId", session.CommitContext.PlayerHandle.Id);
				buffer[4] = ("StuntType", mechStuntConfig.StuntType);
				buffer[5] = ("HasStuntComponent", mechaStuntSessionComponent != null);
				instance.Warn((ELogModule)31, (ELogAuthor)80, "[定点钩锁] 完成后自动特技提交失败", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	protected override bool ActivatePoint(FixedHookSession session)
	{
		return session.Point.ActivateSession(session.SkillId, session.CommitContext.CurrentRoleHandle);
	}

	protected override void SendStartRequest(FixedHookSession session)
	{
		session.NetGateway.SendHookStartRequest(session.ServerEntityId);
	}

	protected override void EndSkill(FixedHookSession session, string reason)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("RoleEntityId", session.CommitContext.CurrentRoleHandle.Id);
		buffer[1] = ("SkillId", session.SkillId);
		buffer[2] = ("Reason", reason);
		instance.Info((ELogModule)29, (ELogAuthor)80, "[定点钩锁] End skill requested", (ReadOnlySpan<(string, object)>)buffer);
		WorldEntity? entity = session.CommitContext.CurrentRoleHandle.Entity;
		if (entity != null)
		{
			((Entity)entity).GetComponent<CharacterSkillComponent>()?.EndSkill(session.SkillId, reason);
		}
	}

	protected override void EndPointSession(FixedHookSession session, bool interrupted)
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
				instance.Error((ELogModule)31, (ELogAuthor)80, "[定点钩锁] 同一会话重复执行结束行为", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				session.Point.EndSession(interrupted, session.ServerEntityId, session.NetGateway);
			}
		}
	}

	protected override void LogSessionLifecycle(FixedHookSession session, string eventName, string? reason = null)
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
		instance.Info((ELogModule)31, (ELogAuthor)80, "[定点钩锁] Session lifecycle", (ReadOnlySpan<(string, object)>)buffer);
	}
}
