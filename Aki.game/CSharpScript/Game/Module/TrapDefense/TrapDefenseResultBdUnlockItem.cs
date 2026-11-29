using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseResultBdUnlockItem : GridProxyAbstract<ITrapDefenseResultUnlockInfo>
{
	internal class EUnlockBd
	{
		public const int Btn = 0;

		public const int SpriteBarGold = 1;

		public const int SpriteBarPurple = 2;

		public const int SpriteBgPurple = 3;

		public const int SpriteBgGold = 4;

		public const int TextureIcon = 5;

		public const int TxtNum = 6;

		public const int ItemFinish = 7;

		public const int UnlockItem = 8;
	}

	protected ITrapDefenseResultUnlockInfo Data;

	protected TrapDefenseBuildingDevelopItemData OrganData;

	protected LevelSequencePlayer LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClicked));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(GetItem(8));
	}

	public override void Refresh(ITrapDefenseResultUnlockInfo data, bool isSelected, int gridIndex)
	{
		Data = data;
		if (data.Type == ETrapDefenseResultUnlockType.Organ || data.Type == ETrapDefenseResultUnlockType.OrganShare)
		{
			return;
		}
		TrapDefenseBdData trapDefenseBdData = TrapDefenseModel.Instance.RougeModeData.BdDataMap[data.Id];
		bool valueOrDefault = data.NeedUnlockBar == true;
		SetTextureByPath(trapDefenseBdData.Config.Icon, GetTexture(5));
		UUIText? text = GetText(6);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(valueOrDefault || data.ForShare == true);
		}
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(data.IsFinish == true);
		}
		UUIItem? item2 = GetItem(8);
		if (item2 != null)
		{
			item2.SetUIActive(data.IsNewUnlock == true);
		}
		Data.IsNewUnlock = null;
		if (!valueOrDefault)
		{
			SetGoldActive(show: false);
			SetPurpleActive(show: false);
			if (trapDefenseBdData != null && data.ForShare == true)
			{
				int currentActiveProgressNum = trapDefenseBdData.GetCurrentActiveProgressNum();
				UUIText? text2 = GetText(6);
				if (text2 != null)
				{
					text2.SetText($"{currentActiveProgressNum}", true);
				}
			}
		}
		else if (trapDefenseBdData != null)
		{
			SetProgress(trapDefenseBdData);
		}
	}

	private void SetProgress(TrapDefenseBdData bdData)
	{
		int currentActiveProgressNum = bdData.GetCurrentActiveProgressNum();
		int sumProgressForStageMode = bdData.GetSumProgressForStageMode();
		ETrapDefenseBdBuffQuality curActiveQualityPool = bdData.GetCurActiveQualityPool();
		float value = ((sumProgressForStageMode == 0) ? 0f : ((float)currentActiveProgressNum / (float)sumProgressForStageMode));
		if (Data.ForShare == true)
		{
			UUIText? text = GetText(6);
			if (text != null)
			{
				text.SetText($"{currentActiveProgressNum}", true);
			}
		}
		else
		{
			UUIText? text2 = GetText(6);
			if (text2 != null)
			{
				text2.SetText($"{currentActiveProgressNum}/{sumProgressForStageMode}", true);
			}
		}
		switch (curActiveQualityPool)
		{
		case ETrapDefenseBdBuffQuality.Gold:
			SetGoldActive(show: true, value);
			break;
		case ETrapDefenseBdBuffQuality.Purple:
			SetPurpleActive(show: true, value, false);
			break;
		default:
			SetPurpleActive(show: true, value, true);
			break;
		}
	}

	private void SetGoldActive(bool show, float? amount = null)
	{
		UUISprite sprite = GetSprite(1);
		UUISprite? sprite2 = GetSprite(4);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(show);
		}
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(show);
		}
		if (amount.HasValue && amount.GetValueOrDefault() != 0f && sprite != null)
		{
			sprite.SetFillAmount(amount.Value);
		}
	}

	private void SetPurpleActive(bool show, float? amount = null, bool? useColor = null)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(2);
		UUISprite? sprite2 = GetSprite(3);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(show);
		}
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(show);
		}
		if (useColor == true && sprite != null)
		{
			bool value = useColor.Value;
			Nullable val = ((UUIItem)sprite).changeColor;
			((UUIItem)sprite).SetChangeColor(value, ref val);
		}
		if (amount.HasValue && amount.GetValueOrDefault() != 0f && sprite != null)
		{
			sprite.SetFillAmount(amount.Value);
		}
	}

	private void OnClicked()
	{
		if (Data.Type != ETrapDefenseResultUnlockType.Organ)
		{
			UiManager.Instance.OpenView(EUiViewName.TrapDefenseBuildingGangsInfoView, Data.Id);
		}
	}

	public void PlayUnlockAnim()
	{
		if (Data.Type == ETrapDefenseResultUnlockType.Bd)
		{
			LevelSequencePlayer.PlayOrReplaySequenceByName("Unlock");
		}
	}
}
