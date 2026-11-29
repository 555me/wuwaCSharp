using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Render.RuntimeBP.Scene.Interaction;
using CSharpScript.Game.Module.WuwaGo.Controller.GameMode;
using CSharpScript.Game.Module.WuwaGo.Model;
using CSharpScript.Game.Module.WuwaGo.Model.GameplayEntity;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WuwaGo.Controller.GameplayEntity;

public class PullRodController : GameplayEntityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnExecuteAction_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PullRodController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PullRodController pullRodController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0160;
					}
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnExecuteAction_003Ed__16>(ref val, ref this);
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
				IWuWaGoInteractStateAction actionByState = pullRodController.PullRod.GetActionByState();
				if (actionByState != null)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("entityId", pullRodController.Entity.Id);
					buffer[1] = ("state", pullRodController.PullRod.State);
					instance.Info((ELogModule)351, (ELogAuthor)19, "拉杆触发", (ReadOnlySpan<(string, object)>)buffer);
					UniTask val2 = GameplayEntityActionExecutor.ExecuteActionList(pullRodController.GameMode, actionByState.ActionList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnExecuteAction_003Ed__16>(ref val, ref this);
						return;
					}
					goto IL_0160;
				}
				goto end_IL_000e;
				IL_0160:
				val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CWaitForInteractPresentation_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PullRodController _003C_003E4__this;

		private int _003CcancelToken_003E5__2;

		private int _003CremainingWaitMs_003E5__3;

		private int _003CstepWaitMs_003E5__4;

		private Awaiter<EWuWaGoTimeStopWaitResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PullRodController pullRodController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<EWuWaGoTimeStopWaitResult> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d4;
				}
				IPullRodPresentationWaitInfo pendingPresentationWaitInfo = pullRodController.PendingPresentationWaitInfo;
				pullRodController.PendingPresentationWaitInfo = null;
				if (pendingPresentationWaitInfo == null)
				{
					result = true;
				}
				else
				{
					int num2 = pullRodController.ResolveStatePresentationWaitMs(pendingPresentationWaitInfo);
					if (num2 > 0)
					{
						_003CcancelToken_003E5__2 = pullRodController.PresentationCancelToken;
						_003CremainingWaitMs_003E5__3 = num2;
						goto IL_00f5;
					}
					result = true;
				}
				goto end_IL_000e;
				IL_00f5:
				if (!pullRodController.IsDestroyed && _003CcancelToken_003E5__2 == pullRodController.PresentationCancelToken && _003CremainingWaitMs_003E5__3 > 0)
				{
					_003CstepWaitMs_003E5__4 = Math.Max(20, Math.Min(_003CremainingWaitMs_003E5__3, 50));
					val = WuWaGoTimeStop.Wait(_003CstepWaitMs_003E5__4).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<EWuWaGoTimeStopWaitResult>, _003CWaitForInteractPresentation_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_00d4;
				}
				result = !pullRodController.IsDestroyed && _003CcancelToken_003E5__2 == pullRodController.PresentationCancelToken;
				goto end_IL_000e;
				IL_00d4:
				if (val.GetResult() != EWuWaGoTimeStopWaitResult.Canceled)
				{
					_003CremainingWaitMs_003E5__3 -= _003CstepWaitMs_003E5__4;
					goto IL_00f5;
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

	private const int PULL_ROD_PRESENTATION_TIMEOUT_MS = 5000;

	private const int PULL_ROD_PRESENTATION_POLL_INTERVAL_MS = 50;

	private const int MILLISECONDS_PER_SECOND = 1000;

	private const int PLAY_RATE_FIX = 1;

	private bool IsDestroyed;

	private int PresentationCancelToken;

	private IPullRodPresentationWaitInfo? PendingPresentationWaitInfo;

	private WuWaGoPullRodEntity PullRod => Entity as WuWaGoPullRodEntity;

	public PullRodController(WuWaGoGameplayEntityBase entity, WuWaGoGameData gameData, WuWaGoGameModeBase gameMode)
		: base(entity, gameData, gameMode)
	{
	}

	protected override bool OnCreate()
	{
		if (!base.OnCreate())
		{
			return false;
		}
		IsDestroyed = false;
		ResetActorToEntityConfigInitialTransform();
		RegisterAttachedGridMoveParticipant();
		return true;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		IsDestroyed = true;
		UnregisterAttachedGridMoveParticipant();
	}

	public override void OnRollbackRestore()
	{
		PresentationCancelToken++;
	}

	public void PrepareInteractPresentation(EGameplayEntityState targetState)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		PendingPresentationWaitInfo = null;
		SceneItemActorComponent sceneItemActorComponent = GetSceneItemActorComponent();
		if (sceneItemActorComponent == null || !sceneItemActorComponent.GetIsSceneInteractionLoadCompleted() || !(sceneItemActorComponent.GetInteractionMainActor() is SceneInteractionActor sceneInteractionActor) || !((UnrealObject)sceneInteractionActor).IsValid())
		{
			return;
		}
		SSceneInteractionitem sSceneInteractionitem = ResolveInteractPresentationState(sceneInteractionActor, targetState, out var presentationStateKey);
		if (!((UnrealScriptStructProxy)(object)sSceneInteractionitem == (UnrealScriptStructProxy)null))
		{
			float playRate = ApplyStatePlayRate(sSceneInteractionitem);
			sceneInteractionActor.States[presentationStateKey] = sSceneInteractionitem;
			ULevelSequence val = sSceneInteractionitem.Sequence?.Sequence;
			if (val != null && ((UnrealObject)val).IsValid())
			{
				PendingPresentationWaitInfo = new PullRodPresentationWaitInfo
				{
					SceneActor = sceneInteractionActor,
					Sequence = val,
					PlayRate = playRate
				};
			}
		}
	}

	[AsyncStateMachine(typeof(_003CWaitForInteractPresentation_003Ed__14))]
	public UniTask<bool> WaitForInteractPresentation()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitForInteractPresentation_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitForInteractPresentation_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private float ApplyStatePlayRate(SSceneInteractionitem state)
	{
		float num = 1f;
		float globalMontagePlayRate = GetGlobalMontagePlayRate();
		num *= globalMontagePlayRate;
		if ((UnrealScriptStructProxy)(object)state.Sequence != (UnrealScriptStructProxy)null)
		{
			state.Sequence.PlayRate = num;
		}
		return num;
	}

	[AsyncStateMachine(typeof(_003COnExecuteAction_003Ed__16))]
	protected override UniTask OnExecuteAction()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnExecuteAction_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnExecuteAction_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private SceneItemActorComponent? GetSceneItemActorComponent()
	{
		EntityHandle? entityHandle = PullRod.EntityHandle;
		if (entityHandle == null)
		{
			return null;
		}
		WorldEntity? entity = entityHandle.Entity;
		if (entity == null)
		{
			return null;
		}
		return ((Entity)entity).GetComponent<SceneItemActorComponent>();
	}

	private SSceneInteractionitem? ResolveInteractPresentationState(SceneInteractionActor sceneActor, EGameplayEntityState targetState, out EKuroSceneInteractionState presentationStateKey)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected I4, but got Unknown
		presentationStateKey = (EKuroSceneInteractionState)0;
		Nullable val = ResolveSceneInteractionState(targetState);
		if (!val.HasValue)
		{
			return null;
		}
		EKuroSceneInteractionState currentState = sceneActor.GetCurrentState();
		SSceneInteractionitem sSceneInteractionitem = default;
		sceneActor.States.TryGetValue(currentState, ref sSceneInteractionitem);
		Nullable val2 = null;
		EKuroSceneInteractionState value = default;
		if (sSceneInteractionitem != null && sSceneInteractionitem.TransitionMap.TryGetValue(val.Value, ref value))
		{
			val2 = value;
		}
		presentationStateKey = (EKuroSceneInteractionState)(int)(val2 ?? val.Value);
		SSceneInteractionitem sSceneInteractionitem2 = default;
		sceneActor.States.TryGetValue(presentationStateKey, ref sSceneInteractionitem2);
		if ((UnrealScriptStructProxy)(object)sSceneInteractionitem2 == (UnrealScriptStructProxy)null)
		{
			return null;
		}
		return sSceneInteractionitem2;
	}

	private Nullable ResolveSceneInteractionState(EGameplayEntityState targetState)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		WorldEntity? worldEntity = PullRod.EntityHandle?.Entity;
		CreatureDataComponent creatureDataComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<CreatureDataComponent>() : null);
		if (creatureDataComponent == null)
		{
			return null;
		}
		Nullable gameplayTagById = GameplayTagUtils.GetGameplayTagById(GameplayTagUtils.GetTagIdByName(targetState.ToEnumString()));
		EKuroSceneInteractionState value = default;
		if (!gameplayTagById.HasValue || !creatureDataComponent.GetModelConfig().场景交互物状态列表.TryGetValue(gameplayTagById.Value, ref value))
		{
			return null;
		}
		return value;
	}

	private int ResolveStatePresentationWaitMs(IPullRodPresentationWaitInfo waitInfo)
	{
		SceneInteractionActor sceneActor = waitInfo.SceneActor;
		ULevelSequence sequence = waitInfo.Sequence;
		float playRate = waitInfo.PlayRate;
		if (!((UnrealObject)sceneActor).IsValid() || !((UnrealObject)sequence).IsValid() || playRate <= 0f)
		{
			return 0;
		}
		float activeSequenceRemainTime = sceneActor.GetActiveSequenceRemainTime(sequence);
		if (!float.IsFinite(activeSequenceRemainTime) || activeSequenceRemainTime <= 0f)
		{
			return 0;
		}
		float num = activeSequenceRemainTime * 1000f / playRate;
		if (!float.IsFinite(num) || num <= 0f)
		{
			return 0;
		}
		return Math.Min((int)Math.Ceiling(num), 5000);
	}

	private float GetGlobalMontagePlayRate()
	{
		float? num = WuWaGoGlobal.Setting?.MontagePlayRate;
		if (num.HasValue && num.GetValueOrDefault() > 0f)
		{
			return num.Value;
		}
		return 1f;
	}
}
