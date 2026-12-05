using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class ChargingDeviceHeadState : HeadStateViewBase
{
	private enum EChildType
	{
		TxtProgress,
		BarProgress,
		TexHandle
	}

	private float BarFullWidth;

	private LevelSequencePlayer? LevelSequencePlayer;

	private bool PlayedFullSequence;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer?.PlayLevelSequenceByName("Start");
	}

	protected override string GetResourceId()
	{
		return "UiItem_HpClean";
	}

	protected override void ActiveBattleHeadState(HeadStateData headStateData)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Invalid comparison between Unknown and I4
		base.ActiveBattleHeadState(headStateData);
		UUITexture? texture = GetTexture(1);
		UUIText text = GetText(0);
		float stretchLeft = ((UUIItem)texture).GetStretchLeft();
		float width = ((UUIItem)texture).GetParentAsUIItem().GetWidth();
		BarFullWidth = width - 2f * stretchLeft;
		((UUIItem)texture).SetUIActive(true);
		((UUIItem)text).SetUIActive(true);
		SceneItemProgressControlComponent.TProgressData progressControlData = headStateData.GetProgressControlData();
		if ((int)progressControlData.ProgressCtrlType == 2)
		{
			SetProgress(progressControlData.CurrentValue / progressControlData.MaxValue);
		}
	}

	protected override void BindCallback()
	{
		base.BindCallback();
		HeadStateData.BindOnProgressControlDataChange(OnProgressControlDataChange);
	}

	public void OnProgressControlDataChange(SceneItemProgressControlComponent.TProgressData progressData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)progressData.ProgressCtrlType == 2)
		{
			SetProgress(progressData.CurrentValue / progressData.MaxValue);
		}
	}

	private void SetProgress(float progress)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		GetTexture(1).SetFillAmount(progress);
		float num = MathUtils.Instance.Clamp(progress, 0f, 1f) * BarFullWidth - BarFullWidth / 2f;
		((UUIItem)GetTexture(2)).SetUIRelativeLocation(new FVector(num, 0f, 0f));
		int value = (int)Math.Round(MathUtils.Instance.RangeClamp(progress, 0f, 1f, 0f, 100f));
		GetText(0).SetText($"{value}%", true);
		if (progress >= 1f && !PlayedFullSequence)
		{
			LevelSequencePlayer?.PlayLevelSequenceByName("Full");
			PlayedFullSequence = true;
		}
	}
}
