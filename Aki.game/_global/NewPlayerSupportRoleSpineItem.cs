using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.DreamLink;
using UnrealEngine;

public class NewPlayerSupportRoleSpineItem : NewPlayerSupportRoleBaseItem
{
	private class EComponentType
	{
		public const int DescItem = 0;

		public const int ThemeTextTexture = 1;

		public const int SpineActor = 2;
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
		GetItem(0).SetUIActive(false);
		((UUIItem)GetTexture(1)).SetUIActive(false);
	}

	public override void Refresh()
	{
		GetSpine(2).SetAnimation(0, EDreamLinkSpineDefine.Idle.ToString(), true);
	}
}
