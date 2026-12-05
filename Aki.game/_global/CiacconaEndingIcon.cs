using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.CiacconaGal;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class CiacconaEndingIcon : GridProxyAbstract<CiacconaGalEndingData>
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

	public override void Refresh(CiacconaGalEndingData data, bool isSelected, int gridIndex)
	{
		string resourceId = "SP_PlotReasoningLock";
		if (data.IsFinished)
		{
			resourceId = ((data.Type == ECiacconaGalEndingType.Main) ? "SP_PlotReasoningFinishMain" : "SP_PlotReasoningFinishBranch");
		}
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetSpriteByPath(resourcePath, GetSprite(0), setSize: false);
	}
}
