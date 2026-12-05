using System;
using System.Collections.Generic;
using UnrealEngine;

public class SpaceUtils : IStaticVariableResetter
{
	[StaticVariableRuleIgnore]
	private static readonly Vector[] boundPoints;

	[StaticVariableRuleIgnore]
	private static readonly Vector BoundsCenter;

	[StaticVariableRuleIgnore]
	private static readonly Vector BoundsExtent;

	[StaticVariableRuleIgnore]
	private static readonly Quat BoundsQuat;

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector;

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector2;

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector3;

	[StaticVariableRuleIgnore]
	private static readonly Quat InverseQuat;

	private static List<Vector> VectorPool;

	private static List<Vector> LeftPoints;

	private static List<Vector> RightPoints;

	[StaticVariableRuleIgnore]
	private static readonly Vector TempVectorForHugComponent;

	[StaticVariableRuleIgnore]
	private static readonly Vector TempMinDistance;

	static SpaceUtils()
	{
		boundPoints = new Vector[8]
		{
			Vector.Create(1.0, 1.0, 1.0),
			Vector.Create(1.0, 1.0, -1.0),
			Vector.Create(1.0, -1.0, 1.0),
			Vector.Create(1.0, -1.0, -1.0),
			Vector.Create(-1.0, 1.0, 1.0),
			Vector.Create(-1.0, 1.0, -1.0),
			Vector.Create(-1.0, -1.0, 1.0),
			Vector.Create(-1.0, -1.0, -1.0)
		};
		BoundsCenter = Vector.Create();
		BoundsExtent = Vector.Create();
		BoundsQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);
		TmpVector = Vector.Create();
		TmpVector2 = Vector.Create();
		TmpVector3 = Vector.Create();
		InverseQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);
		TempVectorForHugComponent = Vector.Create();
		TempMinDistance = Vector.Create();
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	private static Vector GetVectorFromPool()
	{
		if (VectorPool.Count > 0)
		{
			Vector result = VectorPool[VectorPool.Count - 1];
			VectorPool.RemoveAt(VectorPool.Count - 1);
			return result;
		}
		return Vector.Create();
	}

	private static void ReleaseVectorArray(List<Vector> array)
	{
		VectorPool.AddRange(array);
		array.Clear();
	}

	public static bool IsComponentInRingArea(Vector ringCenter, Vector ringSize, UPrimitiveComponent component, Vector? upVector = null)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		FBoxSphereBounds val = ((USceneComponent)component).D_GetComponentBounds();
		BoundsCenter.FromUeVector(ref val.Origin);
		BoundsExtent.FromUeVector(ref val.BoxExtent);
		double num = ringSize.X * ringSize.X;
		if (num < BoundsExtent.X * BoundsExtent.X || num < BoundsExtent.Y * BoundsExtent.Y)
		{
			BoundsCenter.Z = 0.0;
			BoundsExtent.Z = 0.0;
			TempVectorForHugComponent.Set(ringCenter.X, ringCenter.Y, 0.0);
			return IsComponentInRingAreaWhenCompHuge(BoundsCenter, BoundsExtent, TempVectorForHugComponent, ringSize.X);
		}
		BoundsQuat.FromUeQuat(((USceneComponent)component).K2_GetComponentQuaternion());
		BoundsCenter.Subtraction(ringCenter, TmpVector2);
		double z = ringSize.Z;
		double num2 = ringSize.Y * ringSize.Y;
		ERangeValid eRangeValid = ERangeValid.None;
		ERangeValid eRangeValid2 = ERangeValid.None;
		Vector[] array = boundPoints;
		foreach (Vector val2 in array)
		{
			BoundsExtent.Multiply(val2, TmpVector);
			BoundsQuat.RotateVector(TmpVector, TmpVector);
			TmpVector.AdditionEqual(TmpVector2);
			if (upVector != null)
			{
				double num3 = TmpVector.DotProduct(upVector);
				if (eRangeValid2 != ERangeValid.InRange)
				{
					if (num3 > z)
					{
						eRangeValid2 |= ERangeValid.Above;
					}
					else
					{
						eRangeValid2 = ((!(0.0 - num3 > z)) ? ERangeValid.InRange : (eRangeValid2 | ERangeValid.Below));
					}
				}
			}
			else if (eRangeValid2 != ERangeValid.InRange)
			{
				if (TmpVector.Z > z)
				{
					eRangeValid2 |= ERangeValid.Above;
				}
				else
				{
					eRangeValid2 = ((!(0.0 - TmpVector.Z > z)) ? ERangeValid.InRange : (eRangeValid2 | ERangeValid.Below));
				}
			}
			if (upVector != null)
			{
				Vector.VectorPlaneProject(TmpVector, upVector, TmpVector3);
				double num4 = TmpVector3.SizeSquared();
				if (eRangeValid != ERangeValid.InRange)
				{
					if (num4 > num)
					{
						eRangeValid |= ERangeValid.Above;
					}
					else
					{
						eRangeValid = ((!(num4 < num2)) ? ERangeValid.InRange : (eRangeValid | ERangeValid.Below));
					}
				}
			}
			else
			{
				double num5 = TmpVector.SizeSquared2D();
				if (eRangeValid != ERangeValid.InRange)
				{
					if (num5 > num)
					{
						eRangeValid |= ERangeValid.Above;
					}
					else
					{
						eRangeValid = ((!(num5 < num2)) ? ERangeValid.InRange : (eRangeValid | ERangeValid.Below));
					}
				}
			}
			if (eRangeValid2 == ERangeValid.InRange && eRangeValid == ERangeValid.InRange)
			{
				return true;
			}
		}
		return false;
	}

	private static bool IsComponentInRingAreaWhenCompHuge(Vector componentLocation, Vector boxExt, Vector ringLocation, double maxRadius)
	{
		ringLocation.Subtraction(componentLocation, TempMinDistance);
		if (TempMinDistance.X < 0.0)
		{
			TempMinDistance.X = 0.0 - TempMinDistance.X;
		}
		if (TempMinDistance.Y < 0.0)
		{
			TempMinDistance.Y = 0.0 - TempMinDistance.Y;
		}
		TempMinDistance.SubtractionEqual(boxExt);
		bool flag = false;
		if (TempMinDistance.X < 0.0)
		{
			TempMinDistance.X = 0.0;
			flag = true;
		}
		if (TempMinDistance.Y < 0.0)
		{
			if (flag)
			{
				return true;
			}
			TempMinDistance.Y = 0.0;
		}
		return TempMinDistance.DotProduct(TempMinDistance) <= maxRadius * maxRadius;
	}

	private static bool IgnoreInSectorArea(double sectorRadius)
	{
		if (!(BoundsExtent.X > sectorRadius))
		{
			return BoundsExtent.Y > sectorRadius;
		}
		return true;
	}

	public static bool IsComponentInSectorArea(Vector sectorCenter, Vector sectorSize, Quat sectorQuat, UPrimitiveComponent component)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		FBoxSphereBounds val = ((USceneComponent)component).D_GetComponentBounds();
		BoundsExtent.FromUeVector(ref val.BoxExtent);
		if (IgnoreInSectorArea(sectorSize.X))
		{
			return true;
		}
		BoundsCenter.FromUeVector(ref val.Origin);
		BoundsQuat.FromUeQuat(((USceneComponent)component).K2_GetComponentQuaternion());
		BoundsCenter.Subtraction(sectorCenter, TmpVector2);
		sectorQuat.Inverse(InverseQuat);
		double num = sectorSize.X * sectorSize.X;
		double num2 = 0.01745329238474369 * sectorSize.Y * 0.5;
		bool flag = num2 < Math.PI / 2.0;
		double z = sectorSize.Z;
		ERangeValid eRangeValid = ERangeValid.None;
		ERangeValid eRangeValid2 = ERangeValid.None;
		ERangeValid eRangeValid3 = ERangeValid.None;
		Vector[] array = boundPoints;
		foreach (Vector val2 in array)
		{
			BoundsExtent.Multiply(val2, TmpVector);
			BoundsQuat.RotateVector(TmpVector, TmpVector);
			TmpVector.AdditionEqual(TmpVector2);
			InverseQuat.RotateVector(TmpVector, TmpVector);
			if (eRangeValid2 != ERangeValid.InRange)
			{
				if (TmpVector.Z > z)
				{
					eRangeValid2 |= ERangeValid.Above;
				}
				else
				{
					eRangeValid2 = ((!(0.0 - TmpVector.Z > z)) ? ERangeValid.InRange : (eRangeValid2 | ERangeValid.Below));
				}
			}
			double num3 = TmpVector.SizeSquared2D();
			if (eRangeValid != ERangeValid.InRange && num3 <= num)
			{
				eRangeValid = ERangeValid.InRange;
			}
			double num4 = Math.Atan2(TmpVector.Y, TmpVector.X);
			if (eRangeValid3 != ERangeValid.InRange)
			{
				if (flag)
				{
					if (num4 > num2)
					{
						Vector vectorFromPool = GetVectorFromPool();
						vectorFromPool.DeepCopy(TmpVector);
						RightPoints.Add(vectorFromPool);
					}
					else if (0.0 - num4 > num2)
					{
						Vector vectorFromPool2 = GetVectorFromPool();
						vectorFromPool2.DeepCopy(TmpVector);
						LeftPoints.Add(vectorFromPool2);
					}
					else
					{
						eRangeValid3 = ERangeValid.InRange;
					}
				}
				else if (Math.Abs(num4) <= num2)
				{
					eRangeValid3 = ERangeValid.InRange;
				}
			}
			if (eRangeValid2 == ERangeValid.InRange && eRangeValid == ERangeValid.InRange && eRangeValid3 == ERangeValid.InRange)
			{
				if (flag)
				{
					ReleaseVectorArray(LeftPoints);
					ReleaseVectorArray(RightPoints);
				}
				return true;
			}
		}
		if (flag)
		{
			if (eRangeValid2 == ERangeValid.InRange && eRangeValid == ERangeValid.InRange && CheckLineCrossX())
			{
				ReleaseVectorArray(LeftPoints);
				ReleaseVectorArray(RightPoints);
				return true;
			}
			ReleaseVectorArray(LeftPoints);
			ReleaseVectorArray(RightPoints);
		}
		return false;
	}

	private static bool CheckLineCrossX()
	{
		foreach (Vector leftPoint in LeftPoints)
		{
			foreach (Vector rightPoint in RightPoints)
			{
				if (!(Math.Abs(rightPoint.Y - leftPoint.Y) < 1E-08) && rightPoint.X - (rightPoint.X - leftPoint.X) / (rightPoint.Y - leftPoint.Y) * rightPoint.Y >= 0.0)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool IsLocationInSideBullet(BulletInfo bulletInfo, Vector location)
	{
		double num = Vector.DistSquared(bulletInfo.GetCollisionLocation(), location);
		BulletDataBase bulletDataBase = bulletInfo.BulletDataMain.Base;
		Vector size = bulletDataBase.Size;
		switch (bulletDataBase.Shape)
		{
		case EBulletShape.Cube:
			if (num < size.X * size.X && num < size.Y * size.Y && num < size.Z * size.Z)
			{
				return true;
			}
			return false;
		case EBulletShape.Sphere:
			if (num < size.X * size.X)
			{
				return true;
			}
			return false;
		case EBulletShape.Cylinder:
			if (num < size.Y * size.Y)
			{
				return true;
			}
			return false;
		default:
			return false;
		}
	}

	public static void CreateStaticDefaultValue()
	{
		VectorPool = new List<Vector>();
		LeftPoints = new List<Vector>();
		RightPoints = new List<Vector>();
	}

	public static void ResetStaticDefaultValue()
	{
		VectorPool = null;
		LeftPoints = null;
		RightPoints = null;
	}
}
