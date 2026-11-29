using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolContinueButtonItem : UiPanelBase
{
	private class EComponents
	{
		public const int PnlNor = 0;

		public const int PnlDone = 1;

		public const int TxtContent = 2;
	}

	private LevelSequencePlayer? SequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(RootItem);
		SequencePlayer.BindSequenceCloseEvent(OnSequenceClose);
	}

	private void OnSequenceClose(string sequenceName)
	{
		if (!(sequenceName != "Close"))
		{
			SetUiActive(visibility: false);
		}
	}

	public void SetDone(bool isDone)
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(!isDone);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(isDone);
		}
		SetTextById(isDone ? "SolarSchoolLetter_Over" : "SolarSchoolLetter_Next");
	}

	public void SetTextById(string textId)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(2), textId);
	}

	public void PlayShow(bool blockClick = false)
	{
		SetUiActive(visibility: true);
		SequencePlayer?.PlayOrReplaySequenceByName("Start", blockClick);
	}

	public void PlayHide(bool blockClick = false)
	{
		SequencePlayer?.PlayOrReplaySequenceByName("Close", blockClick);
	}
}
