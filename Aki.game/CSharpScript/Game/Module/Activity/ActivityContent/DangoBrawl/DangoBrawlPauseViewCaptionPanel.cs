using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

internal class DangoBrawlPauseViewCaptionPanel : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (3, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		index = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(index);
		CollectionsMarshal.SetCount(list2, index);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnBackButtonClick));
		BtnBindInfo = list2;
	}

	private void OnBackButtonClick()
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.DangoBrawlPauseView))
		{
			UiManager.Instance.CloseView(EUiViewName.DangoBrawlPauseView);
			DangoBrawlModel.Instance.ApplyPlayRate();
		}
	}
}
