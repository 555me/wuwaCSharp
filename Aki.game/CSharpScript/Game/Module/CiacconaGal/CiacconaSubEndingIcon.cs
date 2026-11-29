using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.CiacconaGal;

public class CiacconaSubEndingIcon : GridProxyAbstract<CiacconaGalSubEndingData>
{
	private class EEndingIconComponentDefine
	{
		public const int SpriteIcon = 0;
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

	public override void Refresh(CiacconaGalSubEndingData data, bool isSelected, int gridIndex)
	{
		string resourceId = "SP_PlotReasoningLock";
		if (data.IsFinished)
		{
			resourceId = ((data.Type == ECiacconaGalSubEndingType.Main) ? "SP_PlotReasoningFinishMain" : "SP_PlotReasoningFinishBranch");
		}
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetSpriteByPath(resourcePath, GetSprite(0), setSize: false);
	}
}
