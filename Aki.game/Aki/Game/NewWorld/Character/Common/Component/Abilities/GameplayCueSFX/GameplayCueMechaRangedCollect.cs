using System;
using Aki.Game.LevelGamePlay.SceneInteractHook.MechaRangedCollect;
using Aki.Game.NewWorld.Character.Common.Component.Input.Processor;
using Aki.Game.NewWorld.Character.Common.Component.Input.Processor.MechaRangedCollect;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using UnrealEngine;

namespace Aki.Game.NewWorld.Character.Common.Component.Abilities.GameplayCueSFX;

public class GameplayCueMechaRangedCollect : GameplayCueBase
{
	private enum EMechaRangedCollectEffectState
	{
		Outbound,
		WaitingForExecute,
		Returning,
		Finished
	}

	private const float NORMALIZE = 0.01f;

	private CharacterBuffComponent? BuffComponent;

	private IMechaRangedCollectService? Service;

	private float CurrentMoveSpeed;

	private EMechaRangedCollectEffectState EffectState;

	private FVector FrontLocation;

	private GameplayCueHookCommonItem? HookItem;

	private bool IsCollectingWithProgress;

	private long RangedCollectEffectBuffId;

	private GrapplingHookPointComponent? RangedCollectTarget;

	private float ReturnInitialSpeed;

	private long SessionToken;

	private int TargetEntityId;

	protected override void OnInit()
	{
	}

	public override void OnDisable()
	{
		FinishRangedCollectEffect("GameplayCue disabled");
	}

	protected override void OnTick(float delta)
	{
		if (HookItem != null)
		{
			switch (EffectState)
			{
			case EMechaRangedCollectEffectState.Outbound:
				OutboundTick(delta);
				break;
			case EMechaRangedCollectEffectState.WaitingForExecute:
				WaitingForExecuteTick();
				break;
			case EMechaRangedCollectEffectState.Returning:
				ReturningTick(delta);
				break;
			default:
				throw new ArgumentOutOfRangeException();
			case EMechaRangedCollectEffectState.Finished:
				break;
			}
		}
	}

	protected override void OnCreate()
	{
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		Service = SceneInteractSessionHostResolver.ResolveForOwner((Entity?)(object)EntityHandle.Entity)?.FindService<IMechaRangedCollectService>(EntityHandle.Id);
		if (Service == null || !Service.TryGetTargetSnapshot(out var snapshot) || snapshot.SkillId != MechaRangedCollectConfig.GetSkillIdForRelease())
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)80, "GameplayCueMechaRangedCollect播放失败, 当前远程采集目标已失效", default(ReadOnlySpan<(string, object)>));
			return;
		}
		SessionToken = snapshot.SessionToken;
		TargetEntityId = snapshot.EntityId;
		RangedCollectTarget = EntitySystem.Instance.GetComponent<GrapplingHookPointComponent>(snapshot.EntityId);
		GrapplingHookPointComponent? rangedCollectTarget = RangedCollectTarget;
		if (rangedCollectTarget == null || !((EntityComponent)rangedCollectTarget).Valid)
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)80, "GameplayCueMechaRangedCollect播放失败, 当前远程采集目标后端已失效", new ReadOnlySpan<(string, object)>(("TargetEntityId", (object)snapshot.EntityId)));
			FinishRangedCollectEffect("Target backend invalid during cue creation");
			return;
		}
		WorldEntity? entity = EntityHandle.Entity;
		BuffComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterBuffComponent>() : null);
		CharacterBuffComponent? buffComponent = BuffComponent;
		if (buffComponent == null || !((EntityComponent)buffComponent).Valid)
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)80, "GameplayCueMechaRangedCollect播放失败, 机甲Buff组件已失效", default(ReadOnlySpan<(string, object)>));
			FinishRangedCollectEffect("Buff component invalid during cue creation");
			return;
		}
		Nullable dynamicFName = FNameUtil.GetDynamicFName(CueConfig.Socket);
		USkeletalMeshComponent mesh = ((ACharacter)ActorInternal).Mesh;
		if (!dynamicFName.HasValue || mesh == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("HasMesh", mesh != null);
			buffer[1] = ("Socket", CueConfig.Socket);
			instance.Error((ELogModule)76, (ELogAuthor)80, "GameplayCueMechaRangedCollect播放失败, 机甲Mesh或Socket无效", (ReadOnlySpan<(string, object)>)buffer);
			FinishRangedCollectEffect("Mesh or socket invalid during cue creation");
			return;
		}
		FVectorDouble val = ((USceneComponent)mesh).D_GetSocketLocation(dynamicFName.Value);
		FrontLocation = FVectorDouble.op_Implicit(ref val);
		RangedCollectEffectBuffId = snapshot.BuffId;
		IsCollectingWithProgress = snapshot.CollectingWithProgress;
		ReturnInitialSpeed = snapshot.ReturnInitialSpeed;
		CurrentMoveSpeed = MechaRangedCollectConfig.OutboundMoveParams.InitialSpeed;
		EffectState = EMechaRangedCollectEffectState.Outbound;
		HookItem = GameplayCueHookCommonItem.Spawn(ActorInternal, dynamicFName.Value, FVectorDouble.op_Implicit(ref FrontLocation), GetResourcePaths());
		if (HookItem == null)
		{
			FinishRangedCollectEffect("Hook effect item creation failed");
		}
	}

	public override void OnChangeRole(EntityHandle newEntityHandle)
	{
	}

	protected override void OnDestroy()
	{
		FinishRangedCollectEffect("GameplayCue destroyed");
		if (HookItem != null)
		{
			HookItem.Destroy();
			HookItem = null;
		}
	}

	private void OutboundTick(float delta)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (!TryGetTargetLocation(out var targetLocation))
		{
			FinishRangedCollectEffect("Target invalid during outbound presentation");
			return;
		}
		RangedCollectOutboundMoveParams outboundMoveParams = MechaRangedCollectConfig.OutboundMoveParams;
		if (MoveFront(targetLocation, outboundMoveParams.Acceleration, outboundMoveParams.MaxSpeed, outboundMoveParams.CaptureDistance, delta))
		{
			EMechaRangedCollectRequestResult eMechaRangedCollectRequestResult = Service?.NotifyEffectHitTarget(SessionToken, TargetEntityId) ?? EMechaRangedCollectRequestResult.RejectedNoSession;
			if (eMechaRangedCollectRequestResult == EMechaRangedCollectRequestResult.Executed)
			{
				StartReturning();
			}
			else if (eMechaRangedCollectRequestResult.IsAccepted())
			{
				EffectState = EMechaRangedCollectEffectState.WaitingForExecute;
			}
			else
			{
				FinishRangedCollectEffect("Effect hit notification rejected");
			}
		}
	}

	private void WaitingForExecuteTick()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (!TryGetTargetLocation(out var targetLocation))
		{
			FinishRangedCollectEffect("Target invalid while waiting for execute");
			return;
		}
		FrontLocation = targetLocation;
		HookItem?.Tick(FVectorDouble.op_Implicit(ref FrontLocation));
		IMechaRangedCollectService? service = Service;
		if (service != null && service.TryGetTargetSnapshot(SessionToken, out var snapshot) && snapshot.EntityId == TargetEntityId && snapshot.CollectExecuted)
		{
			StartReturning();
		}
	}

	private void ReturningTick(float delta)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (IsCollectingWithProgress)
		{
			GrapplingHookPointComponent? rangedCollectTarget = RangedCollectTarget;
			if (rangedCollectTarget != null && ((EntityComponent)rangedCollectTarget).Valid && ((EntityComponent)RangedCollectTarget).Active)
			{
				HookItem?.Tick(RangedCollectTarget.HookLocation.ToUeVector(false));
			}
			return;
		}
		USkeletalMeshComponent mesh = ((ACharacter)ActorInternal).Mesh;
		Nullable dynamicFName = FNameUtil.GetDynamicFName(CueConfig.Socket);
		if (mesh == null || !dynamicFName.HasValue)
		{
			FinishRangedCollectEffect("Mesh or socket invalid during return presentation");
			return;
		}
		RangedCollectReturnMoveParams returnMoveParams = MechaRangedCollectConfig.ReturnMoveParams;
		FVectorDouble val = ((USceneComponent)mesh).D_GetSocketLocation(dynamicFName.Value);
		FVector targetLocation = FVectorDouble.op_Implicit(ref val);
		float num = FVector.DistSquared(ref FrontLocation, ref targetLocation);
		if (num > returnMoveParams.DistanceLimit * returnMoveParams.DistanceLimit)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("DistanceSquared", num);
			buffer[1] = ("DistanceLimit", returnMoveParams.DistanceLimit);
			instance.Error((ELogModule)76, (ELogAuthor)80, "机甲远程采集抓钩回程距离异常", (ReadOnlySpan<(string, object)>)buffer);
			FinishRangedCollectEffect("Return presentation exceeded distance limit");
		}
		else if (MoveFront(targetLocation, returnMoveParams.Acceleration, returnMoveParams.MaxSpeed, returnMoveParams.CaptureDistance, delta))
		{
			FinishRangedCollectEffect("Return presentation completed");
		}
	}

	private bool MoveFront(FVector targetLocation, float acceleration, float maxSpeed, float captureDistance, float delta)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		FVector val = (ref targetLocation) - (ref FrontLocation);
		float num = val.SizeSquared();
		if (num <= captureDistance * captureDistance)
		{
			FrontLocation = targetLocation;
			HookItem?.Tick(FVectorDouble.op_Implicit(ref FrontLocation));
			return true;
		}
		CurrentMoveSpeed = MathF.Min(CurrentMoveSpeed + acceleration * delta, maxSpeed);
		float num2 = MathF.Sqrt(num);
		float num3 = MathF.Min(CurrentMoveSpeed * delta, num2);
		ref FVector frontLocation = ref FrontLocation;
		FVector safeNormal = val.GetSafeNormal(0.01f);
		FVector val2 = (ref safeNormal) * num3;
		FrontLocation = (ref frontLocation) + (ref val2);
		HookItem?.Tick(FVectorDouble.op_Implicit(ref FrontLocation));
		return num3 >= num2;
	}

	private bool TryGetTargetLocation(out FVector targetLocation)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		targetLocation = default;
		GrapplingHookPointComponent? rangedCollectTarget = RangedCollectTarget;
		if (rangedCollectTarget == null || !((EntityComponent)rangedCollectTarget).Valid || !((EntityComponent)RangedCollectTarget).Active)
		{
			return false;
		}
		FVectorDouble val = RangedCollectTarget.HookLocation.ToUeVector(false);
		targetLocation = FVectorDouble.op_Implicit(ref val);
		return true;
	}

	private void StartReturning()
	{
		CurrentMoveSpeed = ReturnInitialSpeed;
		EffectState = EMechaRangedCollectEffectState.Returning;
	}

	private void FinishRangedCollectEffect(string? reason = null)
	{
		if (EffectState != EMechaRangedCollectEffectState.Finished)
		{
			EffectState = EMechaRangedCollectEffectState.Finished;
			Service?.NotifyPresentationFinished(SessionToken, TargetEntityId, reason);
			RemoveRangedCollectEffectBuff();
		}
	}

	private void RemoveRangedCollectEffectBuff()
	{
		if (RangedCollectEffectBuffId != 0L)
		{
			BuffComponent?.RemoveBuff(RangedCollectEffectBuffId, 1, "机甲远程采集抓钩表现结束");
			RangedCollectEffectBuffId = 0L;
		}
	}

	private string[] GetResourcePaths()
	{
		WorldEntity? entity = EntityHandle.Entity;
		BaseActorComponent baseActorComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null);
		string[] array = CueConfig.Resources();
		if (baseActorComponent == null || !((EntityComponent)baseActorComponent).Valid)
		{
			return array;
		}
		string[] array2 = new string[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = baseActorComponent.GetReplaceEffect(array[i]) ?? array[i];
		}
		return array2;
	}
}
