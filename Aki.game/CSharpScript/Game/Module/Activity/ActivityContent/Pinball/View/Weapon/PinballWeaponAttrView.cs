using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Weapon;

public class PinballWeaponAttrView : UiPanelBase
{
	private enum EComponent
	{
		ScrollView,
		PropLayout,
		PropLayoutItem,
		TextMainEntry,
		TextSubEntry
	}

	protected GenericLayout<PinballWeaponPropItemView, int> PropLayout;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		PropLayout = new GenericLayout<PinballWeaponPropItemView, int>((UUILayoutBase)(object)GetVerticalLayout(1), CreatePropItem);
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	private PinballWeaponPropItemView CreatePropItem()
	{
		return new PinballWeaponPropItemView();
	}

	public void Refresh(PinballWeaponData data)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		PropLayout?.RefreshByData(data.PropList);
		Nullable pinballWeaponMainEntryConfigById = PinballConfig.Instance.GetPinballWeaponMainEntryConfigById(data.MainEntryId);
		if (!pinballWeaponMainEntryConfigById.HasValue)
		{
			Log.Instance.Error((ELogModule)332, (ELogAuthor)88, "武器主词条配置不存在", new ReadOnlySpan<(string, object)>(("Id", (object)data.MainEntryId)));
			return;
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(3);
		PinballWeaponMainEntry value = pinballWeaponMainEntryConfigById.Value;
		string properDesc = value.ProperDesc;
		value = pinballWeaponMainEntryConfigById.Value;
		instance.TrySetLocalTextNew(text, properDesc, value.ProperVal());
		Nullable pinballWeaponSubEntryConfigById = PinballConfig.Instance.GetPinballWeaponSubEntryConfigById(data.SubEntryId);
		if (!pinballWeaponSubEntryConfigById.HasValue)
		{
			Log.Instance.Error((ELogModule)332, (ELogAuthor)88, "武器副词条配置不存在", new ReadOnlySpan<(string, object)>(("Id", (object)data.SubEntryId)));
			return;
		}
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(4);
		PinballWeaponSubEntry value2 = pinballWeaponSubEntryConfigById.Value;
		string properDesc2 = value2.ProperDesc;
		value2 = pinballWeaponSubEntryConfigById.Value;
		instance2.TrySetLocalTextNew(text2, properDesc2, value2.ProperVal());
	}
}
