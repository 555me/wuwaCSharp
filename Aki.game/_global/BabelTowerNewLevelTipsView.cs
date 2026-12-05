using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class BabelTowerNewLevelTipsView : UiViewBase
{
	private class EComponentDefine
	{
		public const int TitleText = 0;
	}

	public BabelTowerNewLevelTipsView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		int levelId = (int)OpenParam;
		BabelTowerController.Instance.SaveNewLevelData(levelId);
		UiViewSequence?.AddSequenceFinishEvent("Start", (string _) =>
		{
			UiViewSequence?.PlaySequence("Close");
		});
		UiViewSequence?.AddSequenceFinishEvent("Close", (string _) =>
		{
			CloseMe();
		});
	}
}
