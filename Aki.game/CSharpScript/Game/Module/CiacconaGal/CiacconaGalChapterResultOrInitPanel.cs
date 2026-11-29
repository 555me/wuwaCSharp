using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.CiacconaGal;

public class CiacconaGalChapterResultOrInitPanel : UiPanelBase
{
	private class EComponentDefine
	{
		public const int TextTitle = 0;

		public const int TextDesc = 1;

		public const int LayoutResults = 2;

		public const int ItemResult = 3;

		public const int BtnConfirm = 4;
	}

	private ButtonAndTextItem? ConfirmBtn;

	private GenericLayout<CiacconaGalChapterSubEndingItem, CiacconaGalSubEndingData>? LayoutResults;

	private CiacconaGalChapterData ChapterData;

	private Action OnConfirm;

	public CiacconaGalChapterResultOrInitPanel(CiacconaGalChapterData chapterData, Action onConfirm)
	{
		ChapterData = chapterData;
		OnConfirm = onConfirm;
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		LayoutResults = new GenericLayout<CiacconaGalChapterSubEndingItem, CiacconaGalSubEndingData>((UUILayoutBase)(object)GetVerticalLayout(2), GetResultItem);
		RefreshCommon();
		RefreshResults();
		RefreshBtn();
		if (ChapterData.IsFinished)
		{
			EventSystem.Instance.Emit(EEventName.OnCiacconaChapterRestart);
		}
		else
		{
			EventSystem.Instance.Emit(EEventName.OnCiacconaChapterFirstStart);
		}
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Add(EEventName.OnCiacconaChapterDataUpdate, (Action)OnChapterDataUpdate);
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Remove(EEventName.OnCiacconaChapterDataUpdate, (Action)OnChapterDataUpdate);
	}

	private void RefreshCommon()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), ChapterData.Title);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), ChapterData.Desc);
	}

	private void RefreshResults()
	{
		((UActorComponent)GetVerticalLayout(2)).SetActive(ChapterData.IsFinished, false);
		if (!ChapterData.IsFinished)
		{
			return;
		}
		List<CiacconaGalSubEndingData> list = new List<CiacconaGalSubEndingData>();
		int[] subEndingIds = ChapterData.SubEndingIds;
		foreach (int id in subEndingIds)
		{
			CiacconaGalSubEndingData subEndingDataById = CiacconaGalModel.Instance.GetSubEndingDataById(id);
			if (subEndingDataById != null)
			{
				list.Add(subEndingDataById);
			}
		}
		LayoutResults.RefreshByData(list);
	}

	private void RefreshBtn()
	{
		ConfirmBtn = new ButtonAndTextItem(GetItem(4));
		if (ChapterData.IsFinished)
		{
			ConfirmBtn.RefreshTextNew("Xkjsx_Chapter_Replay");
		}
		else
		{
			ConfirmBtn.RefreshTextNew("Xkjsx_Chapter_First");
		}
		ConfirmBtn.BindCallback(OnConfirm);
	}

	private CiacconaGalChapterSubEndingItem GetResultItem()
	{
		return new CiacconaGalChapterSubEndingItem();
	}

	private void OnChapterDataUpdate()
	{
		RefreshResults();
	}
}
