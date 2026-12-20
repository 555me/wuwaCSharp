using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Geograph;

public static class GeographMapCoordUtil
{
	public static Nullable ScreenAnchorToMapPosition(FVector2D screenAnchor, Vector2D mapUiPosition, float mapScale)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (mapScale <= 0f)
		{
			return null;
		}
		return new FVector2D((float)(((double)screenAnchor.X - mapUiPosition.X) / (double)mapScale), (float)(((double)screenAnchor.Y - mapUiPosition.Y) / (double)mapScale));
	}

	public static FVector2D MapPositionToScreenAnchor(FVector2D mapPosition, Vector2D mapUiPosition, float mapScale)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		return new FVector2D((float)((double)(mapPosition.X * mapScale) + mapUiPosition.X), (float)((double)(mapPosition.Y * mapScale) + mapUiPosition.Y));
	}

	public static float DistanceSquared(FVector2D a, FVector2D b)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		float num = a.X - b.X;
		float num2 = a.Y - b.Y;
		return num * num + num2 * num2;
	}

	public static bool IsWithinRange(FVector2D a, FVector2D b, float range)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return DistanceSquared(a, b) <= range * range;
	}

	public static (float MinX, float MaxX, float MinY, float MaxY) GetInsetRect(FVector2D halfSize, float insetX, float insetY, float percentBase)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		float num = halfSize.X * 2f * Math.Clamp(insetX, 0f, percentBase) / percentBase;
		float num2 = halfSize.Y * 2f * Math.Clamp(insetY, 0f, percentBase) / percentBase;
		return (MinX: 0f - halfSize.X + num, MaxX: halfSize.X - num, MinY: 0f - halfSize.Y + num2, MaxY: halfSize.Y - num2);
	}
}
