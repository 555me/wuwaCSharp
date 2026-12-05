using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class PhantomEntryItem : GridProxyAbstract<AffixEntry>
{
	private class EPhantomEntryItemCom
	{
		public const int PhantomElementItemLayout = 0;

		public const int PhantomElementItem = 1;

		public const int DescPanel = 2;

		public const int DescText = 3;

		public const int IndexText = 4;
	}

	private AffixEntry AffixEntry;

	private GenericLayout<PhantomElementItem, ElementInfo> PhantomElementItemLayout;

	private LevelSequencePlayer LevelSequencePlayer;

	private bool IsUnlockState;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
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
		PhantomElementItemLayout = new GenericLayout<PhantomElementItem, ElementInfo>((UUILayoutBase)(object)GetVerticalLayout(0), CreateElementItem);
		LevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
	}

	private PhantomElementItem CreateElementItem()
	{
		return new PhantomElementItem();
	}

	public override void Refresh(AffixEntry data, bool isSelected, int gridIndex)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		AffixEntry = data;
		List<ElementInfo> sortElementInfoArrayByCount = AffixEntry.GetSortElementInfoArrayByCount();
		foreach (ElementInfo item in sortElementInfoArrayByCount)
		{
			if (item.ElementId == 9)
			{
				item.Name = "RoguelikeView_16_Text";
				continue;
			}
			Nullable elementConfig = CommonConfig.Instance.GetElementConfig(item.ElementId);
			if (elementConfig.HasValue)
			{
				ElementInfo value = elementConfig.Value;
				item.Name = value.Name;
			}
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(4), "Rogue_Phantom_Info_Index", new _003C_003Ez__ReadOnlySingleElementList<object>(gridIndex + 1));
		PhantomElementItemLayout.RefreshByData(sortElementInfoArrayByCount);
	}

	public void RefreshPreview(Dictionary<int, int>? elementDict = null)
	{
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		bool flag = true;
		foreach (PhantomElementItem layoutItem in PhantomElementItemLayout.GetLayoutItemList())
		{
			if (!layoutItem.RefreshPanel(elementDict))
			{
				flag = false;
			}
		}
		bool flag2 = (AffixEntry.IsUnlock != true) & flag;
		if (flag2)
		{
			PlayComplete();
			IsUnlockState = true;
			EventSystem.Instance.Emit(EEventName.RogueTermUnlock);
		}
		else if (IsUnlockState)
		{
			LevelSequencePlayer.PlayLevelSequenceByName("Disappear");
			IsUnlockState = false;
		}
		GetItem(2).SetUIActive(flag2);
		UUIText text = GetText(3);
		RoguelikeModel instance = RoguelikeModel.Instance;
		if (instance != null && instance.GetDescModel() == EDescModel.SIMPLE)
		{
			LguiUtil.Instance.SetLocalTextNew(text, AffixEntry.GetAffixDesc());
		}
		else
		{
			Nullable val = RoguelikeConfig.Instance?.GetRogueAffixConfig(AffixEntry.Id.Value);
			if (val.HasValue)
			{
				LguiUtil instance2 = LguiUtil.Instance;
				string affixDesc = AffixEntry.GetAffixDesc();
				RogueAffix value = val.Value;
				instance2.SetLocalTextNew(text, affixDesc, value.AffixDescParam());
			}
		}
		bool flag3 = flag2;
		Nullable val2 = ((text != null) ? new Nullable(((UUIItem)text).changeColor) : ((Nullable)null));
		((UUIItem)text).SetChangeColor(flag3, ref val2);
	}

	private void PlayComplete()
	{
		LevelSequencePlayer.PlayLevelSequenceByName("Complete");
	}
}
