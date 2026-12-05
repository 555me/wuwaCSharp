using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolMapArrowItem : UiPanelBase
{
	private class EComponents
	{
		public const int PnlRot = 0;
	}

	public int LocationId { get; private set; }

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

	public void SetLocationId(int locationId)
	{
		LocationId = locationId;
	}

	public void Refresh(FVector2D position, double degrees)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAnchorOffset(position);
		}
		SetAngle(degrees);
	}

	public void SetAngle(double degrees)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			FRotator val = new FRotator(0f, (float)degrees, 0f);
			item.SetUIRelativeRotation(ref val);
		}
	}
}
