using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Game.Module.Activity.ActivityContent.Tetris.Activity;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris.View;

public class TetrisDetailIconPanel : UiPanelBase
{
	private TetrisSelectGroupData? LevelData;

	private int? ChallengeId;

	private bool IsOpen;

	private bool IsPrevComplete;

	private bool IsComplete;

	protected override void OnRegisterComponent()
	{
		int num = 15;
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
		ComponentRegisterInfos = list;
	}

	public void Refresh(TetrisSelectGroupData data)
	{
		LevelData = data;
		ChallengeId = LevelData.ChallengeIds[0];
		IsOpen = ActivityTetrisController.Instance.GetTetrisData().CheckChallengeIsOpen(LevelData.ChallengeIds[0]);
		IsPrevComplete = ActivityTetrisController.Instance.GetTetrisData().CheckPreChallengeComplete(LevelData.ChallengeIds[0]);
		IsComplete = CheckAllChallengesComplete();
		RefreshPanel();
	}

	private void RefreshPanel()
	{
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
	}

	private void RefreshCompletePanel()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		if (TetrisUtils.IsActivityEggLevel(ActivityTetrisConfig.Instance.GetLevelConfig(ChallengeId.Value)))
		{
			UUIItem? item = GetItem(14);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			UUIItem? item2 = GetItem(13);
			if (item2 != null)
			{
				item2.SetUIActive(false);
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
			UUIItem? item3 = GetItem(13);
			if (item3 != null)
			{
				item3.SetUIActive(true);
			}
			UUIItem? item4 = GetItem(14);
			if (item4 != null)
			{
				item4.SetUIActive(false);
			}
		}
		UUIItem? item5 = GetItem(1);
		if (item5 != null)
		{
			item5.SetUIActive(true);
		}
		UUIItem? item6 = GetItem(2);
		if (item6 != null)
		{
			item6.SetUIActive(false);
		}
		UUIItem? item7 = GetItem(3);
		if (item7 != null)
		{
			item7.SetUIActive(false);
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
}
