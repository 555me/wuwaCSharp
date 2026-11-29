using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class MediumItemGridDevelopRewardComponent : MediumItemGridComponent
{
	private class EChildType
	{
		public const int LevelLayout = 0;

		public const int LevelLayoutItem = 1;
	}

	private GenericLayoutNew<DevelopRewardItem>? Layout;

	private int DevelopRewardLevel;

	private int UnlockLevel;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUILayoutBase));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override string GetResourceId()
	{
		return "UiItem_ItemVisionMap";
	}

	protected override void OnActivate()
	{
		Layout = new GenericLayoutNew<DevelopRewardItem>(GetLayoutBase(0), InitItem, GetItem(1));
	}

	protected override void OnDeactivate()
	{
		Layout?.ClearChildren();
		Layout = null;
	}

	private ILayoutItem<DevelopRewardItem> InitItem(object data, UUIItem uiItem, int index)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		DevelopRewardItem developRewardItem = new DevelopRewardItem();
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(developRewardItem.CreateByActorAsync(((UActorComponent)uiItem).GetOwner()), (Action)(() =>
		{
			developRewardItem.SetIsUnlock(index < UnlockLevel);
			developRewardItem.SetUiActive(visibility: true);
		})));
		return new LayoutItem<DevelopRewardItem>
		{
			Key = index,
			Value = developRewardItem
		};
	}

	protected override void OnRefresh(object? data)
	{
		if (!(data is DevelopRewardInfo { IsUnlock: var isUnlock } developRewardInfo))
		{
			SetActive(visibility: false);
			return;
		}
		if (isUnlock != true)
		{
			SetActive(visibility: false);
			return;
		}
		DevelopRewardLevel = developRewardInfo.DevelopRewardLevel;
		UnlockLevel = developRewardInfo.UnlockLevel;
		Layout?.RebuildLayoutByDataNew<object>(null, DevelopRewardLevel);
		SetActive(visibility: true);
	}
}
