using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RecommendQuestTipsSubPanel : UiPanelBase
{
	private enum EComponents
	{
		TxtTips,
		BtnTips
	}

	private TRecommendQuestTipsBtnCallBack? QuestTipsBtnCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickTipsBtn));
		BtnBindInfo = list2;
	}

	public void SetTipsTxtByTextId(string textId, params string[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), textId, args);
	}

	public void SetTipsTxt(string text)
	{
		GetText(0).SetText(text, true);
	}

	public void BindClickBtnTipsCallBack(TRecommendQuestTipsBtnCallBack callBack)
	{
		QuestTipsBtnCallBack = callBack;
	}

	private void OnClickTipsBtn()
	{
		QuestTipsBtnCallBack?.Invoke();
	}

	public void SetBtnActive(bool active)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(1);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(active);
			}
		}
	}
}
