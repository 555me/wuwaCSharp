using System;
using CSharpScript.Game.Utils;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.ItemInspect;

public class ConeRangeChecker : ItemInspectRangeChecker
{
	protected readonly Vector UpToDownVector = Vector.Create();

	private readonly Vector TempVector = Vector.Create();

	private float Height;

	private float Radius;

	protected override void OnInit(IShapeParams @params)
	{
		ConeShapeParams coneShapeParams = (ConeShapeParams)@params;
		Rotation.Vector(UpToDownVector);
		Height = coneShapeParams.Height;
		Radius = coneShapeParams.Radius;
	}

	public override bool IsPointInside(IVector point)
	{
		TempVector.DeepCopy(point);
		return MathUtils.Instance.IsLocationInsideCone(Location, UpToDownVector, (double)Height, (double)Radius, TempVector);
	}

	public override void DebugDraw()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		float height = Height;
		float radius = Radius;
		float num = (float)Math.Sqrt(height * height + radius * radius);
		float num2 = (float)Math.Atan(radius / height);
		UKismetSystemLibrary.D_DrawDebugCone((UObject)(object)GlobalData.World, Location.ToUeVector(false), UpToDownVector.ToUeVector(false), num, num2, num2, 12, ColorUtils.LinearRed, 1f, 0f);
	}
}
