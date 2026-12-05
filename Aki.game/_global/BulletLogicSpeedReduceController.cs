public class BulletLogicSpeedReduceController : BulletLogicController<LogicDataSpeedReduce, object>
{
	private const float TOLERANCE = 1E-05f;

	private const float MIN_WEIGHT = 50f;

	private readonly LogicDataSpeedReduce Parameter;

	private readonly BulletInfo BulletInfo;

	public BulletLogicSpeedReduceController(LogicDataSpeedReduce bulletLogicBase, Entity bullet)
		: base(bulletLogicBase, bullet)
	{
		BulletInfo = Bullet.GetBulletInfo();
		Parameter = bulletLogicBase;
	}

	public override void BulletLogicAction(object? param = null)
	{
		float characterWeight = BulletInfo.AttackerMoveComp.CharacterWeight;
		characterWeight = ((characterWeight < 50f) ? 50f : characterWeight);
		Entity firstVictim = BulletInfo.CollisionInfo.GetFirstVictim(new EBulletHitActorType[1] { EBulletHitActorType.Character });
		if (firstVictim != null && ((ObjectBase)firstVictim).Valid)
		{
			float? num = ((firstVictim != null) ? new float?(firstVictim.GetComponent<CharacterMoveComponent>().CharacterWeight) : ((float?)null));
			num = ((num < 50f) ? new float?(50f) : num);
			float? num2 = characterWeight - num * 0.1f * Parameter.SpeedDampingRatio;
			float? num3 = characterWeight + num * 0.1f * Parameter.SpeedDampingRatio;
			float? num4 = ((num3 < 1E-05f || num2 < 0f) ? new float?(0f) : (BulletInfo.MoveInfo.BulletSpeed * (num2 / num3)));
			num4 = ((num4 > 0f) ? num4 : new float?(0f));
			num4 = ((num4 < Parameter.MinSpeed) ? new float?(0f) : num4);
			BulletInfo.MoveInfo.BulletSpeed = num4.Value;
		}
	}

	public override void BulletLogicActionOnHitObstacles(object? param = null)
	{
		if (Parameter.IsNotThroughObstacles)
		{
			BulletInfo.MoveInfo.BulletSpeed = 0f;
		}
	}
}
