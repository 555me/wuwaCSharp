using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;

public class MotorFightLevelItem : GridProxyAbstract<MotorFightLevelData>
{
	private class EComponent
	{
		public const int BtnRoot = 0;

		public const int TextureHold = 1;

		public const int TextureMask = 2;

		public const int TextureLight = 3;

		public const int TextureBg = 4;

		public const int TextureLevel = 5;

		public const int TextureTitle = 6;

		public const int ArtText = 7;

		public const int SpriteEndLess = 8;

		public const int ItemLockPanel = 9;

		public const int ItemNewPanel = 10;

		public const int ItemFinishPanel = 11;

		public const int TextureLineCenter = 12;

		public const int TextureLineDown = 13;

		public const int TextureLineUp = 14;

		public const int TextUnlock = 15;

		public const int ItemBestScorePanel = 16;

		public const int TextBestScore = 17;

		public const int ItemNavigation = 18;
	}

	public const string MOTOR_FIGHT_LOCK_LEVEL_TEXTURE_PATH = "/Game/Aki/UI/UIResources/UiActivity/Image/Activity31/MotorcycleBattle/Level/T_MotorcycleLevelLock.T_MotorcycleLevelLock";

	private MotorFightLevelData? LevelData;

	private TimerHandle? TimerHandle;

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 19;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUIArtText));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUITexture));
		num2++;
		span[num2] = (14, typeof(UUITexture));
		num2++;
		span[num2] = (13, typeof(UUITexture));
		num2++;
		span[num2] = (15, typeof(UUIText));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIText));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnButtonClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	public override void Refresh(MotorFightLevelData data, bool isSelected, int gridIndex)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		LevelData = data;
		EMotorFightLevelType id = (data.IsUnLock ? data.Type : EMotorFightLevelType.Lock);
		Nullable motorFightLevelType = MotorFightConfig.Instance.GetMotorFightLevelType((int)id);
		MotorFightLevelType value = motorFightLevelType.Value;
		SetTextureByPath(value.Hold, GetTexture(1));
		value = motorFightLevelType.Value;
		SetTextureByPath(value.Mask, GetTexture(2));
		value = motorFightLevelType.Value;
		SetTextureByPath(value.Light, GetTexture(3));
		value = motorFightLevelType.Value;
		SetTextureByPath(value.Bg, GetTexture(4));
		value = motorFightLevelType.Value;
		SetTextureByPath(value.Title, GetTexture(6));
		string path = (data.IsUnLock ? data.LevelTexture : "/Game/Aki/UI/UIResources/UiActivity/Image/Activity31/MotorcycleBattle/Level/T_MotorcycleLevelLock.T_MotorcycleLevelLock");
		SetTextureByPath(path, GetTexture(5));
		bool flag = data.Type == EMotorFightLevelType.Endless;
		UUIArtText? artText = GetArtText(7);
		if (artText != null)
		{
			((UUIItem)artText).SetUIActive(!flag);
		}
		UUIArtText? artText2 = GetArtText(7);
		if (artText2 != null)
		{
			artText2.SetText(data.Number);
		}
		UUISprite? sprite = GetSprite(8);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(flag);
		}
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(!data.IsUnLock);
		}
		UUIItem? item2 = GetItem(10);
		if (item2 != null)
		{
			item2.SetUIActive(data.HasLevelRedDot);
		}
		UUIItem? item3 = GetItem(11);
		if (item3 != null)
		{
			item3.SetUIActive(!flag && data.IsFinished);
		}
		UUITexture? texture = GetTexture(12);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
		UUITexture? texture2 = GetTexture(14);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(false);
		}
		UUITexture? texture3 = GetTexture(13);
		if (texture3 != null)
		{
			((UUIItem)texture3).SetUIActive(false);
		}
		UUIItem? item4 = GetItem(16);
		if (item4 != null)
		{
			item4.SetUIActive(flag && data.IsUnLock);
		}
		PlaySequence();
		LguiUtil.Instance.SetLocalTextNew(GetText(17), "MotorFightGame_LevelBestScore", new _003C_003Ez__ReadOnlySingleElementList<object>(data.BestScore));
		RefreshUnlockText();
		if (data.PreMotorFightLevelData != null)
		{
			int offset = data.Row - data.PreMotorFightLevelData.Row;
			int index = GetIndex(offset);
			UUITexture? texture4 = GetTexture(index);
			if (texture4 != null)
			{
				((UUIItem)texture4).SetUIActive(true);
			}
		}
		if (LevelData != null && !LevelData.IsUnLock)
		{
			AddTimer();
		}
		else
		{
			RemoveTimer();
		}
	}

	private void RefreshUnlockText()
	{
		if (LevelData.IsUnLock)
		{
			return;
		}
		if (!LevelData.IsReachUnlockTime())
		{
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew("MotorFightGame_LevelCondition_02", (string)null);
			string remainTimeText = ActivityModel.Instance.GetRemainTimeText(LevelData.UnlockTime, localTextNew);
			UUIText? text = GetText(15);
			if (text != null)
			{
				text.SetText(remainTimeText, true);
			}
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(15), "MotorFightGame_LevelCondition_01");
		}
	}

	private int GetIndex(int offset)
	{
		return offset switch
		{
			0 => 12, 
			-1 => 13, 
			_ => 14, 
		};
	}

	private void PlaySequence()
	{
		if (LevelData.HasLevelRedDot || LevelData.IsFinished)
		{
			string sequenceName = (LevelData.HasLevelRedDot ? "NewLevel" : "Complete");
			LevelSequencePlayer?.PlayLevelSequenceByName(sequenceName);
		}
	}

	private void UpdateUnlock()
	{
		if (LevelData != null && LevelData.IsUnLock)
		{
			Refresh(LevelData, isSelected: false, 0);
		}
	}

	private void AddTimer()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		RemoveTimer();
		TimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
		{
			RefreshUnlockText();
			UpdateUnlock();
		}), (float)TimeUtil.Instance.InverseMillisecond, 1f, (Stat)null, (string)null, true);
	}

	private void RemoveTimer()
	{
		if (TimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (LevelSequencePlayer != null)
		{
			LevelSequencePlayer.Clear();
			LevelSequencePlayer = null;
		}
	}

	private void OnButtonClick()
	{
		if (!LevelData.IsUnLock)
		{
			if (!LevelData.IsReachUnlockTime())
			{
				string localTextNew = ConfigMultiTextLang.GetLocalTextNew("MotorFightGame_LevelCondition_02", (string)null);
				string remainTimeText = ActivityModel.Instance.GetRemainTimeText(LevelData.UnlockTime, localTextNew);
				ScrollingTipsController.Instance.ShowTipsByText(remainTimeText);
			}
			else
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("MotorFightGame_LevelCondition_01");
			}
			return;
		}
		MotorFightActivityData motorFightActivityData = MotorFightController.Instance.GetMotorFightActivityData();
		if (motorFightActivityData.HasLastSavedLevelData())
		{
			UiManager.Instance.OpenView(EUiViewName.MotorFightArchiveTip, LevelData.Id);
			return;
		}
		MotorFightLevelDetailViewModel param = new MotorFightLevelDetailViewModel(motorFightActivityData, LevelData);
		UiManager.Instance.OpenView(EUiViewName.MotorFightLevelDetailView, param);
		if (LevelData.HasLevelRedDot)
		{
			LevelData.ReadLevelRedDot();
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, LevelData.ActivityId);
		}
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	public UUIItem? GetNavigationItem()
	{
		return GetItem(18);
	}
}
