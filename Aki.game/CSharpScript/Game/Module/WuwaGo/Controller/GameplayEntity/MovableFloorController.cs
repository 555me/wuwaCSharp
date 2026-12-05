using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Data.Gameplay.WuWaGo;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.WuwaGo.Controller.GameMode;
using CSharpScript.Game.Module.WuwaGo.Model;
using CSharpScript.Game.Module.WuwaGo.Model.GameplayEntity;
using CSharpScript.Game.Module.WuwaGo.Movement;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WuwaGo.Controller.GameplayEntity;

[Controller(0)]
public class MovableFloorController(WuWaGoGameplayEntityBase entity, WuWaGoGameData gameData, WuWaGoGameModeBase gameMode) : GameplayEntityControllerBase(entity, gameData, gameMode)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnExecuteAction_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnExecuteAction_003Ed__6>(ref val, ref this);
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

	private readonly HashSet<int> MoveSmokeEffectHandles = new HashSet<int>();

	private WuWaGoMovableFloorEntity MovableFloor => Entity as WuWaGoMovableFloorEntity;

	protected override bool OnCreate()
	{
		if (!base.OnCreate())
		{
			return false;
		}
		ResetActorToEntityConfigInitialTransform();
		RegisterAttachedGridMoveParticipant();
		return true;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		StopMoveSmokeEffect(immediately: true);
		RestoreInitialPosition();
		UnregisterAttachedGridMoveParticipant();
	}

	[AsyncStateMachine(typeof(_003COnExecuteAction_003Ed__6))]
	protected override UniTask OnExecuteAction()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COnExecuteAction_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnExecuteAction_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public IMovableFloorMoveRequest? CreateMoveRequest()
	{
		if (!MovableFloor.NeedMove)
		{
			return null;
		}
		WuWaGoGridController gridControllerById = GameMode.GetGridControllerById(Entity.StandGridId);
		if (gridControllerById == null)
		{
			Log.Instance.Error((ELogModule)348, (ELogAuthor)19, "移动板关联GridController不存在", new ReadOnlySpan<(string, object)>(("entityId", (object)Entity.Id)));
			MovableFloor.CancelPendingMove();
			return null;
		}
		Vector targetCoordinate = MovableFloor.GetTargetCoordinate();
		if (targetCoordinate == null)
		{
			Log.Instance.Error((ELogModule)348, (ELogAuthor)19, "移动板目标坐标不存在", new ReadOnlySpan<(string, object)>(("entityId", (object)Entity.Id)));
			MovableFloor.CancelPendingMove();
			return null;
		}
		return new MovableFloorMoveRequest
		{
			Controller = this,
			RelocationRequest = gridControllerById.CreateRelocationRequest(targetCoordinate)
		};
	}

	public void FinishMoveRequest()
	{
		MovableFloor.FinishMove();
	}

	public void CancelPendingMove()
	{
		MovableFloor.CancelPendingMove();
	}

	public void PlayMoveAudio()
	{
		PostAudioEventOnEntity(EWuWaGoAudioEventIndex.MovableFloorMove);
		PlayMoveSmokeEffect();
	}

	public void StopMoveSmokeEffect(bool immediately)
	{
		int[] array = new int[MoveSmokeEffectHandles.Count];
		MoveSmokeEffectHandles.CopyTo(array, 0);
		int[] array2 = array;
		foreach (int handle in array2)
		{
			StopMoveSmokeEffectByHandle(handle, "WuWaGo.MovableFloor.MoveSmoke.Stop", immediately);
		}
		MoveSmokeEffectHandles.Clear();
	}

	private void PlayMoveSmokeEffect()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		BP_WuWaGo_C? setting = WuWaGoGlobal.Setting;
		string text = ((setting != null) ? ((FSoftObjectPtr)setting.MoveFloorFx).ToAssetPathName() : null);
		if (text == null || StringUtils.IsBlank(text))
		{
			return;
		}
		UObject? actorAsObject = Entity.GetActorAsObject();
		AActor val = (AActor)(object)((actorAsObject is AActor) ? actorAsObject : null);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return;
		}
		int handle = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(val.D_GetTransform()), text, "WuWaGo.MovableFloor.MoveSmoke", new EffectContext(null, (UObject?)(object)val));
		if (EffectSystem.Instance.IsValid(handle))
		{
			MoveSmokeEffectHandles.Add(handle);
			EffectSystem.Instance.GetEffectActor(handle).K2_AttachToActor(val, (Nullable)null, (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)1, bWeldSimulatedBodies: false);
			EffectSystem.Instance.AddFinishCallback(handle, (int _) =>
			{
				CleanupMoveSmokeEffectHandle(handle);
			});
		}
	}

	private void StopMoveSmokeEffectByHandle(int handle, string reason, bool immediately)
	{
		MoveSmokeEffectHandles.Remove(handle);
		if (EffectSystem.Instance.IsValid(handle))
		{
			EffectSystem.Instance.StopEffectById(handle, reason, immediately);
		}
	}

	private void CleanupMoveSmokeEffectHandle(int handle)
	{
		MoveSmokeEffectHandles.Remove(handle);
	}

	private void RestoreInitialPosition()
	{
		Vector initialCoordinate = MovableFloor.GetInitialCoordinate();
		if (initialCoordinate == null)
		{
			return;
		}
		WuWaGoGameData gameData = GameData;
		WuWaGoGridController gridControllerById = GameMode.GetGridControllerById(Entity.StandGridId);
		if (gridControllerById == null)
		{
			MovableFloor.ResetToInitialState();
			return;
		}
		WuWaGoGrid grid = gridControllerById.Grid;
		if (!grid.Coordinate.Equals(initialCoordinate, 9.999999747378752E-05))
		{
			IWuWaGoGridRelocationRequest wuWaGoGridRelocationRequest = gridControllerById.CreateRelocationRequest(initialCoordinate);
			Transform originTransform = gameData.OriginTransform;
			if (originTransform != null)
			{
				MovableFloor.SetActorWorldLocation(WuWaGoUtil.GetWorldPositionByCoordinate(originTransform, initialCoordinate));
			}
			gameData.RelocateGridKey(grid, initialCoordinate);
			foreach (IWuWaGoGridMoveParticipant participant in wuWaGoGridRelocationRequest.Participants)
			{
				participant.CommitGridMove?.Invoke(wuWaGoGridRelocationRequest);
			}
			gameData.RebuildAllGridLinks();
		}
		MovableFloor.ResetToInitialState();
	}
}
