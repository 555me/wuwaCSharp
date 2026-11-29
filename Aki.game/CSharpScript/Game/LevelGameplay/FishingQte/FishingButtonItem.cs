using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.FishingQte;

public class FishingButtonItem : UiPanelBase
{
	private class EButtonItemDefine
	{
		public const int Button = 0;

		public const int SpriteGoing = 1;

		public const int SpriteStop = 2;

		public const int PanelPause = 3;

		public const int ProgressPause = 4;

		public const int TxtPause = 5;
	}

	private const int FIXED_DIGITS = 1;

	private const string ANIM_BUTTON_PAUSE = "BtnChange";

	private const string ANIM_BUTTON_START = "BtnChangeBack";

	protected LevelSequencePlayer? LevelSequencePlayer;

	private Action? ButtonFunction;

	protected float CurrentCdTime;

	protected float TotalCdTime;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(ButtonClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		GetItem(3).SetUIActive(false);
	}

	public void OnTick(float delta)
	{
		if (!(TotalCdTime <= 0f))
		{
			CurrentCdTime += delta;
			RefreshCdPanel();
			if (CurrentCdTime >= TotalCdTime)
			{
				SetForbiddenEnd();
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		ButtonFunction = null;
	}

	private void ButtonClick()
	{
		ButtonFunction?.Invoke();
	}

	public void SetEnableClick(bool state)
	{
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(state);
		}
	}

	public bool IsButtonEnable()
	{
		return ((ULGUIBehaviour)GetButton(0)).GetEnable();
	}

	public void SetFunction(Action buttonFunction)
	{
		ButtonFunction = buttonFunction;
	}

	public void SetPauseWithoutAnim(bool bPause)
	{
		((UUIItem)GetSprite(1)).SetUIActive(!bPause);
		((UUIItem)GetSprite(2)).SetUIActive(bPause);
	}

	public void SetPause(bool bPause)
	{
		string sequenceName = (bPause ? "BtnChange" : "BtnChangeBack");
		LevelSequencePlayer.StopPlayingSequence();
		LevelSequencePlayer.PlayLevelSequenceByName(sequenceName);
	}

	private void RefreshCdPanel()
	{
		float fillAmount = (TotalCdTime - CurrentCdTime) / TotalCdTime;
		float num = (TotalCdTime - CurrentCdTime) / (float)TimeUtil.Instance.InverseMillisecond;
		GetSprite(4).SetFillAmount(fillAmount);
		GetText(5).SetText(num.ToString("F" + 1) ?? "", true);
	}

	public void SetForbiddenStart(float forbiddenTime)
	{
		if (!(forbiddenTime <= 0f))
		{
			SetEnableClick(state: false);
			CurrentCdTime = 0f;
			TotalCdTime = forbiddenTime;
			RefreshCdPanel();
			GetItem(3).SetUIActive(true);
		}
	}

	private void SetForbiddenEnd()
	{
		SetEnableClick(state: true);
		TotalCdTime = 0f;
		GetItem(3).SetUIActive(false);
	}
}
