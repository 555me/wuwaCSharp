using System;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.MoonChasing;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuestMultiLine.View.Items;

public class QuestMultiLineMapMoveComponent : BuildingMapMoveComponent
{
	public QuestMultiLineMapMoveComponent(UUIDraggableComponent draggable)
		: base(draggable, bindDrag: true, bindScroll: false)
	{
	}

	private static (int offsetX, int offsetY) GetSafeOffset()
	{
		int item = Math.Max(0, ConfigCommonParamById.GetIntConfig("QuestMultiLineDragOffsetX") ?? 100);
		int item2 = Math.Max(0, ConfigCommonParamById.GetIntConfig("QuestMultiLineDragOffsetY") ?? 100);
		return (offsetX: item, offsetY: item2);
	}

	protected override void UpdateMoveSafeArea()
	{
		var (num, num2) = GetSafeOffset();
		MoveSafeArea.MinX = -num;
		MoveSafeArea.MaxX = num;
		MoveSafeArea.MinY = -num2;
		MoveSafeArea.MaxY = num2;
	}

	protected override void UpdateMoveDangerousArea()
	{
		(int offsetX, int offsetY) safeOffset = GetSafeOffset();
		int item = safeOffset.offsetX;
		int item2 = safeOffset.offsetY;
		int num = item + 100;
		int num2 = item2 + 100;
		MoveDangerousArea.MinX = -num;
		MoveDangerousArea.MaxX = num;
		MoveDangerousArea.MinY = -num2;
		MoveDangerousArea.MaxY = num2;
	}
}
