using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Game.Module.MechaSystem.Data;
using CSharpScript.Game.Module.AutoAttach;
using UnrealEngine;

namespace Aki.Game.Module.MechaSystem.View.Item;

public class MechaLevelAttachItem : AutoAttachItem<MechaLevelAttachData>
{
	private static class EComponents
	{
		public const int TogLevel = 0;

		public const int ArtTextLevel = 1;

		public const int PnlInProgress = 2;

		public const int PnlFinish = 3;

		public const int PnlCurrentLevel = 4;
	}

	public delegate void Delegate_OnClickAttachItem(MechaLevelAttachItem item);

	public delegate void Delegate_OnSelectAttachItem(MechaLevelAttachItem item);

	public delegate bool Delegate_CanClickAttachItem(MechaLevelAttachData data);

	public delegate bool Delegate_IsSelectAnimEnable();

	public Delegate_OnClickAttachItem? OnClickAttachItem;

	public Delegate_OnSelectAttachItem? OnSelectAttachItem;

	public Delegate_CanClickAttachItem? CanClickAttachItem;

	public Delegate_IsSelectAnimEnable? IsSelectAnimEnable;

	private const string LevelTextColorSelected = "F9F6F1";

	private const string LevelTextColorFinished = "A4906F";

	private const string LevelTextColorUnfinished = "E1DACE";

	private MechaLevelAttachData? Data;

	private LevelSequencePlayer SequencePlayer;

	private bool CurrentSelectStateInternal;

	private UUIExtendToggle TogLevel => GetExtendToggle(0);

	private UUIArtText ArtTextLevel => GetArtText(1);

	private UUIItem PnlInProgress => GetItem(2);

	private UUIItem PnlFinish => GetItem(3);

	private UUIItem PnlCurrentLevel => GetItem(4);

	private bool CurrentSelectState
	{
		get
		{
			return CurrentSelectStateInternal;
		}
		set
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			CurrentSelectStateInternal = value;
			if (Data != null)
			{
				int level = Data.MechaData.GetLevel();
				int maxLevel = Data.MechaData.GetMaxLevel();
				bool flag = level == maxLevel;
				bool flag2 = Data.Level < level;
				bool flag3 = flag | flag2;
				_003F val = ArtTextLevel;
				string text;
				if (value)
				{
					text = "F9F6F1";
				}
				else
				{
					text = (flag3 ? "A4906F" : "E1DACE");
				}
				((UUIItem)val).SetColor(FColor.FromHex(text));
			}
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIArtText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		OnClickAttachItem?.Invoke(this);
	}

	private bool CanExecuteChange()
	{
		if (Data != null)
		{
			if (CanClickAttachItem != null)
			{
				return CanClickAttachItem(Data);
			}
			return true;
		}
		return false;
	}

	protected override void OnStart()
	{
		TogLevel.CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
	}

	protected override void OnBeforeDestroy()
	{
		if (SequencePlayer != null)
		{
			SequencePlayer.Clear();
			SequencePlayer = null;
		}
	}

	protected override void OnRefreshItem(MechaLevelAttachData? data)
	{
		if (data != null)
		{
			Data = data;
			TryInitLevelSequencePlayer();
			int level = Data.MechaData.GetLevel();
			int maxLevel = Data.MechaData.GetMaxLevel();
			bool flag = level == maxLevel;
			bool uIActive = data.Level == level;
			bool flag2 = data.Level < level;
			bool flag3 = flag | flag2;
			ArtTextLevel.SetText(data.Level.ToString());
			PnlInProgress.SetUIActive(!flag3);
			PnlFinish.SetUIActive(flag3);
			PnlCurrentLevel.SetUIActive(uIActive);
		}
	}

	public override void OnSelect()
	{
		Delegate_IsSelectAnimEnable? isSelectAnimEnable = IsSelectAnimEnable;
		if (isSelectAnimEnable == null || isSelectAnimEnable())
		{
			TogLevel.SetToggleStateForce((EToggleState)1, false, false, false);
			SequencePlayer.StopCurrentSequence();
			SequencePlayer.PlaySequencePurely("Select");
		}
		CurrentSelectState = true;
		OnSelectAttachItem?.Invoke(this);
	}

	public void PlaySelectTween()
	{
		TogLevel.SetToggleStateForce((EToggleState)1, false, false, false);
		SequencePlayer.StopCurrentSequence();
		SequencePlayer.PlaySequencePurely("Select");
	}

	protected override void OnUnSelect()
	{
		if (CurrentSelectState)
		{
			SequencePlayer.StopCurrentSequence();
			SequencePlayer.PlaySequencePurely("Unselect");
		}
		TogLevel.SetToggleStateForce((EToggleState)0, false, false, false);
		CurrentSelectState = false;
	}

	protected override void OnMoveItem()
	{
		if (CurrentSelectState)
		{
			SequencePlayer.StopCurrentSequence();
			SequencePlayer.PlaySequencePurely("Unselect");
		}
		TogLevel.SetToggleStateForce((EToggleState)0, false, false, false);
		CurrentSelectState = false;
	}

	private void TryInitLevelSequencePlayer()
	{
		if (SequencePlayer == null)
		{
			SequencePlayer = new LevelSequencePlayer(RootItem);
			SequencePlayer.StopCurrentSequence();
			SequencePlayer.PlaySequencePurely("Unselect", blockClick: true);
		}
	}

	public int GetLevel()
	{
		return Data?.Level ?? 0;
	}

	public MechaLevelAttachItem()
		: base((AActor?)null)
	{
	}
}
