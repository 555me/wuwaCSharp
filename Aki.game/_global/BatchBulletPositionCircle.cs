using System;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Utils;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class BatchBulletPositionCircle : IBatchBulletPositionShape
{
	public double AngleInterval;

	public Vector? Center;

	public bool Clockwise = true;

	public Vector Forward = Vector.Create();

	public double Radius;

	public double BeginAngle;

	public EBatchBulletBeginRotator BeginRotator = EBatchBulletBeginRotator.切线方向;

	public double DistToTarget;

	public Vector? StartPos;

	private BatchBulletPositionCircle()
	{
	}

	public bool IsDestroyOnEnd()
	{
		return false;
	}

	public bool IsSummonChildBullet()
	{
		return false;
	}

	public float GetDelay()
	{
		return 0f;
	}

	public void OnBreak()
	{
	}

	public void OnEnd()
	{
	}

	public UniTask Load()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public static BatchBulletPositionCircle Create(CharacterCustomValueComponent customValueComp, SBatchBulletPositionCircle config)
	{
		BatchBulletPositionCircle batchBulletPositionCircle = new BatchBulletPositionCircle();
		batchBulletPositionCircle.FromUeConfig(customValueComp, config);
		return batchBulletPositionCircle;
	}

	public void FromUeConfig(CharacterCustomValueComponent customValueComp, SBatchBulletPositionCircle config)
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		AngleInterval = (double)customValueComp.GetBlackboard(config.AngleIntervalKey, TFormulaValue.FromDouble(0.0));
		Center = (customValueComp.GetBlackboard(config.CenterKey).TryGetVector(out Vector value) ? value : null);
		Clockwise = config.Clockwise;
		Rotator obj = (customValueComp.GetBlackboard(config.ForwardKey).TryGetRotator(out Rotator value2) ? value2 : null);
		if (obj != null)
		{
			obj.Vector(Forward);
		}
		Radius = (double)customValueComp.GetBlackboard(config.RadiusKey, TFormulaValue.FromDouble(0.0));
		BeginAngle = config.BeginAngle;
		BeginRotator = TEnumAsByte<EBatchBulletBeginRotator>.op_Implicit(config.BeginRotator);
		DistToTarget = (double)customValueComp.GetBlackboard(config.DistToTarget, TFormulaValue.FromDouble(0.0));
		StartPos = (customValueComp.GetBlackboard(config.StartPosKey).TryGetVector(out Vector value3) ? value3 : null);
	}

	public Transform? ToTransform(int index)
	{
		Transform val = Transform.Create();
		val.SetLocation((IVector)(object)Center);
		Vector val2 = Vector.Create();
		double num = BeginAngle + (double)index * AngleInterval * (double)(Clockwise ? 1 : (-1));
		Forward.RotateAngleAxis(num, Vector.UpVectorProxy, val2);
		val2.MultiplyEqual(Radius);
		val.GetLocation().AdditionEqual(val2);
		if (BeginRotator == EBatchBulletBeginRotator.切线方向)
		{
			Forward.RotateAngleAxis(num + 90.0, Vector.UpVectorProxy, val2);
			Rotator val3 = Rotator.Create();
			val2.Rotation((IRotator)(object)val3);
			val3.Quaternion(val.GetRotation());
		}
		else if (BeginRotator == EBatchBulletBeginRotator.法线方向)
		{
			Rotator val4 = Rotator.Create();
			val2.Normalize(9.99999993922529E-09);
			val2.Rotation((IRotator)(object)val4);
			val4.Quaternion(val.GetRotation());
		}
		return val;
	}

	public Vector? ToTargetLocation(Transform? transform)
	{
		if (transform == null || Math.Abs(DistToTarget) < 1E-08)
		{
			return null;
		}
		Vector val = Vector.Create();
		transform.GetRotation().GetForwardVector(val);
		val.MultiplyEqual(DistToTarget);
		if (StartPos != null)
		{
			val.AdditionEqual(StartPos);
		}
		else
		{
			val.AdditionEqual(transform.GetLocation());
		}
		return val;
	}
}
