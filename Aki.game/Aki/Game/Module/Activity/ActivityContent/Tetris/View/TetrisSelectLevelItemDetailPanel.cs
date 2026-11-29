using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.Activity.ActivityContent.Tetris.Activity;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris.View;

public class TetrisSelectLevelItemDetailPanel : UiPanelBase
{
	private TetrisSelectGroupData? LevelData;

	private bool IsOpen;

	private bool IsPrevComplete;

	private int? ChallengeId;

	private LevelSequencePlayer? ViewSequencePlayer;

	private bool IsComplete;

	private int TickId = -1;

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIArtText));
		num2++;
		span[num2] = (8, typeof(UUIArtText));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIText));
		ComponentRegisterInfos = list;
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickedSelectButton)) };
	}

	private void InitTickSystem()
	{
		TickId = TickSystem.Instance.Add((Action<float>)RefreshTimeTick, "TetrisSelectLevelItemDetailPanel", (ETickingGroup)0, true, 0, true).Id;
		if (TickId != -1)
		{
			TickSystem.Instance.Pause(TickId);
		}
	}

	protected override void OnStart()
	{
		InitTickSystem();
		LevelData = OpenParam as TetrisSelectGroupData;
		ViewSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeShow()
	{
		if (TickId != -1)
		{
			TickSystem.Instance.Resume(TickId);
		}
	}

	public void Refresh(TetrisSelectGroupData data)
	{
		LevelData = data;
		ChallengeId = LevelData.ChallengeIds[0];
		IsOpen = ActivityTetrisController.Instance.GetTetrisData().CheckChallengeIsOpen(LevelData.ChallengeIds[0]);
		IsPrevComplete = ActivityTetrisController.Instance.GetTetrisData().CheckPreChallengeComplete(LevelData.ChallengeIds[0]);
		IsComplete = CheckAllChallengesComplete();
		RefreshPanel();
		RefreshRedPoint();
		PlayAnim("Start");
	}

	protected override void OnAfterHide()
	{
		if (TickId != -1)
		{
			TickSystem.Instance.Pause(TickId);
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (TickId != -1)
		{
			TickSystem.Instance.Remove(TickId);
			TickId = -1;
		}
		ViewSequencePlayer?.Clear();
		ViewSequencePlayer = null;
	}

	private void RefreshPanel()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		UUIArtText? artText = GetArtText(7);
		if (artText != null)
		{
			artText.SetText("0");
		}
		UUIArtText? artText2 = GetArtText(8);
		if (artText2 != null)
		{
			artText2.SetText(LevelData.GroupId.ToString());
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(9);
		Tetris levelConfig = ActivityTetrisConfig.Instance.GetLevelConfig(ChallengeId.Value);
		instance.SetLocalTextNew(text, levelConfig.TotalLevelName);
		if (IsComplete)
		{
			RefreshCompletePanel();
		}
		else if (IsOpen && IsPrevComplete)
		{
			RefreshOpenPanel();
		}
		else if (!IsOpen || !IsPrevComplete)
		{
			RefreshLockPanel();
		}
		int? num = ActivityTetrisController.Instance.GetTetrisData()?.GetChallengeRecord(ChallengeId.Value, 0);
		UUIText text2 = GetText(15);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(num.HasValue);
		}
		if (num.HasValue)
		{
			if (num.Value > 0)
			{
				LguiUtil.Instance.SetLocalTextNew(text2, "Tetris2UIText_002", new _003C_003Ez__ReadOnlySingleElementList<object>(num.Value.ToString()));
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(text2, "Tetris2UIText_001");
			}
		}
	}

	private void RefreshCompletePanel()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIItem? item3 = GetItem(3);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
		if (TetrisUtils.IsActivityEggLevel(ActivityTetrisConfig.Instance.GetLevelConfig(ChallengeId.Value)))
		{
			UUIItem? item4 = GetItem(14);
			if (item4 != null)
			{
				item4.SetUIActive(true);
			}
			UUIItem? item5 = GetItem(13);
			if (item5 != null)
			{
				item5.SetUIActive(false);
			}
			UUIArtText? artText = GetArtText(7);
			if (artText != null)
			{
				artText.SetText("");
			}
			UUIArtText? artText2 = GetArtText(8);
			if (artText2 != null)
			{
				artText2.SetText("");
			}
		}
		else
		{
			UUIItem? item6 = GetItem(13);
			if (item6 != null)
			{
				item6.SetUIActive(true);
			}
			UUIItem? item7 = GetItem(14);
			if (item7 != null)
			{
				item7.SetUIActive(false);
			}
		}
		UUIArtText? artText3 = GetArtText(7);
		if (artText3 != null)
		{
			((UUIItem)artText3).SetColor(FColor.FromHex("5c89a0"));
		}
		UUIArtText? artText4 = GetArtText(8);
		if (artText4 != null)
		{
			((UUIItem)artText4).SetColor(FColor.FromHex("7bffad"));
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(10), "Tetristext_03");
	}

	private void RefreshOpenPanel()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		UUIArtText? artText = GetArtText(7);
		if (artText != null)
		{
			((UUIItem)artText).SetColor(FColor.FromHex("9277fc"));
		}
		UUIArtText? artText2 = GetArtText(8);
		if (artText2 != null)
		{
			((UUIItem)artText2).SetColor(FColor.FromHex("ebd4ff"));
		}
		if (TetrisUtils.IsActivityEggLevel(ActivityTetrisConfig.Instance.GetLevelConfig(ChallengeId.Value)))
		{
			UUIItem? item = GetItem(6);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			UUIItem? item2 = GetItem(5);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			UUIArtText? artText3 = GetArtText(7);
			if (artText3 != null)
			{
				artText3.SetText("");
			}
			UUIArtText? artText4 = GetArtText(8);
			if (artText4 != null)
			{
				artText4.SetText("");
			}
		}
		UUIItem? item3 = GetItem(2);
		if (item3 != null)
		{
			item3.SetUIActive(true);
		}
		UUIItem? item4 = GetItem(1);
		if (item4 != null)
		{
			item4.SetUIActive(false);
		}
		UUIItem? item5 = GetItem(3);
		if (item5 != null)
		{
			item5.SetUIActive(false);
		}
		int num = 0;
		foreach (int challengeId in LevelData.ChallengeIds)
		{
			if (ActivityTetrisController.Instance.GetTetrisData().CheckChallengeComplete(challengeId))
			{
				num++;
			}
		}
		string multiTextByKey = TextConfig.Instance.GetMultiTextByKey("Tetristext_04", "Tetristext_04");
		GetText(11).SetText(multiTextByKey + $"({num}/{LevelData.ChallengeIds.Count})", true);
	}

	private void RefreshLockPanel()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		UUIArtText? artText = GetArtText(7);
		if (artText != null)
		{
			((UUIItem)artText).SetColor(FColor.FromHex("4c4c4c"));
		}
		UUIArtText? artText2 = GetArtText(8);
		if (artText2 != null)
		{
			((UUIItem)artText2).SetColor(FColor.FromHex("8f8f8e"));
		}
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIItem? item3 = GetItem(2);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
		if (!IsOpen)
		{
			GetText(4).SetText(ActivityTetrisController.Instance.GetTetrisData().GetUnlockDesc(ChallengeId.Value), true);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "Tetristext_12");
		}
	}

	private bool CheckAllChallengesComplete()
	{
		ActivityTetrisData tetrisData = ActivityTetrisController.Instance.GetTetrisData();
		if (tetrisData == null || LevelData == null)
		{
			return false;
		}
		foreach (int challengeId in LevelData.ChallengeIds)
		{
			if (!tetrisData.CheckChallengeComplete(challengeId))
			{
				return false;
			}
		}
		return true;
	}

	private void RefreshRedPoint()
	{
		ActivityTetrisData tetrisData = ActivityTetrisController.Instance.GetTetrisData();
		if (tetrisData != null)
		{
			bool uIActive = tetrisData.CheckGroupRedPointShow(LevelData.ChallengeIds);
			UUIItem? item = GetItem(12);
			if (item != null)
			{
				item.SetUIActive(uIActive);
			}
		}
	}

	public void PlayAnim(string sequenceName)
	{
		if (ViewSequencePlayer.GetCurrentSequence() == sequenceName)
		{
			ViewSequencePlayer.ReplaySequenceByKey(sequenceName);
			return;
		}
		ViewSequencePlayer.StopPlayingSequence();
		ViewSequencePlayer.PlayLevelSequenceByName(sequenceName);
	}

	public void RefreshTimeTick(float deltaTime)
	{
		if (ActivityTetrisController.Instance.GetTetrisData() != null && !(LevelData == null))
		{
			bool isOpen = IsOpen;
			IsOpen = ActivityTetrisController.Instance.GetTetrisData().CheckChallengeIsOpen(LevelData.ChallengeIds[0]);
			if (isOpen != IsOpen)
			{
				IsPrevComplete = ActivityTetrisController.Instance.GetTetrisData().CheckPreChallengeComplete(LevelData.ChallengeIds[0]);
				IsComplete = CheckAllChallengesComplete();
				RefreshPanel();
				RefreshRedPoint();
			}
			else if (!IsOpen)
			{
				GetText(4).SetText(ActivityTetrisController.Instance.GetTetrisData().GetUnlockDesc(ChallengeId.Value), true);
			}
		}
	}

	private void OnClickedSelectButton()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (!IsOpen)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Encirle_LevelLockTips_Text");
		}
		else if (!IsPrevComplete)
		{
			Tetris levelConfig = ActivityTetrisConfig.Instance.GetLevelConfig(ChallengeId.Value);
			int unlockId = levelConfig.UnlockId;
			if (unlockId != 0)
			{
				levelConfig = ActivityTetrisConfig.Instance.GetLevelConfig(unlockId);
				string levelName = levelConfig.LevelName;
				string multiTextByKey = TextConfig.Instance.GetMultiTextByKey(levelName, levelName);
				ScrollingTipsController.Instance.ShowTipsByTextId("Encirle_DifficultyLockTips_Text", multiTextByKey);
			}
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.TetrisLevelDetailView, LevelData);
		}
	}
}
