using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleTagDetailView : UiViewBase
{
	private enum EComponent
	{
		CaptionItem,
		RoleTagRoot,
		OtherTagRoot,
		TagItem
	}

	private PopupCaptionItem? CaptionItem;

	private GenericLayout<RoleTagDetailItem, int>? RoleTagLayout;

	private GenericLayout<RoleTagDetailItem, int>? OtherTagLayout;

	public RoleTagDetailView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIVerticalLayout)),
			(2, typeof(UUIVerticalLayout)),
			(3, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		if (!(OpenParam is int[] collection))
		{
			Log.Instance.Error((ELogModule)65, (ELogAuthor)59, "RoleTagDetailView无效tagList", default(ReadOnlySpan<(string, object)>));
			return;
		}
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(OnCloseCallBack);
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(1);
		Func<RoleTagDetailItem> gridProxyCreateFunction = InitRoleTagItem;
		AActor owner = ((UActorComponent)GetItem(3)).GetOwner();
		RoleTagLayout = new GenericLayout<RoleTagDetailItem, int>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		UUIVerticalLayout? verticalLayout2 = GetVerticalLayout(2);
		Func<RoleTagDetailItem> gridProxyCreateFunction2 = InitRoleTagItem;
		AActor owner2 = ((UActorComponent)GetItem(3)).GetOwner();
		OtherTagLayout = new GenericLayout<RoleTagDetailItem, int>((UUILayoutBase)(object)verticalLayout2, gridProxyCreateFunction2, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null));
		RoleTagLayout.RefreshByData(new List<int>(collection));
		List<int> allRoleTagList = RoleConfig.Instance.GetAllRoleTagList();
		OtherTagLayout.RefreshByData(allRoleTagList);
	}

	private RoleTagDetailItem InitRoleTagItem()
	{
		return new RoleTagDetailItem();
	}

	private void OnCloseCallBack()
	{
		CloseMe();
	}
}
