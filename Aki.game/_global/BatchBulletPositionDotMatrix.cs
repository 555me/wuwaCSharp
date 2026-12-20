using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class BatchBulletPositionDotMatrix : IBatchBulletPositionShape
{
	public Vector? Center;

	public List<Vector>? PositionOffset;

	public double PositionOffsetScale;

	public Rotator? Rotator;

	public Rotator? RotatorOffset;

	public EBatchBulletBeginRotator BeginRotator = EBatchBulletBeginRotator.切线方向;

	private BatchBulletPositionDotMatrix()
	{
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

	public float GetDelay()
	{
		return 0f;
	}

	public bool IsDestroyOnEnd()
	{
		return false;
	}

	public bool IsSummonChildBullet()
	{
		return false;
	}

	public static BatchBulletPositionDotMatrix Create(CharacterCustomValueComponent customValueComp, SBatchBulletPositionPointMatrix config)
	{
		BatchBulletPositionDotMatrix batchBulletPositionDotMatrix = new BatchBulletPositionDotMatrix();
		batchBulletPositionDotMatrix.FromUeConfig(customValueComp, config);
		return batchBulletPositionDotMatrix;
	}

	public void FromUeConfig(CharacterCustomValueComponent customValueComp, SBatchBulletPositionPointMatrix config)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		Center = (customValueComp.GetBlackboard(config.CenterKey).TryGetVector(out Vector value) ? value : null);
		PositionOffset = new List<Vector>();
		TArray<FVector> positionOffset = config.PositionOffset;
		int num = positionOffset.Num();
		for (int i = 0; i < num; i++)
		{
			PositionOffset.Add(Vector.Create((IVector)(object)positionOffset.Get(i)));
		}
		PositionOffsetScale = config.PositionOffsetScale;
		Rotator = (customValueComp.GetBlackboard(config.RotatorKey).TryGetRotator(out Rotator value2) ? value2 : null);
		RotatorOffset = Rotator.Create((IRotator)(object)config.RotatorOffset);
		BeginRotator = TEnumAsByte<EBatchBulletBeginRotator>.op_Implicit(config.BeginRotator);
	}

	public Transform? ToTransform(int index)
	{
		if (PositionOffset.Count <= index)
		{
			Log.Instance.Error((ELogModule)74, (ELogAuthor)21, "批量生成子弹失败，生成子弹数量超出 位置偏移 数量", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		Transform val = Transform.Create();
		val.SetLocation((IVector)(object)Center);
		val.SetRotation((IQuat)(object)Rotator.Quaternion((Quat)null));
		Vector val2 = PositionOffset[index];
		Vector val3 = Vector.Create();
		val2.Multiply(PositionOffsetScale, val3);
		val.TransformPosition(val3, val3);
		val.SetLocation((IVector)(object)val3);
		if (BeginRotator == EBatchBulletBeginRotator.切线方向)
		{
			val3.SubtractionEqual(Center);
			val3.Normalize(9.99999993922529E-09);
			Rotator val4 = Rotator.Create();
			val3.Rotation((IRotator)(object)val4);
			MathUtils.Instance.ComposeRotator(val4, RotatorOffset, (object)val.GetRotation());
		}
		return val;
	}

	public Vector? ToTargetLocation(Transform? transform)
	{
		return null;
	}
}
