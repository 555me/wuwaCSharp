using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Battle;

public class FlagChallengeAnimItem : UiPanelBase
{
	private enum EAnimItemComponentType
	{
		ArrowTexture,
		BgSprite,
		DescText
	}

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer?.BindSequenceCloseEvent(OnSequenceEnd);
	}

	private void OnSequenceEnd(string sequenceName)
	{
		SetUiActive(visibility: false);
	}

	public void Clear()
	{
		LevelSequencePlayer?.Clear();
	}

	public void PlayStartShowAnim()
	{
		LevelSequencePlayer?.StopCurrentSequence(needEvent: false, toLastFrame: true);
		LevelSequencePlayer?.PlaySequencePurely("Start");
		SetUiActive(visibility: true);
		SetArrowVisible(visible: false);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "Morale_32_title_41");
	}

	public void PlayEndShowAnim()
	{
		LevelSequencePlayer?.StopCurrentSequence(needEvent: false, toLastFrame: true);
		LevelSequencePlayer?.PlaySequencePurely("StartR");
		SetArrowVisible(visible: false);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "Morale_32_title_42");
	}

	public void PlayLevelUpAnim()
	{
		LevelSequencePlayer?.StopCurrentSequence(needEvent: false, toLastFrame: true);
		LevelSequencePlayer?.PlayLevelSequenceByName("Start");
		SetArrowVisible(visible: true);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "Morale_32_title_40");
	}

	public void SetText(string text)
	{
		UUIText? text2 = GetText(2);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	private void SetArrowVisible(bool visible)
	{
		UUITexture? texture = GetTexture(0);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(visible);
		}
	}
}
