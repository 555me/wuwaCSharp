using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Teleport;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventSwitchTargetAssistCharacter : LevelEventBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CWaitTeleportEndAndExecute_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LevelEventSwitchTargetAssistCharacter _003C_003E4__this;

		public SwitchTargetAssistCharacter param;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LevelEventSwitchTargetAssistCharacter levelEventSwitchTargetAssistCharacter = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)122, (ELogAuthor)114, "LevelEventSwitchTargetAssistCharacter wait for teleport end", default(ReadOnlySpan<(string, object)>));
					goto IL_008d;
				}
				Awaiter val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_0086;
				IL_0086:
				val.GetResult();
				goto IL_008d;
				IL_008d:
				if (TeleportModel.Instance.IsTeleport)
				{
					YieldAwaitable val2 = UniTask.Yield();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitTeleportEndAndExecute_003Ed__3>(ref val, ref this);
						return;
					}
					goto IL_0086;
				}
				Log.Instance.Info((ELogModule)122, (ELogAuthor)114, "LevelEventSwitchTargetAssistCharacter teleport end, continue execute", default(ReadOnlySpan<(string, object)>));
				levelEventSwitchTargetAssistCharacter.ExecuteAfterTeleport(param);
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

	public LevelEventSwitchTargetAssistCharacter(int id)
		: base(id)
	{
	}

	private static UniTask<bool> WaitUpdateSceneTeam()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		return SceneTeamModel.Instance.LoadTeamPromise?.Promise ?? UniTask.FromResult<bool>(true);
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		SwitchTargetAssistCharacter val = (SwitchTargetAssistCharacter)(object)((inParams is SwitchTargetAssistCharacter) ? inParams : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)114, "LevelEventSwitchTargetAssistCharacter，参数错误", default(ReadOnlySpan<(string, object)>));
			FinishExecute(value: false);
		}
		else if (TeleportModel.Instance.IsTeleport)
		{
			UniTaskExtensions.Forget(WaitTeleportEndAndExecute(val));
		}
		else
		{
			ExecuteAfterTeleport(val);
		}
	}

	[AsyncStateMachine(typeof(_003CWaitTeleportEndAndExecute_003Ed__3))]
	private UniTask WaitTeleportEndAndExecute(SwitchTargetAssistCharacter param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitTeleportEndAndExecute_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.param = param;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitTeleportEndAndExecute_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ExecuteAfterTeleport(SwitchTargetAssistCharacter param)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (SceneTeamModel.Instance.IsTeamReady)
		{
			ExecuteImpl(param);
			return;
		}
		UniTaskExtensions.ContinueWith<bool>(WaitUpdateSceneTeam(), (Action<bool>)((bool r) =>
		{
			Log.Instance.Info((ELogModule)35, (ELogAuthor)114, "LevelEventSwitchTargetAssistCharacter wait for scene team", default(ReadOnlySpan<(string, object)>));
			ExecuteImpl(param);
		}));
	}

	private void ExecuteImpl(SwitchTargetAssistCharacter param)
	{
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		int id = param.Id;
		EntityHandle trialRoleByGroupId = SceneTeamModel.Instance.GetTrialRoleByGroupId(id);
		if (trialRoleByGroupId == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)114, "LevelEventSwitchTargetAssistCharacter，未找到对应角色", default(ReadOnlySpan<(string, object)>));
			FinishExecute(value: false);
			return;
		}
		EMechaDriverUpdatePoly value = CalcMechaDriverChangeMethod(getCurrentEntity, trialRoleByGroupId);
		SceneTeamController.Instance.RequestChangeRole(trialRoleByGroupId.CreatureDataId, new RequestChangeRoleParams
		{
			FilterSameRole = true,
			MechaDriverPoly = value
		});
		CharacterActorComponent component = ((Entity)trialRoleByGroupId.Entity).GetComponent<CharacterActorComponent>();
		object obj;
		if (getCurrentEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			obj = ((entity == null) ? null : ((Entity)entity).GetComponent<CharacterActorComponent>()?.ActorLocationProxy);
		}
		Vector val = (Vector)obj;
		if (val != null && Vector.DistSquared(val, component.ActorLocationProxy) <= SceneTeamModel.Instance.AiRoleRangeDisableDistSquared)
		{
			FinishExecute(value: true);
			return;
		}
		UniTaskExtensions.ContinueWith<bool>(TeleportController.Instance.TeleportPlayer(new ITeleportContextParam
		{
			ClientReason = "LevelEventSwitchTargetAssistCharacter",
			TargetPosition = WorldGlobal.ToUeVector((IVector?)(object)component.ActorLocationProxy),
			TargetRotation = (IRotator?)(object)component.ActorRotationProxy,
			TeleportMode = ETeleportMode.Auto,
			NeedRequestToServer = false
		}), (Action<bool>)((bool r) =>
		{
			FinishExecute(value: true);
		}));
	}

	private EMechaDriverUpdatePoly CalcMechaDriverChangeMethod(EntityHandle? goDownRole, EntityHandle? goBattleRole)
	{
		object obj;
		if (goDownRole == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = goDownRole.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CreatureDataComponent>() : null);
		}
		CreatureDataComponent creatureDataComponent = (CreatureDataComponent)obj;
		object obj2;
		if (goBattleRole == null)
		{
			obj2 = null;
		}
		else
		{
			WorldEntity? entity2 = goBattleRole.Entity;
			obj2 = ((entity2 != null) ? ((Entity)entity2).GetComponent<CreatureDataComponent>() : null);
		}
		CreatureDataComponent creatureDataComponent2 = (CreatureDataComponent)obj2;
		if (creatureDataComponent != null && creatureDataComponent.IsMecha())
		{
			return EMechaDriverUpdatePoly.Clear;
		}
		if (creatureDataComponent != null && !creatureDataComponent.IsMecha() && creatureDataComponent2 != null && creatureDataComponent2.IsMecha())
		{
			return EMechaDriverUpdatePoly.UseGoDown;
		}
		return EMechaDriverUpdatePoly.Keep;
	}
}
