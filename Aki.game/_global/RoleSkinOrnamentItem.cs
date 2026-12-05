using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RoleSkinOrnamentItem : GridProxyAbstract<RoleSkinData>
{
	private enum EComponentType
	{
		UnlockItem,
		EquipSprite,
		LockItem,
		RoleTexture,
		RoleLockTexture,
		NameText,
		OrnamentLayout,
		OrnamentItem,
		BgSprite
	}

	private RoleSkinData Data;

	private List<IRoleOrnamentGridData> ItemDataList;

	private GenericLayout<RoleOrnamentGridItem, IRoleOrnamentGridData> OrnamentLayout;

	private Action<int, int>? ClickOrnamentCallback;

	private Func<int>? GetPreviewSkinIdFunc;

	private Func<int>? GetPreviewOrnamentIdFunc;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIMultiTemplateLayout));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Add<int>(EEventName.OrnamentRedDotRefresh, OnOrnamentRedDotRefresh);
		UUIMultiTemplateLayout? multiTemplateLayout = GetMultiTemplateLayout(6);
		Func<RoleOrnamentGridItem> gridProxyCreateFunction = CreateOrnamentItem;
		AActor owner = ((UActorComponent)GetItem(7)).GetOwner();
		OrnamentLayout = new GenericLayout<RoleOrnamentGridItem, IRoleOrnamentGridData>((UUILayoutBase)(object)multiTemplateLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove<int>(EEventName.OrnamentRedDotRefresh, OnOrnamentRedDotRefresh);
	}

	public override void Refresh(RoleSkinData data, bool isSelected, int gridIndex)
	{
		Data = data;
		UpdateItemDataList();
		RefreshView();
		RefreshLayout();
	}

	private void UpdateItemDataList()
	{
		int itemId = Data.GetItemId();
		List<int> skinAllOrnaments = RoleOrnamentModel.Instance.GetSkinAllOrnaments(itemId, true);
		List<IRoleOrnamentGridData> list = new List<IRoleOrnamentGridData>();
		for (int i = 0; i < skinAllOrnaments.Count; i++)
		{
			int ornamentId = skinAllOrnaments[i];
			list.Add(new RoleOrnamentGridData
			{
				SkinId = itemId,
				OrnamentId = ornamentId
			});
		}
		ItemDataList = list;
	}

	public void RefreshView()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		RoleSkinData data = Data;
		bool flag = !data.IsLocked();
		bool flag2 = data.IsWear();
		GetItem(0).SetUIActive(flag);
		((UUIItem)GetSprite(1)).SetUIActive(flag2);
		GetItem(2).SetUIActive(!flag);
		RoleSkin roleSkinConfig = data.GetRoleSkinConfig();
		SetRoleIcon(roleSkinConfig.RoleHeadIconCircle, GetTexture(3), data.GetRoleId());
		((UUIItem)GetTexture(4)).SetUIActive(!flag2);
		UUIText text = GetText(5);
		text.ShowTextNew(data.GetTitleName());
		bool flag3 = flag2;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag3, ref val);
		float alpha = (flag ? 1f : 0.4f);
		((UUIItem)text).SetAlpha(alpha);
		string resourceId = (flag2 ? "SP_IconAccessoriesSkinTitleBgHightLight" : "SP_IconAccessoriesSkinTitleBgNor");
		SetSpriteByPath(UiResourceConfig.Instance.GetResourcePath(resourceId), GetSprite(8), setSize: false);
	}

	public void RefreshLayout()
	{
		OrnamentLayout.RefreshByData(ItemDataList, RefreshGridSelected);
	}

	public void RefreshGridSelected()
	{
		if (GetPreviewSkinIdFunc?.Invoke() != Data.GetItemId())
		{
			OrnamentLayout.DeselectCurrentGridProxy();
			return;
		}
		int? num = GetPreviewOrnamentIdFunc?.Invoke();
		int gridIndex = -1;
		if (num.HasValue)
		{
			for (int i = 0; i < ItemDataList.Count; i++)
			{
				if (ItemDataList[i].OrnamentId == num.Value)
				{
					gridIndex = i;
					break;
				}
			}
		}
		OrnamentLayout.SelectGridProxy(gridIndex, fireEvent: true);
	}

	public void RefreshOrnamentItems()
	{
		OrnamentLayout.RefreshWithoutDataSync();
	}

	public void SetClickOrnamentCallback(Action<int, int> callback)
	{
		ClickOrnamentCallback = callback;
	}

	public void SetGetPreviewSkinIdFunc(Func<int> func)
	{
		GetPreviewSkinIdFunc = func;
	}

	public void SetGetPreviewOrnamentIdFunc(Func<int> func)
	{
		GetPreviewOrnamentIdFunc = func;
	}

	private RoleOrnamentGridItem CreateOrnamentItem()
	{
		RoleOrnamentGridItem roleOrnamentGridItem = new RoleOrnamentGridItem();
		roleOrnamentGridItem.BindOnExtendToggleStateChanged(OnOrnamentItemClick);
		roleOrnamentGridItem.BindOnCanExecuteChange(OrnamentItemCanExecuteChange);
		return roleOrnamentGridItem;
	}

	private void OnOrnamentItemClick(MediumItemGridExtendCallback parameters)
	{
		if (parameters.Data is IRoleOrnamentGridData roleOrnamentGridData)
		{
			ClickOrnamentCallback?.Invoke(Data.GetItemId(), roleOrnamentGridData.OrnamentId);
		}
	}

	private bool OrnamentItemCanExecuteChange(object? parameters, bool _, EToggleState __)
	{
		if (!(parameters is IRoleOrnamentGridData roleOrnamentGridData))
		{
			return true;
		}
		if (GetPreviewSkinIdFunc?.Invoke() == roleOrnamentGridData.SkinId)
		{
			return GetPreviewOrnamentIdFunc?.Invoke() != roleOrnamentGridData.OrnamentId;
		}
		return true;
	}

	private void OnOrnamentRedDotRefresh(int ornamentId)
	{
		OrnamentLayout.GetLayoutItemByKey(ornamentId)?.RefreshRedDotVisible();
	}
}
