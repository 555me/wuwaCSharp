using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.FishingQte;

public class FishingQtePauseView : UiViewBase
{
	private class EComponents
	{
		public const int ButtonExit = 0;

		public const int ButtonCabin = 1;

		public const int ButtonResume = 2;
	}

	public FishingQtePauseView(UiViewInfo info)
		: base(info)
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
		span2[num] = (0, new Action(OnButtonExitClicked));
		num++;
		span2[num] = (1, new Action(OnButtonCabinClicked));
		num++;
		span2[num] = (2, new Action(OnButtonResumeClicked));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
	}

	private void OnButtonExitClicked()
	{
		FishingController.Instance.ShowConfirmBoxAndRequestFishingExit((bool success) =>
		{
			if (success)
			{
				CloseMe();
			}
		});
	}

	private void OnButtonCabinClicked()
	{
		FishingController.Instance.OpenDockyardWareHouseView(inGameplayFlow: true);
		CloseMe();
	}

	private void OnButtonResumeClicked()
	{
		CloseMe();
	}
}
