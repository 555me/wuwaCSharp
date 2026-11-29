using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class QuestHintView : UiViewBase
{
	private class EQuestHintChildCom
	{
		public const int QuestDesc = 0;

		public const int QuestHintType = 1;

		public const int ButtonHint = 2;

		public const int ButtonDesc = 3;
	}

	public QuestHintView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UiViewSequence.AddSequenceFinishEvent("PopUp", FinishSequenceEvent);
	}

	private void FinishSequenceEvent(string _)
	{
		OnPopUpEnd();
	}

	protected override void OnAfterShow()
	{
		InitComponent();
		UiViewSequence.PlaySequence("PopUp");
	}

	private void OnPopUpEnd()
	{
		UiManager.Instance.CloseView(EUiViewName.QuestHintView);
	}

	private void InitComponent()
	{
		ToggleButton(inEnable: false);
		RootItem.SetAnchorOffsetX(0f);
	}

	private void ToggleButton(bool inEnable)
	{
		((UUIItem)GetText(3)).SetUIActive(inEnable);
		((UUIItem)GetSprite(2)).SetUIActive(inEnable);
	}
}
