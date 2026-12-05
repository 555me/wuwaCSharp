using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Sheriff.View.Item;

public class SheriffMainConclusionPanel : UiTabViewBase
{
	private static class EDefine
	{
		public const int SvMulti = 0;

		public const int PanelClue = 1;

		public const int BtnSkyEyeConfirm = 2;

		public const int BtnSkyEyeConfirmWhile = 3;
	}

	protected SheriffMainProxy? Proxy;

	private GenericScrollViewNew<SheriffMainConclusionInfo, int>? InfoScrollView;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickBtnSkyEyeConfirm));
		num++;
		span2[num] = (3, new Action(OnClickBtnSkyEyeConfirmWhile));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Proxy = ExtraParams as SheriffMainProxy;
		UUIButtonComponent? button = GetButton(2);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		}
		InfoScrollView = new GenericScrollViewNew<SheriffMainConclusionInfo, int>(GetScrollViewWithScrollbar(0), CreateInfoItem);
		List<int> questionList = Proxy.GetQuestionList();
		InfoScrollView.RefreshByData(questionList, null, playGridAnim: true);
	}

	protected override void OnBeforeShow()
	{
		UiViewSequence?.PlayOrReplaySequenceByName("Start");
	}

	private SheriffMainConclusionInfo CreateInfoItem()
	{
		return new SheriffMainConclusionInfo(Proxy);
	}

	private void OnClickBtnSkyEyeConfirm()
	{
		Proxy.RestartGameplay();
	}

	private void OnClickBtnSkyEyeConfirmWhile()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtension.Then<bool>(Proxy.RequestConfirm(), (Action<bool>)((bool value) =>
		{
			if (value)
			{
				Proxy.CloseGameplay();
			}
		}));
	}
}
