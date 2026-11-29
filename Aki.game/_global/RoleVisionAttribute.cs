using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleVisionAttribute : UiPanelBase
{
	private enum EComponent
	{
		VerticalLayout,
		LayoutItem
	}

	public GenericLayout<RoleAttributeItem, RoleAttributeSt>? AttributeScroller;

	private readonly UUIItem? SourceItem;

	private readonly Func<RoleAttributeItem> CreateSwitchItem = () => new RoleAttributeItem();

	public RoleVisionAttribute(UUIItem uiItem)
	{
		SourceItem = uiItem;
	}

	public void Init()
	{
		CreateThenShowByActor(((UActorComponent)SourceItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(0);
		Func<RoleAttributeItem> createSwitchItem = CreateSwitchItem;
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		AttributeScroller = new GenericLayout<RoleAttributeItem, RoleAttributeSt>((UUILayoutBase)(object)verticalLayout, createSwitchItem, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	public void Refresh(List<AttrListScrollData> data, bool needCheckBg = false)
	{
		List<RoleAttributeSt> list = new List<RoleAttributeSt>();
		if (data != null)
		{
			foreach (AttrListScrollData datum in data)
			{
				RoleAttributeSt roleAttributeSt = new RoleAttributeSt();
				roleAttributeSt.Data = datum;
				roleAttributeSt.NeedCheckBg = needCheckBg;
				list.Add(roleAttributeSt);
			}
		}
		AttributeScroller.RefreshByData(list);
	}
}
