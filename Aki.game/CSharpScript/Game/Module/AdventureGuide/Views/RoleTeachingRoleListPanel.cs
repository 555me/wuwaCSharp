using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.AdventureGuide.Views;

internal class RoleTeachingRoleListPanel : UiPanelBase
{
	private enum EComponent
	{
		ScrollView,
		Template
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public UUIScrollViewWithScrollbarComponent GetScrollView()
	{
		return GetScrollViewWithScrollbar(0);
	}

	public AUIBaseActor? GetTemplateActor()
	{
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		return (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null);
	}
}
