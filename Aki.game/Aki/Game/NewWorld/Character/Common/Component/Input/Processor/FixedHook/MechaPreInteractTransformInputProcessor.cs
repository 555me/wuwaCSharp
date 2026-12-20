using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Game.LevelGamePlay.SceneInteract;
using Aki.Game.LevelGamePlay.SceneInteract.Point;
using Aki.Game.LevelGamePlay.SceneInteractHook;
using Aki.Game.LevelGamePlay.SceneInteractHook.FixedHook;
using Aki.Game.NewWorld.SceneItem.Common.Component;
using AkiClient.Game.Aki.Character.Input.Structures;
using CSharpScript.Game.Input;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace Aki.Game.NewWorld.Character.Common.Component.Input.Processor.FixedHook;

public sealed class MechaPreInteractTransformInputProcessor(int ownerEntityId) : ISceneInteractInputProcessor, IMechaPreInteractTransformService
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CBeginHandoffAsync_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IFixedHookService fixedHookService;

		public FixedHookHandoff handoff;

		public SceneInteractInputContext inputContext;

		public long leaseToken;

		public int mechaEntityId;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				bool result;
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = fixedHookService.TryBeginFromHandoffAsync(handoff, inputContext, leaseToken).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CBeginHandoffAsync_003Ed__27>(ref val, ref this);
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
				catch (Exception item)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("PointId", handoff.PointId);
					buffer[1] = ("MechaEntityId", mechaEntityId);
					buffer[2] = ("Exception", item);
					instance.Error((ELogModule)31, (ELogAuthor)80, "[机甲前置变身] 交接机甲交互点时发生异常,保留机甲状态", (ReadOnlySpan<(string, object)>)buffer);
					handoff.Point.GetRuntimeState()?.ReleaseProtocolLease(leaseToken);
					goto end_IL_0007;
				}
				if (!result)
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
					buffer2[0] = ("PointId", handoff.PointId);
					buffer2[1] = ("MechaEntityId", mechaEntityId);
					instance2.Warn((ELogModule)31, (ELogAuthor)80, "[机甲前置变身] 交接机甲交互点失败,保留机甲状态", (ReadOnlySpan<(string, object)>)buffer2);
				}
				end_IL_0007:;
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
	private struct _003CBeginTransformSkillAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaPreInteractTransformInputProcessor _003C_003E4__this;

		public Entity roleEntity;

		public long sessionToken;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaPreInteractTransformInputProcessor mechaPreInteractTransformInputProcessor = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = mechaPreInteractTransformInputProcessor.BeginTransformSkillCoreAsync(roleEntity, sessionToken);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CBeginTransformSkillAsync_003Ed__25>(ref val2, ref this);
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
				finally
				{
					if (num < 0 && mechaPreInteractTransformInputProcessor.LaunchingToken == sessionToken)
					{
						mechaPreInteractTransformInputProcessor.LaunchingToken = 0L;
					}
				}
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
	private struct _003CBeginTransformSkillCoreAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Entity roleEntity;

		public long sessionToken;

		public MechaPreInteractTransformInputProcessor _003C_003E4__this;

		private CharacterSkillComponent _003CskillComponent_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaPreInteractTransformInputProcessor mechaPreInteractTransformInputProcessor = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_00ab;
				}
				_003CskillComponent_003E5__2 = roleEntity.GetComponent<CharacterSkillComponent>();
				if (_003CskillComponent_003E5__2 != null)
				{
					goto IL_00ab;
				}
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("RoleEntityId", ((ObjectBase)roleEntity).Id);
				buffer[1] = ("SessionToken", sessionToken);
				instance.Warn((ELogModule)31, (ELogAuthor)80, "[机甲前置变身] 技能组件无效,放弃变身", (ReadOnlySpan<(string, object)>)buffer);
				mechaPreInteractTransformInputProcessor.AbortPending(sessionToken);
				goto end_IL_000e;
				IL_00ab:
				bool result;
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = _003CskillComponent_003E5__2.BeginSkillAsync(800077, new SkillParam
						{
							SkipReplaceSkill = true,
							Reason = "MechaPreInteractTransform input"
						}).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CBeginTransformSkillCoreAsync_003Ed__26>(ref val, ref this);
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
				catch (Exception item)
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
					buffer2[0] = ("RoleEntityId", ((ObjectBase)roleEntity).Id);
					buffer2[1] = ("SessionToken", sessionToken);
					buffer2[2] = ("Exception", item);
					instance2.Error((ELogModule)31, (ELogAuthor)80, "[机甲前置变身] 异步启动前置变身技能时发生异常", (ReadOnlySpan<(string, object)>)buffer2);
					mechaPreInteractTransformInputProcessor.EndTransformSkillIfOwned(_003CskillComponent_003E5__2, sessionToken, "MechaPreInteractTransform async launch exception");
					mechaPreInteractTransformInputProcessor.AbortPending(sessionToken);
					goto end_IL_000e;
				}
				if (!result)
				{
					Log instance3 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
					buffer3[0] = ("RoleEntityId", ((ObjectBase)roleEntity).Id);
					buffer3[1] = ("SessionToken", sessionToken);
					instance3.Warn((ELogModule)31, (ELogAuthor)80, "[机甲前置变身] 前置变身技能启动失败", (ReadOnlySpan<(string, object)>)buffer3);
					mechaPreInteractTransformInputProcessor.AbortPending(sessionToken);
				}
				else
				{
					global::Skill skill = _003CskillComponent_003E5__2.GetSkill(800077);
					if (mechaPreInteractTransformInputProcessor.PendingToken == sessionToken)
					{
						if (skill == null || !skill.Active)
						{
							Log instance4 = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
							buffer4[0] = ("RoleEntityId", ((ObjectBase)roleEntity).Id);
							buffer4[1] = ("SessionToken", sessionToken);
							instance4.Warn((ELogModule)31, (ELogAuthor)80, "[机甲前置变身] 前置变身技能已结束但未通知,放弃待交接目标", (ReadOnlySpan<(string, object)>)buffer4);
							mechaPreInteractTransformInputProcessor.AbortPending(sessionToken);
						}
					}
					else if (mechaPreInteractTransformInputProcessor.LastHandedOffToken != sessionToken)
					{
						mechaPreInteractTransformInputProcessor.EndTransformSkillIfOwned(_003CskillComponent_003E5__2, sessionToken, "MechaPreInteractTransform no longer pending");
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CskillComponent_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CskillComponent_003E5__2 = null;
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

	private const float PENDING_FALLBACK_TIMEOUT_MS = 10000f;

	private EntityHandle? PendingPlayerHandle;

	private FixedHookPoint? PendingPoint;

	private int PendingPointId;

	private HookInteractionRuntimeState? PendingRuntimeState;

	private Entity? PendingRoleEntity;

	private TimerHandle? PendingFallbackTimer;

	private long LastHandedOffToken;

	private long PendingToken;

	private long LaunchingToken;

	public ESceneInteractType InteractType => ESceneInteractType.MechaPreInteractTransform;

	public SInputCommand? HandlePress(ISceneInteractPoint point, SceneInteractInputContext inputContext)
	{
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Expected Obj, but got Unknown
		//IL_0538: Unknown result type (might be due to invalid IL or missing references)
		if (!(point is FixedHookPoint fixedHookPoint))
		{
			return null;
		}
		if (fixedHookPoint.GetInteractType() != InteractType)
		{
			return null;
		}
		int? pointId = SceneInteractPointManager.Instance.GetPointId(fixedHookPoint);
		EntityHandle currentRoleHandle = inputContext.CurrentRoleHandle;
		EntityHandle playerHandle = inputContext.PlayerHandle;
		Vector currentRoleLocation = inputContext.CurrentRoleLocation;
		WorldEntity worldEntity = currentRoleHandle?.Entity;
		if (!pointId.HasValue || currentRoleHandle?.Id != ownerEntityId || playerHandle == null || !playerHandle.Valid || currentRoleHandle == null || !currentRoleHandle.Valid || worldEntity == null || currentRoleLocation == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("PointId", pointId);
			buffer[1] = ("PlayerEntityId", playerHandle?.Id);
			buffer[2] = ("RoleEntityId", currentRoleHandle?.Id);
			instance.Warn((ELogModule)31, (ELogAuthor)80, "[机甲前置变身] 提交前置数据缺失", (ReadOnlySpan<(string, object)>)buffer);
			return InputLayer.GetSwallowCommand();
		}
		if (PendingToken != 0L)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("PendingPointId", PendingPointId);
			buffer2[1] = ("TargetEntityId", fixedHookPoint.GetEntityHandle().Id);
			instance2.Info((ELogModule)31, (ELogAuthor)80, "[机甲前置变身] 变身进行中,拒绝重复提交", (ReadOnlySpan<(string, object)>)buffer2);
			return InputLayer.GetSwallowCommand();
		}
		if (LaunchingToken == 0L)
		{
			global::Skill skill = ((Entity)worldEntity).GetComponent<CharacterSkillComponent>()?.GetSkill(800077);
			if (skill == null || !skill.Active)
			{
				if (!FixedHookCommitValidator.CanCommitPoint(fixedHookPoint, pointId.Value, currentRoleHandle, currentRoleLocation) || !CanTransformToMecha(fixedHookPoint, (Entity)(object)worldEntity, currentRoleHandle))
				{
					return InputLayer.GetSwallowCommand();
				}
				long token = SceneInteractHookSessionTokenAllocator.Allocate();
				HookInteractionRuntimeState runtimeState = fixedHookPoint.GetRuntimeState();
				if (runtimeState != null && !runtimeState.TryAcquireProtocolLease(token))
				{
					Log instance3 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
					buffer3[0] = ("TargetEntityId", fixedHookPoint.GetEntityHandle().Id);
					buffer3[1] = ("TargetEntityConfigId", fixedHookPoint.GetCompatibilityBackend()?.EntityConfigId);
					instance3.Info((ELogModule)31, (ELogAuthor)80, "[机甲前置变身] 实体协议被占用,拒绝变身", (ReadOnlySpan<(string, object)>)buffer3);
					return InputLayer.GetSwallowCommand();
				}
				PendingToken = token;
				LaunchingToken = token;
				PendingPoint = fixedHookPoint;
				PendingPointId = pointId.Value;
				PendingPlayerHandle = playerHandle;
				PendingRuntimeState = runtimeState;
				PendingRoleEntity = (Entity?)(object)worldEntity;
				PendingFallbackTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
				{
					OnPendingFallbackTimeout(token);
				}), 10000f, (Stat)null, (string)null, true, 1f);
				Log instance4 = Log.Instance;
				_003C_003Ey__InlineArray6<(string, object)> buffer4 = default;
				buffer4[0] = ("TargetEntityId", fixedHookPoint.GetEntityHandle().Id);
				buffer4[1] = ("TargetEntityConfigId", fixedHookPoint.GetCompatibilityBackend()?.EntityConfigId);
				buffer4[2] = ("RoleEntityId", currentRoleHandle.Id);
				buffer4[3] = ("PointId", pointId.Value);
				buffer4[4] = ("TransformSkillId", 800077);
				buffer4[5] = ("SessionToken", token);
				instance4.Info((ELogModule)31, (ELogAuthor)80, "[机甲前置变身] 触发前置变身技能", (ReadOnlySpan<(string, object)>)buffer4);
				UniTaskExtensions.Forget(BeginTransformSkillAsync((Entity)(object)worldEntity, token));
				return InputLayer.GetSwallowCommand();
			}
		}
		Log instance5 = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer5 = default;
		buffer5[0] = ("TargetEntityId", fixedHookPoint.GetEntityHandle().Id);
		buffer5[1] = ("RoleEntityId", currentRoleHandle?.Id);
		buffer5[2] = ("LaunchingToken", LaunchingToken);
		instance5.Info((ELogModule)31, (ELogAuthor)80, "[机甲前置变身] 上一次前置变身技能尚未结束,拒绝重复提交", (ReadOnlySpan<(string, object)>)buffer5);
		return InputLayer.GetSwallowCommand();
	}

	public void OnPointRemoved(int pointId)
	{
		if (PendingToken != 0L && PendingPointId == pointId)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PointId", pointId);
			buffer[1] = ("SessionToken", PendingToken);
			instance.Info((ELogModule)31, (ELogAuthor)80, "[机甲前置变身] 目标移除,放弃待交接目标", (ReadOnlySpan<(string, object)>)buffer);
			ClearPending(releaseLease: true);
		}
	}

	public void OnRoleChanged(EntityHandle? newRole, EntityHandle? oldRole)
	{
	}

	public void Clear()
	{
		ClearPending(releaseLease: true);
		LaunchingToken = 0L;
	}

	public bool IsTransformSessionPending(long sessionToken)
	{
		if (sessionToken != 0L && PendingToken == sessionToken)
		{
			return PendingPoint != null;
		}
		return false;
	}

	public bool TryGetPendingSessionToken(out long sessionToken)
	{
		sessionToken = ((PendingPoint != null && PendingToken != 0L && PendingToken == LaunchingToken) ? PendingToken : 0);
		return sessionToken != 0;
	}

	public EMechaPreInteractHandoffResult NotifyMechaReady(long sessionToken, int sourceCharacterEntityId, int mechaEntityId)
	{
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		if (PendingToken == 0L)
		{
			return EMechaPreInteractHandoffResult.RejectedNoSession;
		}
		if (sessionToken != PendingToken)
		{
			return EMechaPreInteractHandoffResult.RejectedTokenMismatch;
		}
		if (sourceCharacterEntityId != ownerEntityId)
		{
			return EMechaPreInteractHandoffResult.RejectedSourceOwnerMismatch;
		}
		Entity val = EntitySystem.Instance.Get(mechaEntityId);
		EntityHandle handleByEntity = CharacterModel.Instance.GetHandleByEntity(val);
		Vector val2 = ((val == null) ? null : val.GetComponent<CharacterActorComponent>()?.ActorLocationProxy);
		SceneInteractSessionHostComponent sceneInteractSessionHostComponent = SceneInteractSessionHostResolver.ResolveForOwner(val);
		if (handleByEntity != null && handleByEntity.Valid && val != null && ((ObjectBase)val).Valid)
		{
			CreatureDataComponent component = val.GetComponent<CreatureDataComponent>();
			if (component != null && component.IsMecha())
			{
				EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
				if (getCurrentEntity != null && getCurrentEntity.Id == mechaEntityId && val2 != null && val.GetComponent<CharacterSkillComponent>() != null && sceneInteractSessionHostComponent != null)
				{
					FixedHookPoint pendingPoint = PendingPoint;
					EntityHandle pendingPlayerHandle = PendingPlayerHandle;
					FixedHookPoint fixedHookPoint = ((pendingPoint == null) ? null : FindMechaPoint(pendingPoint, handleByEntity));
					int? num = ((fixedHookPoint == null) ? ((int?)null) : SceneInteractPointManager.Instance.GetPointId(fixedHookPoint));
					IFixedHookService fixedHookService = ((fixedHookPoint == null) ? null : sceneInteractSessionHostComponent.GetOrCreateFixedHookService(mechaEntityId, fixedHookPoint.GetInteractType()));
					if (pendingPlayerHandle == null || fixedHookPoint == null || !num.HasValue || fixedHookService == null)
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray4<(string, object)> buffer = default;
						buffer[0] = ("PointId", PendingPointId);
						buffer[1] = ("MechaEntityId", mechaEntityId);
						buffer[2] = ("HasMechaPoint", fixedHookPoint != null);
						buffer[3] = ("HasService", fixedHookService != null);
						instance.Warn((ELogModule)31, (ELogAuthor)80, "[机甲前置变身] 交接目标缺失,放弃交接", (ReadOnlySpan<(string, object)>)buffer);
						ClearPending(releaseLease: true);
						return EMechaPreInteractHandoffResult.RejectedTargetInvalid;
					}
					long leaseToken = (LastHandedOffToken = PendingToken);
					ClearPending(releaseLease: false);
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
					buffer2[0] = ("PointId", num);
					buffer2[1] = ("InteractType", fixedHookPoint.GetInteractType());
					buffer2[2] = ("TargetEntityId", fixedHookPoint.GetEntityHandle().Id);
					buffer2[3] = ("MechaEntityId", mechaEntityId);
					instance2.Info((ELogModule)31, (ELogAuthor)80, "[机甲前置变身] 移交机甲交互点", (ReadOnlySpan<(string, object)>)buffer2);
					UniTaskExtensions.Forget(BeginHandoffAsync(fixedHookService, new FixedHookHandoff(num.Value, fixedHookPoint), new SceneInteractInputContext(pendingPlayerHandle, handleByEntity, val2), leaseToken, mechaEntityId));
					return EMechaPreInteractHandoffResult.Accepted;
				}
			}
		}
		Log instance3 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
		buffer3[0] = ("SessionToken", sessionToken);
		buffer3[1] = ("MechaEntityId", mechaEntityId);
		instance3.Warn((ELogModule)31, (ELogAuthor)80, "[机甲前置变身] 机甲就绪通知校验失败,放弃交接", (ReadOnlySpan<(string, object)>)buffer3);
		ClearPending(releaseLease: true);
		return EMechaPreInteractHandoffResult.RejectedNewOwnerInvalid;
	}

	public void NotifyTransformAborted(long sessionToken)
	{
		if (PendingToken != 0L && sessionToken == PendingToken)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PointId", PendingPointId);
			buffer[1] = ("SessionToken", sessionToken);
			instance.Info((ELogModule)31, (ELogAuthor)80, "[机甲前置变身] 变身在机甲就绪前结束,放弃待交接目标", (ReadOnlySpan<(string, object)>)buffer);
			ClearPending(releaseLease: true);
		}
	}

	private static bool CanTransformToMecha(FixedHookPoint hook, Entity roleEntity, EntityHandle currentRole)
	{
		CharacterSkillComponent component = roleEntity.GetComponent<CharacterSkillComponent>();
		if (component == null || !component.IsCanUseSkill(800077))
		{
			return LogRejected(hook, currentRole, "前置变身技能不可用");
		}
		EntityHandle playerMecha = CharacterUtils.GetPlayerMecha();
		if (playerMecha == null || !playerMecha.Valid)
		{
			return LogRejected(hook, currentRole, "玩家没有可用机甲");
		}
		if (FindMechaPoint(hook, playerMecha) == null)
		{
			return LogRejected(hook, currentRole, "交互点没有对应的机甲侧交互点");
		}
		if (!InputFunctionVisionSkill1.CanEnterMechaForPreInteract(roleEntity))
		{
			return LogRejected(hook, currentRole, "当前状态不允许上机甲");
		}
		return true;
	}

	private static FixedHookPoint? FindMechaPoint(FixedHookPoint hook, EntityHandle mechaHandle)
	{
		WorldEntity? entity = hook.GetEntityHandle().Entity;
		return ((entity == null) ? null : ((Entity)entity).GetComponent<SceneInteractHookComponent>()?.GetPointForRole(mechaHandle)) as FixedHookPoint;
	}

	private static bool LogRejected(FixedHookPoint hook, EntityHandle currentRole, string reason)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("TargetEntityId", hook.GetEntityHandle().Id);
		buffer[1] = ("TargetEntityConfigId", hook.GetCompatibilityBackend()?.EntityConfigId);
		buffer[2] = ("RoleEntityId", currentRole.Id);
		buffer[3] = ("Reason", reason);
		instance.Info((ELogModule)31, (ELogAuthor)80, "[机甲前置变身] 变身前预检未通过", (ReadOnlySpan<(string, object)>)buffer);
		return false;
	}

	[AsyncStateMachine(typeof(_003CBeginTransformSkillAsync_003Ed__25))]
	private UniTask BeginTransformSkillAsync(Entity roleEntity, long sessionToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CBeginTransformSkillAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roleEntity = roleEntity;
		obj.sessionToken = sessionToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBeginTransformSkillAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CBeginTransformSkillCoreAsync_003Ed__26))]
	private UniTask BeginTransformSkillCoreAsync(Entity roleEntity, long sessionToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CBeginTransformSkillCoreAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roleEntity = roleEntity;
		obj.sessionToken = sessionToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBeginTransformSkillCoreAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CBeginHandoffAsync_003Ed__27))]
	private UniTask BeginHandoffAsync(IFixedHookService fixedHookService, FixedHookHandoff handoff, SceneInteractInputContext inputContext, long leaseToken, int mechaEntityId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		_003CBeginHandoffAsync_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.fixedHookService = fixedHookService;
		obj.handoff = handoff;
		obj.inputContext = inputContext;
		obj.leaseToken = leaseToken;
		obj.mechaEntityId = mechaEntityId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBeginHandoffAsync_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void EndTransformSkillIfOwned(CharacterSkillComponent skillComponent, long sessionToken, string reason)
	{
		if (PendingToken == 0L || PendingToken == sessionToken)
		{
			global::Skill skill = skillComponent.GetSkill(800077);
			if (skill != null && skill.Active)
			{
				skillComponent.EndSkill(800077, reason);
			}
		}
	}

	private void AbortPending(long sessionToken)
	{
		if (PendingToken == sessionToken)
		{
			ClearPending(releaseLease: true);
		}
	}

	private void OnPendingFallbackTimeout(long sessionToken)
	{
		PendingFallbackTimer = null;
		if (PendingToken == sessionToken)
		{
			Entity pendingRoleEntity = PendingRoleEntity;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("PointId", PendingPointId);
			buffer[1] = ("RoleEntityId", ((ObjectBase)(pendingRoleEntity?)).Id);
			buffer[2] = ("SessionToken", sessionToken);
			buffer[3] = ("TimeoutMs", 10000f);
			instance.Warn((ELogModule)31, (ELogAuthor)80, "[机甲前置变身] 待交接目标兜底超时,放弃待交接目标", (ReadOnlySpan<(string, object)>)buffer);
			ClearPending(releaseLease: true);
			CharacterSkillComponent characterSkillComponent = ((pendingRoleEntity != null && ((ObjectBase)pendingRoleEntity).Valid) ? pendingRoleEntity.GetComponent<CharacterSkillComponent>() : null);
			if (characterSkillComponent != null)
			{
				EndTransformSkillIfOwned(characterSkillComponent, sessionToken, "MechaPreInteractTransform pending fallback timeout");
			}
		}
	}

	private void ClearPending(bool releaseLease)
	{
		HookInteractionRuntimeState pendingRuntimeState = PendingRuntimeState;
		long pendingToken = PendingToken;
		if (PendingFallbackTimer != null)
		{
			TimerSystem.Instance.Remove(PendingFallbackTimer);
			PendingFallbackTimer = null;
		}
		PendingPlayerHandle = null;
		PendingPoint = null;
		PendingPointId = 0;
		PendingRuntimeState = null;
		PendingRoleEntity = null;
		PendingToken = 0L;
		if (releaseLease && pendingToken != 0L)
		{
			pendingRuntimeState?.ReleaseProtocolLease(pendingToken);
		}
	}
}
