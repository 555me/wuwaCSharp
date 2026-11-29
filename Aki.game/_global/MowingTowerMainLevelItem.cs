using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class MowingTowerMainLevelItem : GridProxyAbstract<MowingTowerLevelDetailInfo>
{
	private static class EComponent
	{
		public const int Button = 0;

		public const int BgItem = 1;

		public const int NormalTexture = 2;

		public const int LockTexture = 3;

		public const int SingleItem = 4;

		public const int DoubleItem = 5;

		public const int LevelText = 6;

		public const int ScoreItem = 7;

		public const int ScoreText = 8;

		public const int NoneScoreItem = 9;

		public const int LockScoreItem = 10;

		public const int LockScoreText = 11;
	}

	private MowingTowerLevelDetailInfo? CurrentData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUITexture)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickButton)) };
	}

	public override void Refresh(MowingTowerLevelDetailInfo data, bool isSelected, int gridIndex)
	{
		CurrentData = data;
		RefreshLockState(data);
		RefreshScore(data);
		RefreshUnlockTime(data);
		RefreshTexture(data);
		RefreshLevelDesc(data);
	}

	private void RefreshTexture(MowingTowerLevelDetailInfo data)
	{
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		bool unLockState = data.GetUnLockState();
		UUITexture texture = GetTexture(2);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(unLockState);
		}
		SetTextureByPath(data.GetNormalTexturePath(), texture);
		UUITexture texture2 = GetTexture(3);
		((UUIItem)texture2).SetUIActive(!unLockState);
		SetTextureByPath(data.GetLockTexturePath(), texture2);
		bool isInfinite = data.GetIsInfinite();
		if ((data.GetId() % 2 == 0) | isInfinite)
		{
			UUIItem? item = GetItem(4);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUIItem? item2 = GetItem(5);
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
		}
		else
		{
			UUIItem? item3 = GetItem(4);
			if (item3 != null)
			{
				item3.SetUIActive(true);
			}
			UUIItem? item4 = GetItem(5);
			if (item4 != null)
			{
				item4.SetUIActive(false);
			}
		}
		if (!unLockState)
		{
			UUIItem? item5 = GetItem(1);
			if (item5 != null)
			{
				item5.SetColor(MowingTowerColors.bgLockMowingTowerColor.Value);
			}
			UUIText? text = GetText(6);
			if (text != null)
			{
				((UUIItem)text).SetColor(MowingTowerColors.lockMowingTowerColor.Value);
			}
			UUIItem? item6 = GetItem(5);
			if (item6 != null)
			{
				item6.SetColor(MowingTowerColors.lockMowingTowerColor.Value);
			}
			UUIItem? item7 = GetItem(4);
			if (item7 != null)
			{
				item7.SetColor(MowingTowerColors.lockMowingTowerColor.Value);
			}
		}
		else if (isInfinite)
		{
			UUIItem? item8 = GetItem(1);
			if (item8 != null)
			{
				item8.SetColor(MowingTowerColors.bgInfiniteMowingTowerColor.Value);
			}
			UUIText? text2 = GetText(6);
			if (text2 != null)
			{
				((UUIItem)text2).SetColor(MowingTowerColors.infiniteMowingTowerColor.Value);
			}
			UUIItem? item9 = GetItem(4);
			if (item9 != null)
			{
				item9.SetColor(MowingTowerColors.infiniteMowingTowerColor.Value);
			}
			UUIItem? item10 = GetItem(5);
			if (item10 != null)
			{
				item10.SetColor(MowingTowerColors.infiniteMowingTowerColor.Value);
			}
		}
		else
		{
			UUIItem? item11 = GetItem(1);
			if (item11 != null)
			{
				item11.SetColor(MowingTowerColors.bgNormalMowingTowerColor.Value);
			}
			UUIText? text3 = GetText(6);
			if (text3 != null)
			{
				((UUIItem)text3).SetColor(MowingTowerColors.normalMowingTowerColor.Value);
			}
			UUIItem? item12 = GetItem(4);
			if (item12 != null)
			{
				item12.SetColor(MowingTowerColors.normalMowingTowerColor.Value);
			}
			UUIItem? item13 = GetItem(5);
			if (item13 != null)
			{
				item13.SetColor(MowingTowerColors.normalMowingTowerColor.Value);
			}
		}
	}

	private void RefreshLockState(MowingTowerLevelDetailInfo data)
	{
		bool unLockState = data.GetUnLockState();
		GetItem(10).SetUIActive(!unLockState);
		GetItem(7).SetUIActive(unLockState);
	}

	private void RefreshScore(MowingTowerLevelDetailInfo data)
	{
		if (data.GetUnLockState())
		{
			int score = data.GetScore();
			bool flag = score > 0;
			UUIText? text = GetText(8);
			((UUIItem)text).SetUIActive(flag);
			text.SetText(score.ToString(), true);
			GetItem(9).SetUIActive(!flag);
			GetItem(7).SetUIActive(flag);
		}
	}

	private void RefreshUnlockTime(MowingTowerLevelDetailInfo data)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (!data.GetUnLockState())
		{
			if (TimeUtil.Instance.GetServerTime() < data.GetUnLockTime())
			{
				GetText(11).SetText(data.GetUnlockTimeText(), true);
				return;
			}
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(11);
			MowTowerLevelsRe value = data.GetConfig().Value;
			instance.SetLocalTextNew(text, "MowingTowerUnlockCondition", new _003C_003Ez__ReadOnlySingleElementList<object>(value.PassScore));
		}
	}

	private void RefreshLevelDesc(MowingTowerLevelDetailInfo data)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(6), data.GetLevelDesc());
	}

	private void OnClickButton()
	{
		if (CurrentData == null || !CurrentData.GetUnLockState())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("BossRushLevelLock");
			return;
		}
		MowingTowerModel.Instance.CurrentSelectLevelDetailData = CurrentData;
		MowingTowerModel.Instance.CurrentTeamInfo = CurrentData.ConvertToTeamInfo();
		EventSystem.Instance.Emit(EEventName.ChangeMowingTowerMainView, 1);
	}

	public bool GetCurrentIsFinish()
	{
		if (CurrentData == null)
		{
			return false;
		}
		return CurrentData.GetScore() > 0;
	}
}
