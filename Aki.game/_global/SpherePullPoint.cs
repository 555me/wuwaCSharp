using System;

public class SpherePullPoint : IClear
{
	private const double MIN_PULL_DISTANCE = 0.001;

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpCenter = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpGravityDown = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpOffset = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpEnd = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpDiff = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpDir = Vector.Create();

	public readonly Vector OutLocation = Vector.Create();

	private readonly Vector ToLocation = Vector.Create();

	private CharacterActorComponent? ActorComp;

	private bool Enable;

	private float MoveTime;

	private float ElapsedTime;

	public bool GetEnable()
	{
		return Enable;
	}

	public void Begin(float moveTime, CharacterActorComponent actorComp)
	{
		MoveTime = moveTime;
		ActorComp = actorComp;
		Enable = true;
		ElapsedTime = 0f;
	}

	public void Advance(float deltaSeconds, ISpherePullTarget target)
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp != null && !(ElapsedTime >= MoveTime))
		{
			ComputeTargetLocation(target, ToLocation);
			float num = ((MoveTime > 0f) ? (ElapsedTime / MoveTime) : 1f);
			float num2 = ((MoveTime > 0f) ? (deltaSeconds / MoveTime) : 0f);
			float num3 = MathUtils.Instance.Clamp(target.Curve.GetOffsetRate(num, num2), 0f, 1f);
			_ = BulletConstant.Instance.OpenMoveLog;
			Vector.Lerp(ActorComp.ActorLocationProxy, ToLocation, (double)num3, OutLocation);
			ActorComp.SetActorLocation(OutLocation.ToUeVector(false), "移动.球体牵引");
			ElapsedTime += deltaSeconds;
		}
	}

	private void ComputeTargetLocation(ISpherePullTarget target, Vector @out)
	{
		CharacterActorComponent? actorComp = ActorComp;
		Vector actorLocationProxy = actorComp.ActorLocationProxy;
		Vector tmpCenter = TmpCenter;
		tmpCenter.DeepCopy(target.Center);
		Vector tmpGravityDown = TmpGravityDown;
		tmpGravityDown.DeepCopy(target.GravityDirection);
		float defaultRadius = actorComp.DefaultRadius;
		float defaultHalfHeight = actorComp.DefaultHalfHeight;
		float num = Math.Max(0f, defaultHalfHeight - defaultRadius);
		tmpGravityDown.Multiply((double)num, TmpOffset);
		actorLocationProxy.Subtraction(TmpOffset, TmpEnd);
		double val = TmpEnd.Subtraction(tmpCenter, TmpDiff).Size();
		actorLocationProxy.Addition(TmpOffset, TmpEnd);
		double val2 = TmpEnd.Subtraction(tmpCenter, TmpDiff).Size();
		@out.DeepCopy(actorLocationProxy);
		double num2 = Math.Max(val, val2) + (double)defaultRadius - (double)target.Radius;
		if (num2 > 0.0)
		{
			Vector val3 = tmpCenter.Subtraction(actorLocationProxy, TmpDir);
			double num3 = val3.Size();
			if (num3 > 0.001)
			{
				double num4 = Math.Min(num2, num3);
				val3.Multiply(num4 / num3, val3);
				@out.Addition(val3, @out);
			}
		}
		_ = BulletConstant.Instance.OpenMoveLog;
		double num5 = GravityUtils.Instance.GetZnInGravity(tmpGravityDown, @out) - (double)defaultHalfHeight;
		if (num5 < (double)target.GroundHeight)
		{
			GravityUtils.Instance.AddZnInGravity(tmpGravityDown, @out, (double)target.GroundHeight - num5);
			_ = BulletConstant.Instance.OpenMoveLog;
		}
	}

	public void OnEnd()
	{
		Enable = false;
		ActorComp = null;
	}

	public bool ClearObject()
	{
		MoveTime = 0f;
		Enable = false;
		ElapsedTime = 0f;
		ActorComp = null;
		return true;
	}
}
