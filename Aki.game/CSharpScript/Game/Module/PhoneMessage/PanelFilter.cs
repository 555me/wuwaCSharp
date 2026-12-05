using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhoneMessage;

internal class PanelFilter : GridProxyAbstract<int>
{
	public int? FilterTypeId;

	private GenericLayout<FilterTogItem, int>? BigFilterTogItemLayout;

	private Action<int, bool>? OnFilterTogItemClick;

	private Func<int, bool>? IsFilterSelected;

	public void SetOnFilterTogItemClick(Action<int, bool>? callback)
	{
		OnFilterTogItemClick = callback;
	}

	public void SetIsFilterSelected(Func<int, bool>? callback)
	{
		IsFilterSelected = callback;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIGridLayout)),
			(2, typeof(UUIExtendToggle))
		};
	}

	protected override void OnStart()
	{
		UUIGridLayout gridLayout = GetGridLayout(1);
		BigFilterTogItemLayout = new GenericLayout<FilterTogItem, int>((UUILayoutBase)(object)gridLayout, CreateFilterTogItem);
	}

	public override void Refresh(int filterTypeId, bool isSelected, int gridIndex)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		FilterTypeId = filterTypeId;
		Nullable chatFilterTypeConfig = PhoneMsgConfig.Instance.GetChatFilterTypeConfig(FilterTypeId.Value);
		if (!chatFilterTypeConfig.HasValue)
		{
			return;
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(0);
		ChatFilterType value = chatFilterTypeConfig.Value;
		instance.SetLocalTextNew(text, value.Title ?? "");
		IEnumerable<ChatPartnerFilter> chatPartnerFilterConfigListByFilterType = PhoneMsgConfig.Instance.GetChatPartnerFilterConfigListByFilterType(FilterTypeId.Value);
		List<int> list = new List<int>();
		foreach (ChatPartnerFilter item in chatPartnerFilterConfigListByFilterType)
		{
			ChatPartnerFilter current = item;
			list.Add(current.Id);
		}
		BigFilterTogItemLayout?.RefreshByData(list);
	}

	private FilterTogItem CreateFilterTogItem()
	{
		FilterTogItem filterTogItem = new FilterTogItem();
		filterTogItem.SetOnFilterTogItemClick(OnFilterTogItemClick);
		filterTogItem.SetIsFilterSelected(IsFilterSelected);
		return filterTogItem;
	}

	public override void Clear()
	{
	}
}
