using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Dango;

internal class BuffPanel : UiPanelBase
{
	private AbyssDangoRoleData? CurrentData;

	private GenericLayout<DangoAbyssTagItem, DangoAbyssDefine.DangoAbyssTagData>? TagScroller;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIMultiTemplateLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (3, new Action(ButtonClick)) };
	}

	private void ButtonClick()
	{
		AttrListScrollData[] dangoShowAttributeList = DangoAbyssModel.Instance.GetDangoShowAttributeList(CurrentData.GetId());
		UiManager.Instance.OpenView(EUiViewName.DangoAbyssAttributeDetailView, new List<AttrListScrollData>(dangoShowAttributeList));
	}

	protected override void OnStart()
	{
		UUIMultiTemplateLayout? multiTemplateLayout = GetMultiTemplateLayout(1);
		Func<DangoAbyssTagItem> gridProxyCreateFunction = CreateTagItem;
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		TagScroller = new GenericLayout<DangoAbyssTagItem, DangoAbyssDefine.DangoAbyssTagData>((UUILayoutBase)(object)multiTemplateLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	private DangoAbyssTagItem CreateTagItem()
	{
		return new DangoAbyssTagItem();
	}

	public void Refresh(AbyssDangoRoleData data)
	{
		CurrentData = data;
		RefreshTag(data);
	}

	private void RefreshTag(AbyssDangoRoleData data)
	{
		int id = data.GetId();
		List<DangoAbyssDefine.DangoAbyssTagData> list = new List<DangoAbyssDefine.DangoAbyssTagData>(DangoAbyssModel.Instance.GetDangoTagData(id, DangoAbyssDefine.ETagDataGetType.Valid));
		list.Sort((DangoAbyssDefine.DangoAbyssTagData a, DangoAbyssDefine.DangoAbyssTagData b) => b.Value.CompareTo(a.Value));
		TagScroller?.RefreshByData(list);
	}
}
