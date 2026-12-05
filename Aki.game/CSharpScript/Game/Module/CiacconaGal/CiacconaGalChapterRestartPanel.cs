using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.CiacconaGal;

public class CiacconaGalChapterRestartPanel : UiPanelBase
{
	private class EComponentDefine
	{
		public const int TextTitle = 0;

		public const int LayoutChoices = 1;

		public const int ItemChoice = 2;
	}

	private GenericLayout<CiacconaGalChapterRestartChoiceItem, ICiacconaGalChapterRestartChoiceParam> Layout;

	private CiacconaGalChapterData ChapterData;

	public CiacconaGalChapterRestartPanel(CiacconaGalChapterData chapterData)
	{
		ChapterData = chapterData;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		Layout = new GenericLayout<CiacconaGalChapterRestartChoiceItem, ICiacconaGalChapterRestartChoiceParam>((UUILayoutBase)(object)GetVerticalLayout(1), GetChoiceGrid);
		CiacconaGalChapterRestartChoiceParam ciacconaGalChapterRestartChoiceParam = new CiacconaGalChapterRestartChoiceParam
		{
			Type = ECiacconaGalChapterRestartChoiceType.FromBeginning,
			Desc = "Xkjsx_Chapter_Start",
			ChapterData = ChapterData
		};
		CiacconaGalChapterRestartChoiceParam ciacconaGalChapterRestartChoiceParam2 = new CiacconaGalChapterRestartChoiceParam
		{
			Type = ECiacconaGalChapterRestartChoiceType.FromBranching,
			Desc = "Xkjsx_Chapter_Begin",
			ChapterData = ChapterData
		};
		int num = 2;
		List<ICiacconaGalChapterRestartChoiceParam> list = new List<ICiacconaGalChapterRestartChoiceParam>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<ICiacconaGalChapterRestartChoiceParam> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = ciacconaGalChapterRestartChoiceParam2;
		num2++;
		span[num2] = ciacconaGalChapterRestartChoiceParam;
		List<ICiacconaGalChapterRestartChoiceParam> data = list;
		Layout.RefreshByData(data);
		string textId = CiacconaGalTextConfig.GetTextId(1002);
		LguiUtil.Instance.SetLocalTextNew(GetText(0), textId);
	}

	private CiacconaGalChapterRestartChoiceItem GetChoiceGrid()
	{
		return new CiacconaGalChapterRestartChoiceItem();
	}
}
