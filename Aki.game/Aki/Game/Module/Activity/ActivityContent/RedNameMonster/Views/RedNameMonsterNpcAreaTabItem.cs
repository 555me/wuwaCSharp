using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.RedNameMonster.Views;

public class RedNameMonsterNpcAreaTabItem : UiPanelBase
{
	private enum EComponents
	{
		TogSelf,
		TxtArea,
		PnlChecked,
		PnlRecomended
	}

	private int AreaId;

	private Action<bool>? OnToggle;

	public RedNameMonsterNpcAreaTabItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickTogSelf));
		BtnBindInfo = list2;
	}

	public void DataInit(int areaId, Action<bool>? onToggle = null)
	{
		AreaId = areaId;
		OnToggle = onToggle;
		RefreshView();
	}

	private void RefreshView()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		Nullable redNameAreaConfig = RedNameMonsterConfig.Instance.GetRedNameAreaConfig(AreaId);
		if (redNameAreaConfig.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			RedNameArea value = redNameAreaConfig.Value;
			instance.SetLocalTextNew(text, value.TxtName);
			bool flag = RedNameMonsterUtil.IsAreaAllChecked(AreaId);
			bool uIActive = !flag && AreaId == RedNameMonsterUtil.GetRecommendedAreaId();
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetUIActive(flag);
			}
			UUIItem? item2 = GetItem(3);
			if (item2 != null)
			{
				item2.SetUIActive(uIActive);
			}
		}
	}

	public void SetExpanded(bool expand)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(expand ? 1 : 0), false, false, false);
		}
	}

	private void OnClickTogSelf(EToggleState state)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		OnToggle?.Invoke((int)state == 1);
	}
}
