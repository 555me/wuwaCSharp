using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View.Field;

public class PhantomArenaFieldEffectItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int Name = 0;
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
		if (sequenceName == "Start")
		{
			SetActive(visibility: false);
		}
	}

	public void SetName(string name)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), name);
	}

	public void PlayStart()
	{
		SetActive(visibility: true);
		Sequence.PlaySequencePurely("Start");
	}
}
