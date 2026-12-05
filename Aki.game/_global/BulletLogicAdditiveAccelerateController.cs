using AkiClient.Game.Aki.Core.Fight;
using UnrealEngine;

public class BulletLogicAdditiveAccelerateController : BulletLogicController<LogicDataAdditiveAccelerate, object>
{
	private readonly BulletInfo? BulletInfo;

	public BulletLogicAdditiveAccelerateController(LogicDataAdditiveAccelerate bulletLogicBase, Entity bullet)
		: base(bulletLogicBase, bullet)
	{
		BulletInfo = (bullet as BulletEntity).GetBulletInfo();
	}

	public override void BulletLogicAction(object? param = null)
	{
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		LogicDataAdditiveAccelerate logicController = LogicController;
		if (BulletInfo.BulletDataMain.Move.Trajectory != EMoveTrajectory.限时命中子弹)
		{
			BulletMoveInfo moveInfo = BulletInfo.MoveInfo;
			CharacterMoveComponent? attackerMoveComp = BulletInfo.AttackerMoveComp;
			if (attackerMoveComp != null && attackerMoveComp.IsStandardGravity)
			{
				moveInfo.AdditiveAccelerateCurve = logicController.AccelerationCurve;
				Vector baseAdditiveAccelerate = moveInfo.BaseAdditiveAccelerate;
				FVector acceleration = logicController.Acceleration;
				baseAdditiveAccelerate.FromUeVector(ref acceleration);
				Vector additiveAccelerate = moveInfo.AdditiveAccelerate;
				acceleration = logicController.Acceleration;
				additiveAccelerate.FromUeVector(ref acceleration);
			}
			else
			{
				Quat val = Quat.Create(0.0, 0.0, 0.0, 1.0);
				GravityUtils.Instance.GetBaseQuatInGravityForActor(BulletInfo.AttackerActorComp, val);
				Vector val2 = BulletPool.CreateVector();
				FVector acceleration = logicController.Acceleration;
				val2.FromUeVector(ref acceleration);
				val.RotateVector(val2, moveInfo.BaseAdditiveAccelerate);
				BulletPool.RecycleVector(val2);
				moveInfo.AdditiveAccelerate.FromUeVector(moveInfo.BaseAdditiveAccelerate);
			}
		}
	}
}
