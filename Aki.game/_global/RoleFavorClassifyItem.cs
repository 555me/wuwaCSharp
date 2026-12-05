using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RoleFavorClassifyItem : GridProxyAbstract<RoleFavorClassifyDataBase>
{
	private enum ERoleFavorClassifyItemDefine
	{
		ContentVerticalLayout,
		TitleText
	}

	private RoleFavorClassifyDataBase? ClassifyData;

	public GenericLayout<RoleFavorContentItem, RoleFavorContentDataBase>? ContentGenericLayout;

	private readonly List<RoleFavorContentItem> ContentItemList = new List<RoleFavorContentItem>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIVerticalLayout)),
			(1, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		ContentGenericLayout = new GenericLayout<RoleFavorContentItem, RoleFavorContentDataBase>((UUILayoutBase)(object)GetVerticalLayout(0), CreateContentItem);
	}

	protected override void OnBeforeDestroy()
	{
		ClassifyData = null;
	}

	public override void Refresh(RoleFavorClassifyDataBase data, bool isSelected, int gridIndex)
	{
		ClassifyData = data;
		GridIndex = gridIndex;
		DisplayIndex = gridIndex;
		UUIText text = GetText(1);
		LguiUtil.Instance.SetLocalText(text, ClassifyData.TitleTableId);
		List<RoleFavorContentDataBase> contentDataList = ClassifyData.GetContentDataList();
		ContentGenericLayout?.RefreshByData(contentDataList);
	}

	public IReadOnlyList<RoleFavorContentItem> GetContentItemList()
	{
		return ContentItemList;
	}

	private RoleFavorContentItem CreateContentItem()
	{
		RoleFavorContentItem roleFavorContentItem = new RoleFavorContentItem();
		ContentItemList.Add(roleFavorContentItem);
		return roleFavorContentItem;
	}
}
