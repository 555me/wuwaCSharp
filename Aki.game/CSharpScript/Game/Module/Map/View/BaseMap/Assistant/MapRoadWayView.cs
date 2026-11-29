using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.View.BaseMap.Assistant;

public class MapRoadWayView : UiPanelBase
{
	public static class EComponents
	{
		public const int RoadWayTexture = 0;
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	public void SetTexture(string path)
	{
		UUITexture texture = GetTexture(0);
		TrySetTextureByPath(path, texture, null, (bool success) =>
		{
			UUITexture val = texture;
			if (val != null)
			{
				((UUITextureBase)val).SetSizeFromTexture();
			}
		});
	}
}
