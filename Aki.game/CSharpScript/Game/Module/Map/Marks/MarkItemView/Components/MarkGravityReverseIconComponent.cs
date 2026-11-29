using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Map.MapDefine;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView.Components;

public class MarkGravityReverseIconComponent : MarkPanelBase
{
	public static class EComponents
	{
		public const int Icon = 0;
	}

	private EMapGravityDirection GravityDirection = EMapGravityDirection.Down;

	public EMapGravityDirection Gravity
	{
		get
		{
			return GravityDirection;
		}
		set
		{
			GravityDirection = value;
			if (GetSprite(0) != null)
			{
				UpdateIcon();
			}
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		((UUIItem)GetSprite(0)).SetUIActive(false);
		UpdateIcon();
	}

	private void UpdateIcon()
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath((Gravity == EMapGravityDirection.Down) ? "SP_OverviewDown" : "SP_OverviewUp");
		SetSpriteByPath(resourcePath, GetSprite(0), setSize: false, null, (bool success) =>
		{
			((UUIItem)GetSprite(0)).SetUIActive(true);
		});
	}
}
