using System;
using CSharpScript.Game.Module.WorldMap.ViewComponent;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Geograph;

public sealed class GeographMapBounds
{
	private Nullable OriginalMapRootSize;

	private Nullable ExpandedMapRootSize;

	public static Vector2D ClampMapPosition(Vector2D position, float mapScale, FVector2D crosshairAnchor, (GeographVector2DInt Min, GeographVector2DInt Max)? moveBox)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (!moveBox.HasValue || mapScale <= 0f)
		{
			return position;
		}
		(float MinX, float MaxX, float MinY, float MaxY) moveBoxMapUiRect = GetMoveBoxMapUiRect(moveBox.Value);
		float item = moveBoxMapUiRect.MinX;
		float item2 = moveBoxMapUiRect.MaxX;
		float item3 = moveBoxMapUiRect.MinY;
		float item4 = moveBoxMapUiRect.MaxY;
		float num = crosshairAnchor.X - item2 * mapScale;
		float num2 = crosshairAnchor.X - item * mapScale;
		float num3 = crosshairAnchor.Y - item4 * mapScale;
		float num4 = crosshairAnchor.Y - item3 * mapScale;
		position.X = ((num > num2) ? ((double)((num + num2) / 2f)) : Math.Clamp(position.X, num, num2));
		position.Y = ((num3 > num4) ? ((double)((num3 + num4) / 2f)) : Math.Clamp(position.Y, num3, num4));
		return position;
	}

	public void ExpandInputArea(WorldMapUiEntity? mapUi, (GeographVector2DInt Min, GeographVector2DInt Max)? moveBox, float minScaleRatio, FVector2D crosshairAnchor)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		UUIItem val = mapUi?.Map?.GetRootItem();
		if (mapUi == null || val == null || !((UnrealObject)val).IsValid() || !moveBox.HasValue)
		{
			return;
		}
		FVector2D viewPortSize = mapUi.ViewPortSize;
		if (!(minScaleRatio <= 0f) && !(viewPortSize.X <= 0f) && !(viewPortSize.Y <= 0f))
		{
			(float MinX, float MaxX, float MinY, float MaxY) moveBoxMapUiRect = GetMoveBoxMapUiRect(moveBox.Value);
			float item = moveBoxMapUiRect.MinX;
			float item2 = moveBoxMapUiRect.MaxX;
			float item3 = moveBoxMapUiRect.MinY;
			float item4 = moveBoxMapUiRect.MaxY;
			float num = viewPortSize.X / 2f;
			float num2 = viewPortSize.Y / 2f;
			float num3 = Math.Max(item2 + (num - crosshairAnchor.X) / minScaleRatio, 0f - item + (num + crosshairAnchor.X) / minScaleRatio);
			float num4 = Math.Max(item4 + (num2 - crosshairAnchor.Y) / minScaleRatio, 0f - item3 + (num2 + crosshairAnchor.Y) / minScaleRatio);
			num3 = (float)Math.Ceiling(num3 / 850f) * 850f;
			num4 = (float)Math.Ceiling(num4 / 850f) * 850f;
			if (!OriginalMapRootSize.HasValue || !IsMapRootExpanded(val))
			{
				OriginalMapRootSize = new FVector2D(val.GetWidth(), val.GetHeight());
			}
			float num5 = Math.Max(OriginalMapRootSize.Value.X, num3 * 2f);
			float num6 = Math.Max(OriginalMapRootSize.Value.Y, num4 * 2f);
			if (Math.Abs(val.GetWidth() - num5) > 0.01f)
			{
				val.SetWidth(num5);
			}
			if (Math.Abs(val.GetHeight() - num6) > 0.01f)
			{
				val.SetHeight(num6);
			}
			ExpandedMapRootSize = new FVector2D(num5, num6);
		}
	}

	public void RestoreInputArea(UUIItem? root)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (root != null && ((UnrealObject)root).IsValid())
		{
			Nullable originalMapRootSize = OriginalMapRootSize;
			if (originalMapRootSize.HasValue)
			{
				FVector2D valueOrDefault = originalMapRootSize.GetValueOrDefault();
				if (IsMapRootExpanded(root))
				{
					root.SetWidth(valueOrDefault.X);
					root.SetHeight(valueOrDefault.Y);
				}
			}
		}
		OriginalMapRootSize = null;
		ExpandedMapRootSize = null;
	}

	private bool IsMapRootExpanded(UUIItem root)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		Nullable expandedMapRootSize = ExpandedMapRootSize;
		if (expandedMapRootSize.HasValue)
		{
			FVector2D valueOrDefault = expandedMapRootSize.GetValueOrDefault();
			if (Math.Abs(root.GetWidth() - valueOrDefault.X) < 0.01f)
			{
				return Math.Abs(root.GetHeight() - valueOrDefault.Y) < 0.01f;
			}
		}
		return false;
	}

	private static (float MinX, float MaxX, float MinY, float MaxY) GetMoveBoxMapUiRect((GeographVector2DInt Min, GeographVector2DInt Max) moveBox)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		FVector2D val = GeographUiUtil.WorldToMapUi(moveBox.Min.X, moveBox.Min.Y);
		FVector2D val2 = GeographUiUtil.WorldToMapUi(moveBox.Max.X, moveBox.Max.Y);
		return (MinX: Math.Min(val.X, val2.X), MaxX: Math.Max(val.X, val2.X), MinY: Math.Min(val.Y, val2.Y), MaxY: Math.Max(val.Y, val2.Y));
	}
}
