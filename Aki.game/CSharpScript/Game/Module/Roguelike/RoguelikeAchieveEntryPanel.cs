using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeAchieveEntryPanel : UiPanelBase
{
	private class EComponents
	{
		public const int EntryNameText = 0;

		public const int StartBattleButton = 1;
	}

	private ButtonItem? StartButton;

	private RoguelikeAchieveViewModel? Vm;

	private RogueArchiveInfoData? CurrentArchiveInfoData;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		StartButton = new ButtonItem(GetItem(1));
		StartButton.SetFunction(OnBtnStartInstanceClick);
	}

	protected override void OnBeforeDestroy()
	{
		StartButton = null;
		Vm = null;
		CurrentArchiveInfoData = null;
	}

	public void SetViewModel(RoguelikeAchieveViewModel vm)
	{
		Vm = vm;
	}

	public void Refresh(RogueArchiveInfoData? archiveInfoData, bool isTempRecord)
	{
		CurrentArchiveInfoData = archiveInfoData;
		RoguelikeAchieveViewModel? vm = Vm;
		bool flag = vm != null && vm.IsUseArchiveMode && archiveInfoData != null && !isTempRecord;
		SetUiActive(flag);
		if (flag)
		{
			RefreshEntryName();
		}
	}

	private void OnBtnStartInstanceClick(int _)
	{
		if (CurrentArchiveInfoData != null && Vm != null)
		{
			RoguelikeController.Instance.RoguelikeBossChallengeStartRequest(Vm.InstId, CurrentArchiveInfoData.SlotId);
		}
	}

	private void RefreshEntryName()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "Rogue_Record_Name", new _003C_003Ez__ReadOnlySingleElementList<object>(CurrentArchiveInfoData.ShowIndex.ToString().PadLeft(2, '0')));
	}
}
