using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.ComboTimeline.View;

public class ComboTimelineFastForwardTipsPanel : UiPanelBase
{
	private enum EComponentDefine
	{
		Text
	}

	private UiBehaviorLevelSequence? TipsSequence;

	private bool TipsVisible;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeCreateImplement()
	{
		TipsSequence = new UiBehaviorLevelSequence(this);
		AddUiBehavior(TipsSequence);
		TipsSequence.AddSequenceFinishEvent("Close", OnCloseSequenceFinished);
	}

	protected override void OnStart()
	{
		GetText(0).SetRichText(true);
	}

	public void SetTargetText(string targetText)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "RoleTeaching_SpeedJump", new _003C_003Ez__ReadOnlySingleElementList<object>(targetText));
	}

	public void SetVisible(bool visible)
	{
		if (TipsVisible != visible)
		{
			TipsVisible = visible;
			if (visible)
			{
				TipsSequence.StopSequenceByKey("Close");
				SetUiActive(visibility: true);
				TipsSequence.PlaySequence("Start");
			}
			else
			{
				TipsSequence.PlaySequence("Close");
			}
		}
	}

	private void OnCloseSequenceFinished(string _)
	{
		if (!TipsVisible)
		{
			SetUiActive(visibility: false);
		}
	}
}
