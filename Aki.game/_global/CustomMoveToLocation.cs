using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.LevelGamePlay;

public class CustomMoveToLocation : CustomActionBase
{
	private readonly CharacterMoveComponent MoveComp;

	private readonly CharacterAnimationComponent AnimComp;

	private readonly Vector TargetLocation;

	private readonly int ModelBufferTime;

	public CustomMoveToLocation(CharacterMoveComponent moveComp, CharacterAnimationComponent animComp, Vector targetLocation, Action? callback = null, Action? onStart = null, int modelBufferTime = 200)
	{
		MoveComp = moveComp;
		AnimComp = animComp;
		TargetLocation = targetLocation;
		Callback = callback;
		OnStart = onStart;
		ModelBufferTime = modelBufferTime;
	}

	protected override void OnRunAction()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if (MoveComp == null || TargetLocation == null)
		{
			Finish(success: false);
			return;
		}
		MoveCharacterPoint moveCharacterPoint = new MoveCharacterPoint
		{
			Index = 0,
			Position = TargetLocation,
			MoveState = (EPatrolMoveState)1
		};
		MoveCharacterConfig config = new MoveCharacterConfig
		{
			Points = OneOf<MoveCharacterPoint, IList<MoveCharacterPoint>>.op_Implicit(moveCharacterPoint),
			Navigation = true,
			IsFly = false,
			DebugMode = true,
			Loop = false,
			Callback = (ELevelEventState result) =>
			{
				//IL_0015: Unknown result type (might be due to invalid IL or missing references)
				//IL_0041: Unknown result type (might be due to invalid IL or missing references)
				//IL_0060: Unknown result type (might be due to invalid IL or missing references)
				Nullable val = AnimComp?.GetMeshTransform();
				if (val.HasValue)
				{
					MoveComp.ActorComp?.SetActorLocation(TargetLocation.ToUeVector(false), "[CharacterCustomActionComponent]", sweep: false);
					AnimComp?.SetModelBuffer(val.Value, ModelBufferTime);
				}
				((EntityComponent)MoveComp).Entity.GetComponent<CharacterUnifiedStateComponent>()?.SetMoveState(ECharMoveState.Stand);
				Finish(success: true);
			},
			ReturnTimeoutFailed = 2f,
			ReturnFalseWhenNavigationFailed = false,
			Distance = 10f
		};
		MoveComp.MoveAlongPath(config, "CustomMoveToLocation.OnStart");
	}

	protected override void OnAbort()
	{
		MoveComp.MoveController.StopMoveWithCallback(ELevelEventState.Success);
	}
}
