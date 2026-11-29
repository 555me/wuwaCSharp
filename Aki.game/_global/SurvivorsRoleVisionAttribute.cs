using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class SurvivorsRoleVisionAttribute : UiPanelBase
{
	public GenericLayout<SurvivorsAttributeDescItem, ISurvivorsAttributeUiData>? AttributeScroller;

	private readonly UUIItem SourceItem;

	public SurvivorsRoleVisionAttribute(UUIItem uiItem)
	{
		SourceItem = uiItem;
	}

	public void Init()
	{
		CreateThenShowByActor(((UActorComponent)SourceItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIVerticalLayout)),
			(1, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		AttributeScroller = new GenericLayout<SurvivorsAttributeDescItem, ISurvivorsAttributeUiData>((UUILayoutBase)(object)GetVerticalLayout(0), CreateSwitchItem, (AUIBaseActor)((UActorComponent)GetItem(1)).GetOwner());
	}

	private SurvivorsAttributeDescItem CreateSwitchItem()
	{
		return new SurvivorsAttributeDescItem();
	}

	public void Refresh(IReadOnlyList<ISurvivorsAttributeUiData> data, bool playGridAnim = false)
	{
		AttributeScroller.RefreshByData(data, null, playGridAnim);
	}
}
