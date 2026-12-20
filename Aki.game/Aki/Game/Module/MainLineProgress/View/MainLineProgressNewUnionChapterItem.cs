using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.MainLineProgress.View;

public class MainLineProgressNewUnionChapterItem : UiPanelBase
{
	private enum EComponents
	{
		BtnItem,
		TxtTitle,
		ArtTxtFinished,
		ArtTxtTotal,
		ItemRedDot,
		PnlNor,
		PnlFinish
	}

	private const string FinishedColor = "#fff6c2";

	private const string TotalColor = "#ffffff";

	private int ChapterId;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIArtText));
		num2++;
		span[num2] = (3, typeof(UUIArtText));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickChapter));
		BtnBindInfo = list2;
	}

	public void Refresh(MainLineProgressChapterItemData data)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		ChapterId = data.ChapterId;
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(!data.IsCompleted);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(data.IsCompleted);
		}
		UUISprite? sprite = GetSprite(4);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(MainLineProgressModel.Instance.HasChapterRedDot(data.ChapterId));
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.Title);
		UUIArtText? artText = GetArtText(2);
		if (artText != null)
		{
			artText.SetText(data.Finished);
		}
		UUIArtText? artText2 = GetArtText(2);
		if (artText2 != null)
		{
			((UUIItem)artText2).SetColor(FColor.FromHex("#fff6c2"));
		}
		UUIArtText? artText3 = GetArtText(3);
		if (artText3 != null)
		{
			artText3.SetText("/" + data.Total);
		}
		UUIArtText? artText4 = GetArtText(3);
		if (artText4 != null)
		{
			((UUIItem)artText4).SetColor(FColor.FromHex("#ffffff"));
		}
	}

	private void OnClickChapter()
	{
		MainLineProgressController.Instance.LogReportChapterEnter(ChapterId);
		MainLineProgressController.Instance.OpenChapterView(ChapterId);
	}
}
