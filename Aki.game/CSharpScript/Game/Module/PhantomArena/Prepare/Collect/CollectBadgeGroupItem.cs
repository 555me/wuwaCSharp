using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Collect;

public class CollectBadgeGroupItem : GridProxyAbstract<CollectBadgeGroupData>
{
	private static class EComponents
	{
		public const int TextTypeName = 0;

		public const int LayoutBadge = 1;

		public const int ItemBadge = 2;
	}

	private int GroupId;

	private GenericLayout<CollectBadgeItem, int> LayoutBadge;

	public Action<int, CollectBadgeGroupItem> CallbackClickBadge;

	public Func<int, EToggleState, bool> CallbackCanChange;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIGridLayout)),
			(2, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		LayoutBadge = new GenericLayout<CollectBadgeItem, int>((UUILayoutBase)(object)GetGridLayout(1), CreateBadgeItem);
	}

	private CollectBadgeItem CreateBadgeItem()
	{
		return new CollectBadgeItem
		{
			CallbackClickBadge = OnClickBadge,
			CallbackCanChange = OnCanChange
		};
	}

	public override void Refresh(CollectBadgeGroupData data, bool isSelected, int gridIndex)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		GroupId = data.GroupId;
		PhantomBattleBadgeGroup phantomBattleBadgeGroupById = PhantomArenaConfig.Instance.GetPhantomBattleBadgeGroupById(data.GroupId);
		LguiUtil.Instance.SetLocalTextNew(GetText(0), phantomBattleBadgeGroupById.Name);
		LayoutBadge.RefreshByData(data.BadgeIdList);
	}

	private void OnClickBadge(int badgeId)
	{
		if (CallbackClickBadge != null && GroupId > 0)
		{
			CallbackClickBadge(badgeId, this);
		}
	}

	private bool OnCanChange(int badgeId, EToggleState state)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (CallbackCanChange != null && GroupId > 0)
		{
			return CallbackCanChange(badgeId, state);
		}
		return false;
	}

	public void SetSelect(int badgeId)
	{
		LayoutBadge.DeselectCurrentGridProxy();
		LayoutBadge.SelectGridProxyByKey(badgeId);
	}

	public void SetSelectByIndex(int index)
	{
		LayoutBadge.DeselectCurrentGridProxy();
		LayoutBadge.SelectGridProxy(index);
	}

	public void SetDeselect()
	{
		LayoutBadge.DeselectCurrentGridProxy();
	}

	public override void OnSelected(bool fireEvent)
	{
	}

	public override void OnDeselected(bool fireEvent)
	{
	}

	public override object GetKey(CollectBadgeGroupData data, int displayIndex)
	{
		return GroupId;
	}
}
