using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.MachineryFactory;

public class MachineryFactoryTouchMoveView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EViewComponent
	{
		PnlMask,
		TxtTitle,
		BtnProceed
	}

	private UUIItem? PnlMask;

	private UUIText? TxtTitle;

	private List<string>? TextKeys = new List<string>();

	private int ClickCount;

	private UUIButtonComponent? BtnProceed;

	private TimerHandle? DelayClickHandle;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnButtonClick));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeShow()
	{
		PnlMask = GetItem(0);
		TxtTitle = GetText(1);
		BtnProceed = GetButton(2);
		bool uIActive = LanguageSystem.Instance.PackageLanguage == "zh-Hans" || LanguageSystem.Instance.PackageLanguage == "zh-Hant";
		UUIItem? pnlMask = PnlMask;
		if (pnlMask != null)
		{
			pnlMask.SetUIActive(uIActive);
		}
		TextKeys = OpenParam as List<string>;
		ClickCount = 0;
		RefreshTitle();
	}

	private void RefreshTitle()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected Obj, but got Unknown
		if (ClickCount < TextKeys.Count)
		{
			string textStringId = TextKeys[ClickCount];
			LguiUtil.Instance.SetLocalTextNew(TxtTitle, textStringId);
			UUIButtonComponent? btnProceed = BtnProceed;
			if (btnProceed != null)
			{
				((UUISelectableComponent)btnProceed).SetSelfInteractive(false);
			}
			DelayClickHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				UUIButtonComponent? btnProceed2 = BtnProceed;
				if (btnProceed2 != null)
				{
					((UUISelectableComponent)btnProceed2).SetSelfInteractive(true);
				}
				DelayClickHandle = null;
			}), 1000f, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			CloseMe();
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (DelayClickHandle != null)
		{
			TimerSystem.Instance.Remove(DelayClickHandle);
			DelayClickHandle = null;
		}
	}

	private void OnButtonClick()
	{
		ClickCount++;
		RefreshTitle();
	}
}
