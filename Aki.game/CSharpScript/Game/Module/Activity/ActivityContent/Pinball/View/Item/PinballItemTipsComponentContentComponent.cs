using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Item;

public class PinballItemTipsComponentContentComponent : UiPanelBase
{
	private enum EItemTipsComponentContent
	{
		Title,
		TexQuality,
		TexItemIcon256,
		NiagaraQuality,
		PanelContent,
		TxtDebug,
		TextureItemIcon732,
		QualityItem
	}

	public TipsMaterialComponent? SubComponent;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUINiagara));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		((UUIItem)GetTexture(1)).SetUIActive(false);
		SubComponent = new TipsMaterialComponent(GetItem(4));
	}

	public void Refresh(ItemTipsData data)
	{
		RefreshBase(data);
		SubComponent.Refresh((TipsMaterialData)data);
		SetActive(visibility: true);
	}

	private void RefreshBase(ItemTipsData data)
	{
		RefreshBaseName(data);
		RefreshBaseQuality(data);
		RefreshBaseIcon(data);
		SetDebugText(data.ConfigId);
	}

	private void RefreshBaseName(ItemTipsData data)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(0);
		if (data.IsQualityByType)
		{
			((UUIItem)text).SetUIActive(false);
			return;
		}
		QualityInfo value = CSharpScript.Game.Module.Item.ItemConfig.Instance.GetQualityConfig(data.QualityId).Value;
		FColor color = FColor.FromHex(value.TypeADropColor);
		((UUIItem)GetText(0)).SetColor(color);
		LguiUtil.Instance.SetLocalTextNew(text, data.Title);
	}

	private void RefreshBaseQuality(ItemTipsData data)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(7);
		if (data.IsQualityByType)
		{
			item.SetUIActive(false);
			return;
		}
		QualityInfo value = InventoryConfig.Instance.GetItemQualityConfig(data.QualityId).Value;
		FColor color = FColor.FromHex(value.TypeAItemTipsEffectColor);
		item.SetColor(color);
		item.SetUIActive(true);
	}

	private void RefreshBaseIcon(ItemTipsData data)
	{
		((UUIItem)GetTexture(2)).SetUIActive(false);
		((UUIItem)GetTexture(6)).SetUIActive(false);
		UUITexture texture = GetTexture(2);
		if (data.IsShowIconBig())
		{
			texture = GetTexture(6);
		}
		if (data.IsIconByType)
		{
			((UUIItem)texture).SetUIActive(false);
			return;
		}
		((UUIItem)texture).SetUIActive(true);
		SetItemIcon(texture, data.ConfigId);
	}

	private void SetDebugText(int debugId)
	{
		UUIText text = GetText(5);
		if (!GlobalData.IsPlayInEditor)
		{
			((UUIItem)text).SetUIActive(false);
			return;
		}
		LguiUtil.Instance.SetLocalText(text, "CommonTipsDebugItemId", new _003C_003Ez__ReadOnlySingleElementList<object>(debugId));
		((UUIItem)text).SetUIActive(true);
	}
}
