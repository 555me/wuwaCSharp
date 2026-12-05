using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.CiacconaGal;

public class CiacconaGalChapterRestartChoiceItem : GridProxyAbstract<ICiacconaGalChapterRestartChoiceParam>
{
	private class EChoiceItemComponentDefine
	{
		public const int BtnSelect = 0;

		public const int SpriteRecommend = 1;

		public const int TextDesc = 2;
	}

	private ICiacconaGalChapterRestartChoiceParam Data;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClick));
		BtnBindInfo = list2;
	}

	public override void Refresh(ICiacconaGalChapterRestartChoiceParam data, bool isSelected, int gridIndex)
	{
		Data = data;
		((UUIItem)GetSprite(1)).SetUIActive(Data.Type == ECiacconaGalChapterRestartChoiceType.FromBranching);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), Data.Desc);
	}

	private void OnClick()
	{
		if (Data.Type == ECiacconaGalChapterRestartChoiceType.FromBranching)
		{
			CiacconaGalController.Instance.OpenGalViewByStepId(Data.ChapterData.BranchingStepId, Data.ChapterData.Id, EUiViewName.CiacconaGalChapterView);
		}
		else
		{
			CiacconaGalController.Instance.OpenGalViewByChapterId(Data.ChapterData.Id, EUiViewName.CiacconaGalChapterView);
		}
	}
}
