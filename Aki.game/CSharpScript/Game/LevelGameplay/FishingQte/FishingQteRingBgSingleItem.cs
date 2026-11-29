using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.FishingQte;

public class FishingQteRingBgSingleItem : UiPanelBase
{
	private class EComponents
	{
		public const int TexBg = 0;

		public const int TexBgRed = 1;

		public const int PanelLine1 = 2;

		public const int PanelLine2 = 3;
	}

	protected int StartIndex;

	protected int EndIndex;

	protected bool IsWholeRing;

	protected LevelSequencePlayer? LevelSequencePlayer;

	public FishingQteRingBgSingleItem(int StartIndex, int EndIndex, bool IsWholeRing)
	{
		this.StartIndex = StartIndex;
		this.EndIndex = EndIndex;
		this.IsWholeRing = IsWholeRing;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		Init();
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
	}

	private void Init()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		UUITexture? texture = GetTexture(0);
		UUITexture texture2 = GetTexture(1);
		int num = Math.Max(StartIndex - 1, 0) * 10;
		FRotator val = Rotator.Create(0f, (float)(-num), 0f).ToUeRotator();
		((UUIItem)texture).SetUIRelativeRotation(ref val);
		((UUIItem)texture2).SetUIRelativeRotation(ref val);
		float fillAmount = (float)FishingQteDefine.calculateCellSize(StartIndex, EndIndex) / 36f;
		texture.SetFillAmount(fillAmount);
		texture2.SetFillAmount(fillAmount);
		UUIItem item = GetItem(2);
		UUIItem item2 = GetItem(3);
		if (IsWholeRing)
		{
			item.SetUIActive(false);
			item2.SetUIActive(false);
			return;
		}
		FRotator val2 = Rotator.Create(0f, (float)(-num) + 0.5f, 0f).ToUeRotator();
		item.SetUIRelativeRotation(ref val2);
		item.SetUIActive(true);
		item.SetAsLastHierarchy();
		int num2 = EndIndex * 10;
		val2 = Rotator.Create(0f, (float)(-num2) - 0.5f, 0f).ToUeRotator();
		item2.SetUIRelativeRotation(ref val2);
		item2.SetUIActive(true);
		item2.SetAsLastHierarchy();
	}

	public void PlayAnim(string sequenceName)
	{
		if (LevelSequencePlayer.GetCurrentSequence() == sequenceName)
		{
			LevelSequencePlayer.ReplaySequenceByKey(sequenceName);
			return;
		}
		LevelSequencePlayer.StopPlayingSequence();
		LevelSequencePlayer.PlayLevelSequenceByName(sequenceName);
	}
}
