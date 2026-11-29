using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.FlagChallenge;

public class FlagChallengeAreaStrongholdItem : UiPanelBase
{
	private readonly Dictionary<EFlagChallengeUiStyleType, string> rollTexColor = new Dictionary<EFlagChallengeUiStyleType, string>
	{
		{
			EFlagChallengeUiStyleType.Green,
			"#CCFF00"
		},
		{
			EFlagChallengeUiStyleType.Yellow,
			"#FF7200"
		},
		{
			EFlagChallengeUiStyleType.Red,
			"#FF0042"
		},
		{
			EFlagChallengeUiStyleType.Hidden,
			"#FF0042"
		}
	};

	private readonly FlagChallengeStrongholdData Data;

	private Action<int>? ClickCallback;

	private UiSequencePlayer? SequencePlayer;

	private bool IsSelected;

	public FlagChallengeAreaStrongholdItem(FlagChallengeStrongholdData data)
	{
		Data = data;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture)),
			(3, typeof(UUITexture)),
			(4, typeof(UUITexture)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(7, typeof(UUISprite)),
			(8, typeof(UUISprite)),
			(9, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	protected override void OnStart()
	{
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		SequencePlayer = new UiSequencePlayer(RootItem);
		SequencePlayer.PlaySequencePurely("Start");
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)OnCanExecuteChange);
		int challengeLevelId = Data.StrongholdConfig.ChallengeLevelId;
		Nullable levelConfig = FlagChallengeConfig.Instance.GetLevelConfig(challengeLevelId);
		EFlagChallengeStrongholdType strongholdType = Data.GetStrongholdType();
		bool flag = Data.IsUnlocked();
		UUITexture texture = GetTexture(2);
		UUITexture texture2 = GetTexture(1);
		UUITexture texture3 = GetTexture(3);
		UUISprite sprite = GetSprite(7);
		UUISprite sprite2 = GetSprite(8);
		UUITexture texture4 = GetTexture(4);
		GetText(5).SetText(Data.GetIndex().ToString(), true);
		if (flag)
		{
			FlagChallengeLevel value = levelConfig.Value;
			EFlagChallengeUiStyleType uiStyle = (EFlagChallengeUiStyleType)value.UiStyle;
			UiResourceConfig instance = UiResourceConfig.Instance;
			bool isPass = Data.IsPass;
			((UUIItem)texture).SetUIActive(!isPass);
			((UUIItem)texture3).SetUIActive(isPass);
			((UUIItem)texture2).SetUIActive(false);
			string dynamicRes = FlagChallengeUtils.GetDynamicRes(uiStyle, "StrongholdItemIncompleteBg", (int)strongholdType);
			SetTextureByPath(instance.GetResourcePath(dynamicRes), texture);
			dynamicRes = FlagChallengeUtils.GetDynamicRes(uiStyle, "StrongholdItemCompleteBg", (int)strongholdType);
			SetTextureByPath(instance.GetResourcePath(dynamicRes), texture3);
			string baseKey = (isPass ? "StrongholdItemCompleteIcon" : "StrongholdItemIncompleteIcon");
			dynamicRes = FlagChallengeUtils.GetDynamicRes(uiStyle, baseKey, (int)strongholdType);
			SetTextureByPath(instance.GetResourcePath(dynamicRes), texture4);
			((UUIItem)sprite).SetUIActive(Data.IsPass);
			((UUIItem)sprite2).SetUIActive(!Data.IsPass);
			if (Data.IsBossStronghold())
			{
				UUITexture? texture5 = GetTexture(9);
				if (texture5 != null)
				{
					((UUIItem)texture5).SetUIActive(true);
				}
				if (texture5 != null)
				{
					((UUIItem)texture5).SetColor(FColor.FromHex(rollTexColor[uiStyle]));
				}
			}
			return;
		}
		((UUIItem)texture).SetUIActive(false);
		((UUIItem)texture3).SetUIActive(false);
		((UUIItem)texture2).SetUIActive(true);
		((UUIItem)sprite).SetUIActive(false);
		((UUIItem)sprite2).SetUIActive(false);
		((UUIItem)texture4).SetUIActive(false);
		if (Data.IsBossStronghold())
		{
			UUITexture? texture6 = GetTexture(9);
			if (texture6 != null)
			{
				((UUIItem)texture6).SetUIActive(false);
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}

	public void SetClickCallback(Action<int> callback)
	{
		ClickCallback = callback;
	}

	public void SetSelected(bool isSelected, bool bFireEvent = false)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(isSelected ? 1 : 0);
		GetExtendToggle(0).SetToggleStateForce(val, bFireEvent, false, false);
		GetItem(6).SetUIActive(isSelected);
		IsSelected = isSelected;
	}

	private void OnClickToggle(EToggleState state)
	{
		SetSelected(isSelected: true);
		ClickCallback?.Invoke(Data.Id);
	}

	private bool OnCanExecuteChange()
	{
		return !IsSelected;
	}

	public bool GetIsBoss()
	{
		return Data.IsBossStronghold();
	}
}
