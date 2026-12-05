using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView.Components;

public class MarkOutOfBoundComponent : MarkPanelBase
{
	public static class EChildComponents
	{
		public const int DirectionItem = 0;
	}

	private const double RAD_2_DEG = 180.0 / Math.PI;

	private const double DEG_PI_4 = 90.0;

	private FRotator TempRotator = new FRotator();

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeShow()
	{
		UpdateRotation();
	}

	public void SetOutOfBoundDirection(Vector2D offset)
	{
		double num = Math.Atan2(offset.Y, offset.X) * (180.0 / Math.PI) - 90.0;
		TempRotator.Yaw = (float)num;
		if (IsShowOrShowing)
		{
			UpdateRotation();
		}
	}

	private void UpdateRotation()
	{
		GetItem(0).SetUIRelativeRotation(ref TempRotator);
	}

	public MarkOutOfBoundComponent()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
	}
}
