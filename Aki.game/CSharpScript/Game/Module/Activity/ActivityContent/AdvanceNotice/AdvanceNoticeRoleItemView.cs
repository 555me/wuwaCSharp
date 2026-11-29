using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.DreamLink;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.AdvanceNotice;

public class AdvanceNoticeRoleItemView : AdvanceNoticeItemView
{
	private enum EComponent
	{
		DescItem,
		ThemeTextTexture,
		SpineActor
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(USpineSkeletonAnimationComponent));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		base.OnStart();
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		GetSpine(2).SetAnimation(0, EDreamLinkSpineDefine.Idle.ToString(), true);
	}
}
