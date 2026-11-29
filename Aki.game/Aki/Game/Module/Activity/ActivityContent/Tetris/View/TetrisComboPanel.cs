using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris.View;

public class TetrisComboPanel : UiPanelBase
{
	private static class EComponents
	{
		public const int EvaluationBg = 0;

		public const int EvaluationPanel = 1;

		public const int EvaluationIcon = 2;

		public const int GemListLayout = 3;

		public const int GemItem = 4;

		public const int ScoreValuePanel = 5;

		public const int ScoreValueText = 6;

		public const int ComboPanel = 7;

		public const int ComboArtText = 8;

		public const int BoomPanel = 9;

		public const int BoomArtText = 10;

		public const int PnlComBg = 11;
	}

	private GenericLayout<TetrisComboGemGrid, TetrisGemGetData>? GemList;

	private LevelSequencePlayer? ViewSequencePlayer;

	[StaticVariableRuleIgnore]
	public static EComboTextColor CurrentComboColorHex { get; private set; }

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIArtText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIArtText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIArtText));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		GemList = new GenericLayout<TetrisComboGemGrid, TetrisGemGetData>((UUILayoutBase)(object)GetHorizontalLayout(3), CreateGemItem);
		ViewSequencePlayer = new LevelSequencePlayer(RootItem);
		ViewSequencePlayer.BindSequenceCloseEvent(OnSequenceEndEvent);
	}

	protected override void OnBeforeDestroy()
	{
		ViewSequencePlayer?.Clear();
		ViewSequencePlayer = null;
	}

	private TetrisComboGemGrid CreateGemItem()
	{
		return new TetrisComboGemGrid();
	}

	public void Refresh(ComboData data)
	{
		if ((object)data != null && data.GameMode == EGameMode.GemCollection)
		{
			TetrisClearInfo clearInfo = data.ClearInfo;
			if (clearInfo.Lines <= 1 && !clearInfo.IsBombExplosion)
			{
				Dictionary<EGemType, int> collectedGems = clearInfo.CollectedGems;
				if (collectedGems != null && collectedGems.Count == 0)
				{
					SetUiActive(visibility: false);
					AudioSystem.Instance.PostEvent("play_ui_cube_efx_match_level1");
					return;
				}
			}
		}
		SetUiActive(visibility: true);
		UUIItem item = GetItem(11);
		if (item != null)
		{
			item.SetUIActive(data.GameMode != EGameMode.GemCollection || data.ClearInfo.CollectedGems.Count != 0);
		}
		RefreshViewSequence(data);
		RefreshEvaluation(data);
		RefreshColor(data.ClearInfo);
		RefreshScore(data.Score, data.GameMode);
		RefreshCombo(data);
		RefreshBoom(data);
		List<TetrisGemGetData> list = new List<TetrisGemGetData>();
		foreach (KeyValuePair<EGemType, int> collectedGem in data.ClearInfo.CollectedGems)
		{
			list.Add(new TetrisGemGetData
			{
				GemId = (int)collectedGem.Key,
				GetGemCount = collectedGem.Value
			});
		}
		RefreshGemList(list);
	}

	private void RefreshViewSequence(ComboData data)
	{
		if (data.ClearInfo.IsBoardAllCleared)
		{
			PlaySequence("Yellow");
		}
		else if (data.ClearInfo.Lines >= 4)
		{
			PlaySequence("Red");
		}
		else
		{
			PlaySequence("Normal");
		}
	}

	private void RefreshEvaluation(ComboData data)
	{
		UUIItem item = GetItem(1);
		if (item == null)
		{
			return;
		}
		UUITexture texture = GetTexture(2);
		if (texture == null)
		{
			return;
		}
		TetrisClearInfo clearInfo = data.ClearInfo;
		if (!clearInfo.IsBombExplosion && clearInfo.Lines <= 1 && !clearInfo.IsBoardAllCleared)
		{
			item.SetUIActive(false);
			AudioSystem.Instance.PostEvent("play_ui_cube_efx_match_level1");
			return;
		}
		if (data.ClearInfo.IsBombExplosion)
		{
			if (data.ClearInfo.IsBoardAllCleared)
			{
				item.SetUIActive(true);
				SetTextureByPath(EComboTexturePath.Unbelievable.ToEnumString(), texture);
			}
			else
			{
				item.SetUIActive(false);
			}
			AudioSystem.Instance.PostEvent("play_ui_cube_efx_match_level2");
			return;
		}
		item.SetUIActive(true);
		EComboTexturePath value = EComboTexturePath.Good;
		if (data.ClearInfo.IsBoardAllCleared)
		{
			value = EComboTexturePath.Unbelievable;
		}
		else
		{
			int lines = data.ClearInfo.Lines;
			if (lines >= 3)
			{
				if (lines >= 4)
				{
					value = EComboTexturePath.Excellent;
				}
				else
				{
					value = EComboTexturePath.Great;
					AudioSystem.Instance.PostEvent("play_ui_cube_efx_match_level2");
				}
			}
			else if (lines >= 2)
			{
				AudioSystem.Instance.PostEvent("play_ui_cube_efx_match_level2");
			}
		}
		SetTextureByPath(value.ToEnumString(), texture);
	}

	private void RefreshColor(TetrisClearInfo clearInfo)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		EComboTextColor eComboTextColor = EComboTextColor.Good;
		EComboBgTexturePath value = EComboBgTexturePath.Good;
		if (clearInfo.IsBoardAllCleared)
		{
			eComboTextColor = EComboTextColor.Unbelievable;
			value = EComboBgTexturePath.Unbelievable;
		}
		else if (clearInfo.IsBombExplosion)
		{
			eComboTextColor = EComboTextColor.Combo;
			value = EComboBgTexturePath.Combo;
		}
		else if (clearInfo.Lines >= 4)
		{
			eComboTextColor = EComboTextColor.Excellent;
			value = EComboBgTexturePath.Excellent;
		}
		else if (clearInfo.Lines >= 3)
		{
			value = EComboBgTexturePath.Great;
			eComboTextColor = EComboTextColor.Great;
		}
		else if (clearInfo.Lines <= 1)
		{
			eComboTextColor = EComboTextColor.Default;
			value = EComboBgTexturePath.Default;
		}
		CurrentComboColorHex = eComboTextColor;
		FColor color = FColor.FromHex(eComboTextColor.ToEnumString());
		SetTextureByPath(value.ToEnumString(), GetTexture(0));
		UUIArtText? artText = GetArtText(6);
		if (artText != null)
		{
			((UUIItem)artText).SetColor(color);
		}
	}

	private void RefreshScore(int score, EGameMode gameMode)
	{
		UUIItem item = GetItem(5);
		if (item == null)
		{
			return;
		}
		UUIArtText artText = GetArtText(6);
		if (artText != null)
		{
			bool flag = gameMode != EGameMode.GemCollection && score > 0;
			item.SetUIActive(flag);
			if (flag)
			{
				artText.SetText("+" + score);
			}
		}
	}

	private void RefreshCombo(ComboData data)
	{
		UUIItem item = GetItem(7);
		if (item == null)
		{
			return;
		}
		UUIArtText artText = GetArtText(8);
		if (artText != null)
		{
			bool flag = (object)data != null && !data.ClearInfo.IsBombExplosion && data.ComboCount >= 2;
			item.SetUIActive(flag);
			if (flag)
			{
				artText.SetText(data.ComboCount.ToString());
			}
		}
	}

	private void RefreshBoom(ComboData data)
	{
		UUIItem item = GetItem(9);
		if (item == null)
		{
			return;
		}
		UUIArtText artText = GetArtText(10);
		if (artText != null)
		{
			TetrisClearInfo clearInfo = data.ClearInfo;
			bool flag = clearInfo.IsBombExplosion && clearInfo.CumulateBombCount > 0;
			item.SetUIActive(flag);
			if (flag)
			{
				artText.SetText(data.ClearInfo.CumulateBombCount.ToString());
			}
		}
	}

	private void RefreshGemList(List<TetrisGemGetData> gemList)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(3);
		UUIItem val = ((horizontalLayout != null) ? ((ULGUIBehaviour)horizontalLayout).RootUIComp.Get() : null);
		if (val != null)
		{
			if (gemList.Count == 0)
			{
				val.SetUIActive(false);
				return;
			}
			val.SetUIActive(true);
			GetItem(5).SetUIActive(false);
			GemList.RefreshByData(gemList);
		}
	}

	private void PlaySequence(string sequenceName)
	{
		if (ViewSequencePlayer.GetCurrentSequence() == sequenceName)
		{
			ViewSequencePlayer.ReplaySequenceByKey(sequenceName);
			return;
		}
		ViewSequencePlayer.StopPlayingSequence();
		ViewSequencePlayer.PlayLevelSequenceByName(sequenceName);
	}

	private void OnSequenceEndEvent(string sequenceName)
	{
		SetUiActive(visibility: false);
	}
}
