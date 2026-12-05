using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine.View;

internal class DollGrabMachineHelpInfoCaptionPanel : UiPanelBase
{
	private UUIItem? BtnHelpInfo;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (5, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (6, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (7, typeof(UUIHorizontalLayout));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnBackButtonClick));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeCreate()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(2);
		object obj;
		if (button == null)
		{
			obj = null;
		}
		else
		{
			AActor owner = ((UActorComponent)button).GetOwner();
			obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
		}
		BtnHelpInfo = (UUIItem?)((obj is UUIItem) ? obj : null);
		UUIItem? btnHelpInfo = BtnHelpInfo;
		if (btnHelpInfo != null)
		{
			btnHelpInfo.SetUIActive(false);
		}
	}

	private void OnBackButtonClick()
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.DollGrabMachineHelpInfoView))
		{
			UiManager.Instance.CloseView(EUiViewName.DollGrabMachineHelpInfoView);
		}
	}
}
