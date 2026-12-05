using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain.SubView;

public class SkipMainQuestWindowView : UiViewBase
{
	private enum EComponents
	{
		TxtPlot,
		TxtContent,
		BtnConfirmA,
		BtnConfirmA2,
		TxtDescription
	}

	private ButtonItem? CancelBtn;

	private ButtonItem? SkipBtn;

	private TSkipMainQuestWindowSkipCallBack? SkipCallBack;

	private int ActivityId;

	public SkipMainQuestWindowView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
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
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		ISkipMainQuestWindowParam skipMainQuestWindowParam = OpenParam as ISkipMainQuestWindowParam;
		ActivityDirectTrainModel instance = ActivityDirectTrainModel.Instance;
		SkipCallBack = skipMainQuestWindowParam?.SkipCallBack;
		ActivityId = skipMainQuestWindowParam?.ActivityId ?? 0;
		CancelBtn = new ButtonItem(((ULGUIBehaviour)GetButton(2)).RootUIComp.Get());
		CancelBtn.SetFunction(OnCancelBtnClick);
		CancelBtn.SetLocalTextNew("ConfirmBox_1_ButtonText_0");
		SkipBtn = new ButtonItem(((ULGUIBehaviour)GetButton(3)).RootUIComp.Get());
		SkipBtn.SetFunction(OnSkipBtnClick);
		SetDescriptionTxtByTextId(instance.GetSkipTipTitleTextId(ActivityId));
		SetPlotTxtByTextId(instance.GetSkipTipContentTextId(ActivityId));
	}

	private void OnCancelBtnClick(int _)
	{
		CloseMe();
	}

	private void OnSkipBtnClick(int _)
	{
		CloseMe();
		SkipCallBack?.Invoke();
	}

	private void SetPlotTxtByTextId(string textId, params string[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), textId, args);
	}

	private void SetDescriptionTxtByTextId(string textId, params string[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(4), textId, args);
	}
}
