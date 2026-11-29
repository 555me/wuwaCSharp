using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.FlagChallenge;

public class FlagChallengeBuffItem : UiPanelBase
{
	private Action<FlagChallengeBuffData>? ClickCallback;

	private readonly FlagChallengeBuffData BuffData;

	public FlagChallengeBuffItem(FlagChallengeBuffData data)
	{
		BuffData = data;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIExtendToggle)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUITexture)),
			(6, typeof(UUIText)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action<EToggleState>(OnBuffToggle)) };
	}

	protected override void OnStart()
	{
		UUIItem item = GetItem(8);
		int id = BuffData.Id;
		RedDotController.Instance.BindRedDot(ERedDotName.RedDotFlagChallengeActivityBuffItemNewlyUnlocked, item, null, id);
		int buffActivityId = FlagChallengeUtils.GetBuffActivityId(id);
		FlagChallengeData flagChallengeData = FlagChallengeModel.Instance.GetFlagChallengeData(buffActivityId);
		item.SetUIActive(flagChallengeData.IsBuffNewlyUnlocked(id));
	}

	protected override void OnBeforeDestroy()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.RedDotFlagChallengeActivityBuffItemNewlyUnlocked, GetItem(8), BuffData.Id);
	}

	public void RefreshView()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UUIText? text = GetText(6);
		FlagChallengeRoleBuff config = BuffData.Config;
		text.SetText(config.Level.ToString(), true);
		UpdateToggleState();
		UpdateState();
	}

	public void UpdateToggleState()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(BuffData.IsSelected ? 1 : 0);
		GetExtendToggle(1).SetToggleStateForce(val, false, false, false);
	}

	public void SetClickCallback(Action<FlagChallengeBuffData> callback)
	{
		ClickCallback = callback;
	}

	private void OnBuffToggle(EToggleState state)
	{
		ClickCallback?.Invoke(BuffData);
	}

	public void UpdateState()
	{
		switch (BuffData.GetBuffStatus())
		{
		case EFlagChallengeBuffStatus.Active:
			SetStateActive();
			break;
		case EFlagChallengeBuffStatus.TempActive:
			SetStateTempActive();
			break;
		case EFlagChallengeBuffStatus.NotActive:
			SetStateNotActive();
			break;
		}
	}

	public void SetStateActive()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		SetStarState(show: true);
		SetLockState(show: false);
		SetStateItemShow(3);
		FlagChallengeRoleBuff config = BuffData.Config;
		SetIcon(config.IconPathActive);
		SetUseIconChangeColor(isUse: true);
	}

	public void SetStateTempActive()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		SetStarState(show: true);
		SetLockState(show: false);
		SetStateItemShow(2);
		FlagChallengeRoleBuff config = BuffData.Config;
		SetIcon(config.IconPathActive);
		SetUseIconChangeColor(isUse: true);
	}

	public void SetStateNotActive()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		SetStarState(show: false);
		SetLockState(show: true);
		SetStateItemShow(4);
		FlagChallengeRoleBuff config = BuffData.Config;
		SetIcon(config.IconPathNormal);
		SetUseIconChangeColor(isUse: false);
	}

	private void SetStarState(bool show)
	{
		((UUIItem)GetSprite(0)).SetUIActive(show);
	}

	private void SetLockState(bool show)
	{
		GetItem(7).SetUIActive(show);
	}

	private void SetIcon(string path)
	{
		UUITexture texture = GetTexture(5);
		SetTextureByPath(path, texture);
	}

	private void SetUseIconChangeColor(bool isUse)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(5);
		bool flag = isUse;
		Nullable val = ((UUIItem)texture).changeColor;
		((UUIItem)texture).SetChangeColor(flag, ref val);
	}

	private void SetStateItemShow(int index)
	{
		foreach (int item in new List<int> { 3, 2, 4 })
		{
			GetItem(item).SetUIActive(index == item);
		}
	}
}
