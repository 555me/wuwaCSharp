using System;
using System.Collections.Generic;
using UnrealEngine;

public class PhantomGridRowTitleItem : SyncGridProxyAbstract<int>
{
	public Action? ClickRecommendBtnCb;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, (Action)(() =>
		{
			ClickRecommendBtnCb?.Invoke();
		})) };
	}

	public override void Refresh(int data)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		string text = "";
		bool uIActive = false;
		switch ((EGridTitleType)data)
		{
		case EGridTitleType.Recommend:
		case EGridTitleType.RecommendEmpty:
			uIActive = true;
			text = "PhantomDisplay_RecommendingTitle";
			break;
		case EGridTitleType.Else:
			text = "PhantomDisplay_ElseTitle";
			break;
		default:
			text = "";
			break;
		}
		bool selfInteractive = data != 2;
		UUIText text2 = GetText(0);
		LguiUtil.Instance.SetLocalTextNew(text2, text);
		UUIButtonComponent? button = GetButton(1);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(uIActive);
		}
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(selfInteractive);
		}
	}
}
