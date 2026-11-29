using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivityRoleGuideRoleItem : UiPanelBase
{
	private class EComponents
	{
		public const int SpineActor = 0;
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(USpineSkeletonAnimationComponent));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeShow()
	{
		USpineSkeletonAnimationComponent? spine = GetSpine(0);
		if (spine != null)
		{
			spine.SetAnimation(0, "idle", true);
		}
	}
}
