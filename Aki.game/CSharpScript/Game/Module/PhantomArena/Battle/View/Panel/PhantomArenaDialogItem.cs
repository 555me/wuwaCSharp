using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View.Panel;

public class PhantomArenaDialogItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int DialogText = 0;
	}

	protected UiSequencePlayer Sequence;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIText)) };
	}

	protected override void OnStart()
	{
		Sequence = new UiSequencePlayer(RootItem);
		Sequence.BindOnEndSequenceEvent(SequenceEnd);
	}

	protected override void OnDestroy()
	{
		Sequence.Clear();
	}

	private void SequenceEnd(string sequenceName)
	{
		if (sequenceName == "Close")
		{
			SetActive(visibility: false);
		}
	}

	public UUIText GetDialog()
	{
		return GetText(0);
	}

	public void SetDialogActive(bool active)
	{
		if (active)
		{
			SetActive(visibility: true);
			Sequence.StopPrevSequence(needEvent: false, toLastFrame: true);
			Sequence.PlaySequencePurely("Start");
		}
		else
		{
			Sequence.StopPrevSequence(needEvent: false, toLastFrame: true);
			Sequence.PlaySequencePurely("Close");
		}
	}
}
