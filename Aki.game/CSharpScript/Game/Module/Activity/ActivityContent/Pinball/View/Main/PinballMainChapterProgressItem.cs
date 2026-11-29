using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Main;

public class PinballMainChapterProgressItem : GridProxyAbstract<PinballLevelRecordData>
{
	private enum EComponent
	{
		SprPointPerfect,
		SprPointFinish
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (0, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(PinballLevelRecordData levelData, bool isSelected, int gridIndex)
	{
		((UUIItem)GetSprite(1)).SetUIActive(levelData.PassStatus == EPinballLevelPassStatus.Finished);
		((UUIItem)GetSprite(0)).SetUIActive(levelData.PassStatus == EPinballLevelPassStatus.Perfect);
	}
}
