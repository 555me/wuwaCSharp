using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class MapRoguePanelLv : UiPanelBase
{
	private int Lv;

	protected LevelSequencePlayer? LevelSequencePlayerInstance;

	public Func<bool>? CheckCanOpenMenu;

	private const string LEVEL_CHANGE_SEQ_EVENT = "LevelChange";

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIArtText)),
			(1, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnMenuBtnClick)) };
	}

	protected override void OnStart()
	{
		LevelSequencePlayerInstance = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Add<string>(EEventName.OnActivitySequenceEmitEvent, OnActivitySequenceEmitEvent);
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
	}

	private void OnActivitySequenceEmitEvent(string name)
	{
		if (name == "LevelChange")
		{
			RefreshLv();
		}
	}

	private void RefreshLv()
	{
		GetArtText(0).SetText((Lv >= 10) ? Lv.ToString() : $"0{Lv}");
	}

	public void SetLv(int lv, bool needAnim = false)
	{
		if (Lv == lv)
		{
			return;
		}
		Lv = lv;
		if (needAnim)
		{
			string text = "LevelUp";
			if (LevelSequencePlayerInstance.GetCurrentSequence() == text)
			{
				LevelSequencePlayerInstance.ReplaySequenceByKey(text);
			}
			else
			{
				LevelSequencePlayerInstance.PlayLevelSequenceByName(text);
			}
		}
		else
		{
			RefreshLv();
		}
	}

	public void SetButtonActive(bool bActive)
	{
		((UUISelectableComponent)GetButton(1)).SetSelfInteractive(bActive);
	}

	private void OnMenuBtnClick()
	{
		if (CheckCanOpenMenu == null || CheckCanOpenMenu())
		{
			MapRogueController.Instance.OpenRogueMenuView();
		}
	}
}
