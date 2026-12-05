using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.FishingQte;

public class FishingQteRingQteSingleItem : UiPanelBase
{
	private class EComponents
	{
		public const int TexBg = 0;

		public const int TexBgFail = 1;

		public const int TexBgSuccess = 2;

		public const int TexPerfect = 3;

		public const int TexPerfect2 = 4;
	}

	private Nullable ProgressParamName = new FName("Progress");

	protected LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
		ProgressParamName = null;
	}

	private List<UUITexture> GetAllTextures()
	{
		return new List<UUITexture>
		{
			GetTexture(0),
			GetTexture(1),
			GetTexture(2),
			GetTexture(3),
			GetTexture(4)
		};
	}

	public void SetRotation(float angle)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		foreach (UUITexture allTexture in GetAllTextures())
		{
			FRotator val = Rotator.Create(0f, angle, 0f).ToUeRotator();
			((UUIItem)allTexture).SetUIRelativeRotation(ref val);
		}
	}

	public void SetType(EFishingAreaType type)
	{
		switch (type)
		{
		case EFishingAreaType.QteArea:
			((UUIItem)GetTexture(0)).SetUIActive(true);
			((UUIItem)GetTexture(3)).SetUIActive(false);
			break;
		case EFishingAreaType.PerfectArea:
			((UUIItem)GetTexture(0)).SetUIActive(false);
			((UUIItem)GetTexture(3)).SetUIActive(true);
			break;
		}
	}

	public void SetFill(float amount)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		foreach (UUITexture allTexture in GetAllTextures())
		{
			allTexture.SetFillAmount(amount);
			((UUIBatchGeometryRenderable)allTexture).SetCustomMaterialScalarParameter(ProgressParamName.Value, amount);
		}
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

	public FishingQteRingQteSingleItem()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
	}
}
