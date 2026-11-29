using System;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class AlertMarkScreenProjection
{
	private readonly Vector2D RootHalfSize = Vector2D.Create();

	private readonly Vector2D PointTransform = Vector2D.Create(1.0, -1.0);

	private readonly Vector TargetOffset = Vector.Create();

	private readonly Vector ProjectedOffset = Vector.Create();

	public void Convert(FVector2D screenPosition, APlayerController playerController, Vector2D result)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		int num2 = 0;
		playerController.GetViewportSize(ref num, ref num2);
		UUIItem? uiRootItem = UiLayer.Instance.UiRootItem;
		float width = uiRootItem.GetWidth();
		float height = uiRootItem.GetHeight();
		float num3 = width / (float)num;
		result.Set((double)screenPosition.X, (double)screenPosition.Y);
		RootHalfSize.Set((double)(width * 0.5f), (double)(height * 0.5f));
		result.MultiplyEqual((double)num3).SubtractionEqual(RootHalfSize).MultiplyEqual(PointTransform);
	}

	public static bool ClampToEllipse(Vector2D position, float majorAxis, float minorAxis, bool inFront)
	{
		double x = position.X;
		double y = position.Y;
		if (inFront && x * x / (double)(majorAxis * majorAxis) + y * y / (double)(minorAxis * minorAxis) <= 1.0)
		{
			return true;
		}
		float num = majorAxis * minorAxis / (float)Math.Sqrt((double)(minorAxis * minorAxis) * x * x + (double)(majorAxis * majorAxis) * y * y);
		position.MultiplyEqual((double)num);
		return false;
	}

	public void ProjectTargetToCameraFront(Vector targetLocation, Vector playerLocation, Vector cameraForward, Vector result)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		targetLocation.Subtraction(playerLocation, TargetOffset);
		FVectorDouble val = UKismetMathLibrary.D_ProjectVectorOnToVector(TargetOffset.ToUeVector(false), cameraForward.ToUeVector(false));
		FVectorDouble val2 = (ref val) * 2.0;
		ProjectedOffset.Set(val2.X, val2.Y, val2.Z);
		TargetOffset.SubtractionEqual(ProjectedOffset);
		playerLocation.Addition(TargetOffset, result);
	}
}
