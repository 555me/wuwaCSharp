using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlGeneralStar : UiPanelBase
{
	private enum EComponents
	{
		SprStarBag,
		SprStar
	}

	private UiSequencePlayer? SequencePlayer;

	private Action? OnActiveSeqEnd;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		CreateSequencePlayer();
	}

	protected override void OnBeforeDestroy()
	{
		ClearSequencePlayer();
	}

	private void CreateSequencePlayer()
	{
		ClearSequencePlayer();
		UUIItem rootItem = GetRootItem();
		if (rootItem != null)
		{
			SequencePlayer = new UiSequencePlayer(rootItem);
			SequencePlayer.BindOnEndSequenceEvent(OnSequenceEnd);
		}
	}

	private void ClearSequencePlayer()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
		OnActiveSeqEnd = null;
	}

	private void OnSequenceEnd(string seqKey)
	{
		if (seqKey == "Activate")
		{
			OnActiveSeqEnd?.Invoke();
			OnActiveSeqEnd = null;
		}
	}

	public void PlayActiveSeq(Action? onEnd = null)
	{
		if (SequencePlayer == null)
		{
			onEnd?.Invoke();
			return;
		}
		OnActiveSeqEnd = onEnd;
		SequencePlayer.PlaySequence("Activate");
	}

	public void SetUiRelativeLocation(FVector2D val)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIRelativeLocation(new FVector(val.X, val.Y, 0f));
		}
	}

	public void SetStarVisible(bool val)
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(val);
		}
	}
}
