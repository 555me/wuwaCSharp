using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelPickControl;

public class PickInteractionView : UiViewBase
{
	public enum EPickInteractionViewComponent
	{
		ResetBtn,
		CloseBtn,
		HelpInfoBtn
	}

	private bool IsDoingPostMoveEvent;

	public PickInteractionView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickResetBtn));
		num++;
		span2[num] = (1, new Action(OnClickBackBtn));
		num++;
		span2[num] = (2, new Action(OnClickHelpInfoBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		LevelPickInteractController.Instance.OnClosingView = OnClosingView;
		LevelPickInteractController.Instance.OnViewPiecePostMoveEventStart = OnViewPiecePostMoveEventStart;
		LevelPickInteractController.Instance.OnViewPiecePostMoveEventEnd = OnViewPiecePostMoveEventEnd;
		IsDoingPostMoveEvent = false;
	}

	private void OnClosingView()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(0)).RootUIComp.Get().SetUIActive(false);
		((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(false);
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(false);
	}

	private void OnViewPiecePostMoveEventStart()
	{
		IsDoingPostMoveEvent = true;
	}

	private void OnViewPiecePostMoveEventEnd()
	{
		IsDoingPostMoveEvent = false;
	}

	private void OnClickResetBtn()
	{
		LevelPickInteractController.Instance.ResetPickInteractGame();
	}

	private void OnClickBackBtn()
	{
		OnClosingView();
		LevelPickInteractController.Instance.ExitPickInteractModel();
	}

	private void OnClickHelpInfoBtn()
	{
		if (!IsDoingPostMoveEvent)
		{
			int? intConfig = ConfigCommonParamById.GetIntConfig("PickInteractionViewTutorialId");
			if (intConfig.HasValue)
			{
				HelpController.Instance.OpenHelpById(intConfig.Value);
			}
		}
	}
}
