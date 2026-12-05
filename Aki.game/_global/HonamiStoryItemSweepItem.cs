using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HonamiStoryItemSweepItem : UiPanelBase
{
	private enum ESweepComponent
	{
		SweepInTexture,
		SweepTipsTexture,
		ActivateTexture
	}

	private LevelSequencePlayer? LevelSequencePlayer;

	private Action<string>? SeqEndCb;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture))
		};
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent(OnSeqEnd);
	}

	private void OnSeqEnd(string seqName)
	{
		SeqEndCb?.Invoke(seqName);
		SetSweepTextureActive(isActive: false);
	}

	public void BindSeqEndCb(Action<string> cb)
	{
		SeqEndCb = cb;
	}

	public void SetData(HonamiStoryItemDataBase? data, EHonamiStoryBackpackType backpackType)
	{
		if (data != null)
		{
			HonamiStoryModel instance = HonamiStoryModel.Instance;
			bool isCross = data.GetIsCross();
			int baseGridWidth = data.GetBaseGridWidth(isCross);
			int baseGridHeight = data.GetBaseGridHeight(isCross);
			int num = 0;
			int num2 = 0;
			if (backpackType != EHonamiStoryBackpackType.Player)
			{
				EHonamiStoryBackpack backpackId = HonamiStoryDefine.Instance.HonamiBackpackTypeMap[backpackType];
				HonamiStoryBackpackData backPackData = instance.GetBackPackData((int)backpackId);
				num = backPackData.GetCellWidth() * baseGridWidth + (baseGridWidth - 1) * backPackData.GetCellHorizontalInterval();
				num2 = backPackData.GetCellHeight() * baseGridHeight + (baseGridHeight - 1) * backPackData.GetCellVerticalInterval();
			}
			else
			{
				HonamiStoryPlayerBackpackData playerBackpackData = instance.GetPlayerBackpackData();
				num = playerBackpackData.GetCellWidth() * baseGridWidth + (baseGridWidth - 1) * playerBackpackData.GetCellHorizontalInterval();
				num2 = playerBackpackData.GetCellHeight() * baseGridHeight + (baseGridHeight - 1) * playerBackpackData.GetCellVerticalInterval();
			}
			UUIItem? rootItem = RootItem;
			if (rootItem != null)
			{
				rootItem.SetWidth((float)num);
			}
			UUIItem? rootItem2 = RootItem;
			if (rootItem2 != null)
			{
				rootItem2.SetHeight((float)num2);
			}
		}
	}

	public void PlaySequenceByNamePurely(string sequenceName)
	{
		SetSweepTextureActive(isActive: true);
		LevelSequencePlayer?.PlaySequencePurely(sequenceName);
	}

	public void ClearSequence()
	{
		LevelSequencePlayer?.StopCurrentSequence(needEvent: false, toLastFrame: true);
		SetSweepTextureActive(isActive: false);
		SetActivateTextureActive(isActive: false);
	}

	private void SetSweepTextureActive(bool isActive)
	{
		UUITexture? texture = GetTexture(0);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(isActive);
		}
		UUITexture? texture2 = GetTexture(1);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(isActive);
		}
	}

	private void SetActivateTextureActive(bool isActive)
	{
		UUITexture? texture = GetTexture(2);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(isActive);
		}
	}

	protected override void OnBeforeShow()
	{
		SetSweepTextureActive(isActive: false);
	}

	protected override void OnBeforeHide()
	{
		SetSweepTextureActive(isActive: false);
	}
}
