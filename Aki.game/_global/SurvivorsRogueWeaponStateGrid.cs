using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class SurvivorsRogueWeaponStateGrid : GridProxyAbstract<ISurvivorsWeaponGridData>
{
	private const string SURVIVORS_LV_KEY = "SurvivorsCombat_Lv";

	private const string SEQ_PRE_SELECT = "PreArm";

	private const string SEQ_LEVEL_UP = "LevelUp";

	private const string SEQ_CONNECT = "Connect";

	private LevelSequencePlayer? LevelSequencePlayer;

	protected ISurvivorsWeaponGridData Data;

	private int ConnectedComponentIndex = -1;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUISprite)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUISprite)),
			(7, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickBtn)) };
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
	}

	private void OnClickBtn()
	{
		if (Data.IsDisable)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("SurvivorsCombat_WeaponNoUsed");
			return;
		}
		if (Data.IsLock)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("SurvivorsWeaponAttribute_WaveUnlockTips", Data.UnlockBatch.GetValueOrDefault());
			return;
		}
		SurvivorsTabMainViewData param = new SurvivorsTabMainViewData
		{
			SkipTabType = ETabType.Weapon,
			SkipWeaponId = Data.WeaponData?.ConfigId
		};
		UiManager.Instance.OpenView(EUiViewName.SurvivorsTabMainView, param);
	}

	public override void Refresh(ISurvivorsWeaponGridData data, bool isSelected, int gridIndex)
	{
		Data = data;
		SetSelectOn(bUp: false);
		if (data.IsDisable)
		{
			SetStateDisable();
		}
		else if (data.IsLock)
		{
			SetStateLock();
		}
		else
		{
			SetStateNormal();
		}
	}

	private void SetStateDisable()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		GetItem(13).SetUIActive(true);
		GetItem(12).SetUIActive(false);
		((UUIItem)GetText(4)).SetUIActive(false);
		((UUIItem)GetTexture(2)).SetUIActive(false);
		FColor changeColor = ((UUIItem)GetSprite(1)).changeColor;
		UUISprite? sprite = GetSprite(1);
		Nullable val = changeColor;
		((UUIItem)sprite).SetChangeColor(true, ref val);
		((UUIItem)GetSprite(5)).SetUIActive(false);
		((UUIItem)GetText(4)).SetUIActive(false);
		GetItem(14).SetUIActive(false);
	}

	private void SetStateLock()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		GetItem(13).SetUIActive(false);
		GetItem(12).SetUIActive(true);
		((UUIItem)GetText(4)).SetUIActive(false);
		((UUIItem)GetTexture(2)).SetUIActive(false);
		FColor changeColor = ((UUIItem)GetSprite(1)).changeColor;
		UUISprite? sprite = GetSprite(1);
		Nullable val = changeColor;
		((UUIItem)sprite).SetChangeColor(true, ref val);
		((UUIItem)GetSprite(5)).SetUIActive(false);
		UUIText text = GetText(4);
		ISurvivorsWeaponGridData data = Data;
		if (data != null && data.UnlockBatch.HasValue)
		{
			LguiUtil.Instance.SetLocalTextNew(text, "SurvivorsWeaponAttribute_WaveUnlockButton", new _003C_003Ez__ReadOnlySingleElementList<object>(Data.UnlockBatch.Value));
		}
		GetItem(14).SetUIActive(Data?.UnlockBatch.HasValue ?? false);
		((UUIItem)text).SetUIActive(Data?.UnlockBatch.HasValue ?? false);
	}

	private void SetStateNormal()
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		GetItem(13).SetUIActive(false);
		GetItem(12).SetUIActive(false);
		SurvivorsWeaponGainData weaponData = Data.WeaponData;
		if (weaponData == null)
		{
			return;
		}
		Nullable survivorsWeapon = SurvivorsRogueConfig.Instance.GetSurvivorsWeapon(weaponData.ConfigId);
		Nullable survivorsWeaponEvolve = SurvivorsRogueConfig.Instance.GetSurvivorsWeaponEvolve(weaponData.GetCurrentEvolveId());
		if (!survivorsWeapon.HasValue || !survivorsWeaponEvolve.HasValue)
		{
			return;
		}
		SurvivorsRogueConfig instance = SurvivorsRogueConfig.Instance;
		SurvivorsWeaponEvolve value = survivorsWeaponEvolve.Value;
		Nullable qualityConfig = instance.GetQualityConfig(value.Quality);
		if (qualityConfig.HasValue)
		{
			UUIText text = GetText(4);
			LguiUtil.Instance.SetLocalTextNew(text, "SurvivorsCombat_Lv", new _003C_003Ez__ReadOnlySingleElementList<object>(weaponData.Data.Level));
			((UUIItem)text).SetUIActive(true);
			GetItem(14).SetUIActive(true);
			SurvivorsWeapon value2 = survivorsWeapon.Value;
			SetTextureShowUntilLoaded(value2.Icon, GetTexture(2));
			SurvivorsQuality value3 = qualityConfig.Value;
			FColor value4 = FColor.FromHex(value3.WeaponColor);
			FColor changeColor = ((UUIItem)GetSprite(1)).changeColor;
			UUISprite? sprite = GetSprite(1);
			Nullable val = changeColor;
			((UUIItem)sprite).SetChangeColor(false, ref val);
			UUISprite? sprite2 = GetSprite(5);
			val = value4;
			((UUIItem)sprite2).SetChangeColor(true, ref val);
			((UUIItem)GetSprite(5)).SetUIActive(true);
			if (Data.BondPosition == -1)
			{
				SetConnected(directionLeft: true, 0);
			}
			else if (Data.BondPosition == 1)
			{
				SetConnected(directionLeft: false, 0);
			}
			else
			{
				SetDisConnected();
			}
		}
	}

	public void SetSelectOn(bool bUp)
	{
		GetItem(3).SetUIActive(bUp);
		if (bUp)
		{
			LevelSequencePlayer.PlayOrReplaySequenceByName("PreArm");
		}
		else
		{
			LevelSequencePlayer.StopSequenceByKey("PreArm", needEvent: false, toLastFrame: true);
		}
	}

	public void SetLevelUp()
	{
		LevelSequencePlayer.StopSequenceByKey("PreArm", needEvent: false, toLastFrame: true);
		LevelSequencePlayer.PlayOrReplaySequenceByName("LevelUp");
	}

	public void SetSingleAnim(string seqName)
	{
		LevelSequencePlayer.StopCurrentSequence(needEvent: false, toLastFrame: true);
		LevelSequencePlayer.PlayOrReplaySequenceByName(seqName);
	}

	public void SetConnected(bool directionLeft, int distance)
	{
		SetDisConnected();
		int[] array = new int[3] { 7, 9, 11 };
		int[] array2 = new int[3] { 6, 8, 10 };
		int[] array3 = (directionLeft ? array : array2);
		ConnectedComponentIndex = array3[distance];
		UUIItem item = GetItem(ConnectedComponentIndex);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		LevelSequencePlayer.PlayOrReplaySequenceByName("Connect");
	}

	public void SetDisConnected()
	{
		if (ConnectedComponentIndex >= 0)
		{
			UUIItem item = GetItem(ConnectedComponentIndex);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
		ConnectedComponentIndex = -1;
	}

	public void SetQualityById(int qualityId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		Nullable qualityConfig = SurvivorsRogueConfig.Instance.GetQualityConfig(qualityId);
		if (qualityConfig.HasValue)
		{
			SurvivorsQuality value = qualityConfig.Value;
			FColor value2 = FColor.FromHex(value.WeaponColor);
			UUISprite? sprite = GetSprite(5);
			Nullable val = value2;
			((UUIItem)sprite).SetChangeColor(true, ref val);
		}
	}

	public override object GetKey(ISurvivorsWeaponGridData data, int displayIndex)
	{
		return data.WeaponData?.ConfigId ?? 0;
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		UUIButtonComponent? button = GetButton(0);
		UUIItem val = ((button != null) ? ((ULGUIBehaviour)button).GetRootComponent() : null);
		if (val == null)
		{
			return null;
		}
		return new UUIItem[2] { val, val };
	}
}
