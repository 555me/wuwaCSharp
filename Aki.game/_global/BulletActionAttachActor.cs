using System;
using UnrealEngine;

public class BulletActionAttachActor : BulletActionBase
{
	public BulletActionAttachActor(EBulletAction type)
		: base(type)
	{
	}

	protected override void OnExecute()
	{
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		BulletActionInfoAttachActor bulletActionInfoAttachActor = (BulletActionInfoAttachActor)ActionInfo;
		if (bulletActionInfoAttachActor.IsParentActor)
		{
			BulletInfo.Actor.K2_AttachToActor(bulletActionInfoAttachActor.Actor, bulletActionInfoAttachActor.SocketName ?? FName.NAME_None, bulletActionInfoAttachActor.LocationRule.Value, bulletActionInfoAttachActor.RotationRule.Value, bulletActionInfoAttachActor.ScaleRule.Value, bulletActionInfoAttachActor.WeldSimulatedBodies, true);
			BulletInfo.ActorComponent.NeedDetach = true;
			BulletInfo.ActorComponent.NeedDetachForBaseMovement = false;
			if (BulletConstant.Instance.OpenMoveLog)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("Bullet", BulletInfo.BulletRowName);
				ref(string, object) reference = ref buffer[1];
				AActor? actor = bulletActionInfoAttachActor.Actor;
				reference = ("Actor", (actor != null) ? ((UnrealUObject)actor).GetName() : null);
				buffer[2] = ("NeedDetach", BulletInfo.ActorComponent.NeedDetach);
				instance.Info((ELogModule)72, (ELogAuthor)21, "BulletActionAttachActor", (ReadOnlySpan<(string, object)>)buffer);
			}
			if (bulletActionInfoAttachActor.RelativeLocation.HasValue)
			{
				BulletInfo.Actor.D_K2_SetActorRelativeLocation(bulletActionInfoAttachActor.RelativeLocation.Value, true, ref WorldGlobal.SweepHitResult, true);
			}
			if (bulletActionInfoAttachActor.RelativeRotation.HasValue)
			{
				BulletInfo.Actor.K2_SetActorRelativeRotation(bulletActionInfoAttachActor.RelativeRotation.Value, true, ref WorldGlobal.SweepHitResult, true);
			}
		}
		else
		{
			bulletActionInfoAttachActor.Actor.K2_AttachToActor(BulletInfo.Actor, bulletActionInfoAttachActor.SocketName ?? FName.NAME_None, bulletActionInfoAttachActor.LocationRule.Value, bulletActionInfoAttachActor.RotationRule.Value, bulletActionInfoAttachActor.ScaleRule.Value, bulletActionInfoAttachActor.WeldSimulatedBodies, true);
			BulletInfo.ActorComponent.ChildrenAttached.Add(bulletActionInfoAttachActor.Actor);
			if (bulletActionInfoAttachActor.RelativeLocation.HasValue)
			{
				bulletActionInfoAttachActor.Actor.D_K2_SetActorRelativeLocation(bulletActionInfoAttachActor.RelativeLocation.Value, true, ref WorldGlobal.SweepHitResult, true);
			}
			if (bulletActionInfoAttachActor.RelativeRotation.HasValue)
			{
				bulletActionInfoAttachActor.Actor.K2_SetActorRelativeRotation(bulletActionInfoAttachActor.RelativeRotation.Value, true, ref WorldGlobal.SweepHitResult, true);
			}
		}
	}
}
