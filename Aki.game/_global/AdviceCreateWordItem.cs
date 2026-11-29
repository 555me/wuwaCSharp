using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Advice;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AdviceCreateWordItem : UiPanelBase
{
	private static class EComponents
	{
		public const int TextTemplate = 0;

		public const int WordItem = 1;

		public const int HideItem = 2;
	}

	private int Index;

	private readonly List<UUIText> TextArray = new List<UUIText>();

	private AdviceCreateWordBtnItem? ConjunctionBtnItem;

	private AdviceCreateWordBtnItem? MiddleBtnItem;

	public AdviceCreateWordItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		CreateTextItems();
		CreateConjunctionItem();
		CreateMiddleItemItem();
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIText? text = GetText(0);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
	}

	private void CreateTextItems()
	{
		for (int i = 0; i < 2; i++)
		{
			UUIItem val = LguiUtil.Instance.CopyItem((UUIItem)(object)GetText(0), (USceneComponent?)(object)RootItem);
			UUIText val2 = (UUIText)(object)((val is UUIText) ? val : null);
			if (val2 != null)
			{
				TextArray.Add(val2);
			}
		}
	}

	private void CreateConjunctionItem()
	{
		UUIItem item = GetItem(1);
		if (item != null)
		{
			AdviceCreateWordBtnItem conjunctionBtnItem = new AdviceCreateWordBtnItem(LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)RootItem));
			ConjunctionBtnItem = conjunctionBtnItem;
			ConjunctionBtnItem.SetType(EActiveCreateWordType.Conjunction);
		}
	}

	private void CreateMiddleItemItem()
	{
		UUIItem item = GetItem(1);
		if (item != null)
		{
			AdviceCreateWordBtnItem middleBtnItem = new AdviceCreateWordBtnItem(LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)RootItem));
			MiddleBtnItem = middleBtnItem;
			MiddleBtnItem.SetType(EActiveCreateWordType.NormalWord);
		}
	}

	public void SetIndex(int index)
	{
		Index = index;
		ConjunctionBtnItem?.SetIndex(index);
		MiddleBtnItem?.SetIndex(index);
	}

	public void RefreshView()
	{
		ResetView();
		RefreshWord();
	}

	private void ResetView()
	{
		UUIItem item = GetItem(2);
		foreach (UUIText item2 in TextArray)
		{
			((UUIItem)item2).SetUIActive(false);
			((UUIItem)item2).SetUIParent(item, false);
		}
		if (ConjunctionBtnItem != null)
		{
			ConjunctionBtnItem.GetRootItem().SetUIParent(item, false);
			ConjunctionBtnItem.GetRootItem().SetUIActive(false);
		}
		if (MiddleBtnItem != null)
		{
			MiddleBtnItem.GetRootItem().SetUIParent(item, false);
			MiddleBtnItem.GetRootItem().SetUIActive(false);
		}
	}

	private void RefreshWord()
	{
		AdviceModel.Instance.CurrentSentenceWordMap.TryGetValue(Index, out var value);
		if (value <= 0)
		{
			return;
		}
		if (Index > 0 && ConjunctionBtnItem != null)
		{
			ConjunctionBtnItem.GetRootItem().SetUIParent(RootItem, false);
			ConjunctionBtnItem.GetRootItem().SetUIActive(true);
			ConjunctionBtnItem.RefreshView();
		}
		string adviceSentenceText = AdviceConfig.Instance.GetAdviceSentenceText(value);
		if (adviceSentenceText == null)
		{
			return;
		}
		string[] array = adviceSentenceText.Split(new string[1] { "{}" }, StringSplitOptions.None);
		for (int i = 0; i < array.Length; i++)
		{
			TextArray[i].SetText(array[i], true);
			((UUIItem)TextArray[i]).SetUIParent(RootItem, false);
			if (i + 1 < array.Length && MiddleBtnItem != null)
			{
				MiddleBtnItem.GetRootItem().SetUIParent(RootItem, false);
				MiddleBtnItem.GetRootItem().SetUIActive(true);
				MiddleBtnItem.RefreshView();
			}
			((UUIItem)TextArray[i]).SetUIActive(true);
		}
	}
}
