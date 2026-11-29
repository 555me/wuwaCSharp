using System;
using CSharpScript.Game.Utils;
using UnrealEngine;

namespace CSharpScript.Game.LevelFlow.Condition;

public class LevelFlowCubeRangeCondition : LevelFlowConditionBase
{
	private Vector Center = Vector.ZeroVectorProxy;

	private Vector Extent = Vector.ZeroVectorProxy;

	private Rotator Rotation = Rotator.Create();

	private BaseActorComponent? TargetActorComponent;

	private readonly Vector PrePosition = Vector.Create(0.0, 0.0, 0.0);

	private readonly Vector TempVector = Vector.Create();

	private readonly Vector TempVector1 = Vector.Create();

	private readonly Quat TempQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	public LevelFlowCubeRangeCondition Init(Vector center, Vector extent, Rotator rotation)
	{
		if (Global.BaseCharacter == null)
		{
			Log.Instance.Error((ELogModule)278, (ELogAuthor)59, "Invalid BaseCharacter", default(ReadOnlySpan<(string, object)>));
			return this;
		}
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(Global.BaseCharacter.EntityId);
		if (entityById == null || !entityById.Valid)
		{
			Log.Instance.Error((ELogModule)278, (ELogAuthor)59, "Invalid EntityId", new ReadOnlySpan<(string, object)>(("targetEntityId", (object)Global.BaseCharacter.EntityId)));
			return this;
		}
		TargetActorComponent = ((Entity)entityById.Entity).CheckGetComponent<BaseActorComponent>();
		if (TargetActorComponent == null)
		{
			return this;
		}
		Center = center;
		Extent = extent;
		Rotation = rotation;
		return this;
	}

	protected override void OnTick(float delta)
	{
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		if (TargetActorComponent == null || !((EntityComponent)TargetActorComponent).Valid)
		{
			Log.Instance.Error((ELogModule)278, (ELogAuthor)59, "TargetActorComponent is invalid", default(ReadOnlySpan<(string, object)>));
			FinishExecute(isSuccess: false);
			return;
		}
		Vector actorLocationProxy = TargetActorComponent.ActorLocationProxy;
		if (PrePosition.Equals(Vector.ZeroVectorProxy, 9.999999747378752E-05))
		{
			WorldPositionToLocal(actorLocationProxy, PrePosition);
			if (CheckInside(PrePosition))
			{
				PrePosition.DeepCopy(Vector.ZeroVectorProxy);
				FinishExecute(isSuccess: true);
			}
		}
		else
		{
			WorldPositionToLocal(actorLocationProxy, TempVector);
			if (CheckSegmentInCube(PrePosition, TempVector))
			{
				PrePosition.DeepCopy(Vector.ZeroVectorProxy);
				FinishExecute(isSuccess: true);
			}
			else
			{
				PrePosition.DeepCopy(TempVector);
			}
		}
		if (LevelFlowModel.Instance.IsDebug)
		{
			UKismetSystemLibrary.D_DrawDebugBox((UObject)(object)GlobalData.World, Center.ToUeVector(false), Extent.ToUeVector(false), ColorUtils.LinearRed, Rotation.ToUeRotator(), 1f, 10f);
		}
	}

	private bool CheckInside(Vector position)
	{
		if (Math.Abs(position.X) <= Extent.X && Math.Abs(position.Y) <= Extent.Y)
		{
			return Math.Abs(position.Z) <= Extent.Z;
		}
		return false;
	}

	private void WorldPositionToLocal(Vector worldPos, Vector localPos)
	{
		Vector val = worldPos.Subtraction(Center, localPos);
		Rotation.Quaternion(TempQuat);
		TempQuat.Inverse(TempQuat);
		TempQuat.RotateVector(val, localPos);
	}

	private bool CheckSegmentInCube(Vector segmentStart, Vector segmentEnd)
	{
		segmentEnd.Subtraction(segmentStart, TempVector1);
		double min = 0.0;
		double max = 1.0;
		if (!checkAxisInCube(segmentStart.X, TempVector1.X, 0.0 - Extent.X, Extent.X))
		{
			return false;
		}
		if (!checkAxisInCube(segmentStart.Y, TempVector1.Y, 0.0 - Extent.Y, Extent.Y))
		{
			return false;
		}
		if (!checkAxisInCube(segmentStart.Z, TempVector1.Z, 0.0 - Extent.Z, Extent.Z))
		{
			return false;
		}
		return true;
		bool checkAxisInCube(double original, double delta, double minValue, double maxValue)
		{
			if (Math.Abs(delta) < 9.999999747378752E-05)
			{
				if (original < minValue || original > maxValue)
				{
					return false;
				}
			}
			else
			{
				double num = (minValue - original) / delta;
				double num2 = (maxValue - original) / delta;
				if (num > num2)
				{
					double num3 = num2;
					num2 = num;
					num = num3;
				}
				min = Math.Max(num, min);
				max = Math.Min(num2, max);
				if (min > max)
				{
					return false;
				}
			}
			return true;
		}
	}
}
