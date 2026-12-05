using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Dango;

internal class RoleInfoPanel : UiPanelBase
{
	internal enum ERoleInfoComponent
	{
		NameText,
		AttributeTagLayout,
		AttributeItem
	}

	private GenericLayout<AttributeItem, AttributeItemData>? Layout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIMultiTemplateLayout)),
			(2, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		UUIMultiTemplateLayout? multiTemplateLayout = GetMultiTemplateLayout(1);
		Func<AttributeItem> gridProxyCreateFunction = CreateAttributeItem;
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		Layout = new GenericLayout<AttributeItem, AttributeItemData>((UUILayoutBase)(object)multiTemplateLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	private AttributeItem CreateAttributeItem()
	{
		return new AttributeItem();
	}

	public void Refresh(AbyssDangoRoleData data)
	{
		string name = data.GetName();
		LguiUtil.Instance.SetLocalTextNew(GetText(0), name);
		RefreshAttribute(data);
	}

	private void RefreshAttribute(AbyssDangoRoleData data)
	{
		AttributeItemData attributeItemData = new AttributeItemData();
		attributeItemData.DangoRoleData = data;
		Layout?.RefreshByData(new _003C_003Ez__ReadOnlySingleElementList<AttributeItemData>(attributeItemData));
	}
}
