using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PreDownloadButtonItemB : UiPanelBase
{
	private enum EComponentTypeB
	{
		RedDot,
		GreenDot
	}

	public PreDownloadButtonItemB(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public void BindRedDot()
	{
		UUIItem item = GetItem(0);
		RedDotController.Instance.BindRedDot(ERedDotName.PreDownload, item);
		UUIItem item2 = GetItem(1);
		RedDotController.Instance.BindRedDot(ERedDotName.PreDownloadComplete, item2);
	}

	public void UnBindRedDot()
	{
		UUIItem item = GetItem(0);
		RedDotController.Instance.UnBindGivenUi(ERedDotName.PreDownload, item);
		UUIItem item2 = GetItem(1);
		RedDotController.Instance.UnBindGivenUi(ERedDotName.PreDownloadComplete, item2);
	}
}
