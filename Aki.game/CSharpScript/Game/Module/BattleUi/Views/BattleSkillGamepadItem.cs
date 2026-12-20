using System;
using CSharpScript.Game.Input;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Module.SkillButtonUi;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleSkillGamepadItem : BattleSkillItem
{
	public SkillButtonUiGamepadDataBase? GamepadData;

	public EGamepadButtonAreaType ButtonAreaType;

	public bool IsSecondButton;

	private string KeyName = string.Empty;

	private bool IsRefreshOnce;

	public BehaviorButtonData? BehaviorButtonData;

	public BehaviorButtonData? SrcBehaviorButtonData;

	private LevelSequencePlayer? LevelSequencePlayer;

	private bool IsPlayPressSeq;

	private BattleSkillSwitchInteractItem? SwitchInteractItem;

	public bool IsMainButton => ButtonAreaType == EGamepadButtonAreaType.Main;

	public bool IsSubButton => ButtonAreaType == EGamepadButtonAreaType.Sub;

	public bool IsLeftButton => ButtonAreaType == EGamepadButtonAreaType.Left;

	public override void Initialize(object? param = null)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		base.Initialize(param);
		if (!(param is int num))
		{
			throw new InvalidCastException();
		}
		if (num < 4)
		{
			ButtonAreaType = EGamepadButtonAreaType.Main;
		}
		else if (num < 8)
		{
			ButtonAreaType = EGamepadButtonAreaType.Main;
			IsSecondButton = true;
			CdFixedPoint = 0;
			UUIText? coolDownUiText = CoolDownUiText;
			if (coolDownUiText != null)
			{
				((UUIItem)coolDownUiText).SetUIItemScale(new FVector(1.667f, 1.667f, 1f));
			}
			IsHideNumComp = true;
		}
		else if (num < 12)
		{
			ButtonAreaType = EGamepadButtonAreaType.Left;
			CdFixedPoint = 0;
			UUIText? coolDownUiText2 = CoolDownUiText;
			if (coolDownUiText2 != null)
			{
				((UUIItem)coolDownUiText2).SetUIItemScale(new FVector(1.667f, 1.667f, 1f));
			}
			IsHideNumComp = true;
		}
		else
		{
			ButtonAreaType = EGamepadButtonAreaType.Sub;
			CdFixedPoint = 1;
		}
	}

	public void SetKeyName(string keyName)
	{
		KeyName = keyName;
		if (IsMainButton || IsLeftButton)
		{
			KeyItem.SetActive(visibility: false);
			return;
		}
		InputKeyItemData singleInputKeyItemData = new InputKeyItemData
		{
			KeyName = KeyName
		};
		KeyItem.RefreshByKeyList(singleInputKeyItemData);
		KeyItem.SetActive(visibility: true);
	}

	public override void Refresh(ISkillButtonData? skillButtonData)
	{
		if (skillButtonData == null && IsSecondButton)
		{
			Deactivate();
			return;
		}
		if (IsSecondButton && SrcBehaviorButtonData == null && skillButtonData != null && skillButtonData.GetButtonType() == ESkillButtonType.幻象1)
		{
			SkillButtonUiGamepadDataBase? gamepadData = GamepadData;
			if (gamepadData != null && gamepadData.SwitchInteractData.IsSwitchInteractOpen && GamepadData.SwitchInteractData.State == EGamepadSwitchInteractState.Explore)
			{
				Deactivate();
				return;
			}
		}
		bool flag = SkillButtonData != null || BehaviorButtonData != null;
		BehaviorButtonData = null;
		if (skillButtonData == null)
		{
			if (flag || !IsRefreshOnce)
			{
				IsRefreshOnce = true;
				RefreshWhenDisable();
			}
			return;
		}
		if (SkillButtonData != skillButtonData)
		{
			OnCoolDownFinishedCallback = null;
		}
		base.Refresh(skillButtonData);
		if (SrcBehaviorButtonData != null)
		{
			SwitchInteract(enable: false);
		}
	}

	public void SwitchInteract(bool enable, SkillButtonData? skillButtonData = null)
	{
		if (enable)
		{
			SrcBehaviorButtonData = BehaviorButtonData;
			BehaviorButtonData = null;
			OnCoolDownFinishedCallback = null;
			base.Refresh(skillButtonData);
		}
		else
		{
			SrcBehaviorButtonData = null;
		}
		if (SwitchInteractItem != null)
		{
			SwitchInteractItem.RefreshEnable(enable);
		}
		else if (enable)
		{
			SwitchInteractItem = new BattleSkillSwitchInteractItem();
			SwitchInteractItem.Init(GetExtraContainer());
			SwitchInteractItem.RefreshEnable(bEnable: true);
		}
	}

	private void RefreshWhenDisable()
	{
		if (SrcBehaviorButtonData != null)
		{
			SwitchInteract(enable: false);
		}
		if (!IsMainButton)
		{
			Deactivate();
			return;
		}
		ResetButtonDisappearStateForReuse();
		SkillButtonData = null;
		SetSkillIcon(GamepadData.NoneIcon);
		RefreshSkillName();
		ResetSkillCoolDown();
		SetTextureHandleId = 0;
		SetSpriteHandleId = 0;
		OnCoolDownFinishedCallback = null;
		KeyActionName = null;
		KeyOperationType = null;
		PressActionType = EInputAction.None;
		RefreshDynamicEffect();
		CancelLoadDynamicEffectNiagara();
		CancelLoadCdCompletedNiagara();
		UltraComponent?.SetComponentActive(visibility: false);
		NumComponent?.SetComponentActive(visibility: false);
		DotIndicatorComponent?.SetComponentActive(bShow: false);
		SwitchComponent?.SetComponentActive(visibility: false);
		LongPressComponent?.SetComponentActive(visibility: false);
		ConfigLongPressComponent?.SetComponentActive(visibility: false);
		ExtraEffectComponent?.SetComponentActive(visibility: false);
		if (!IsShowOrShowing)
		{
			Show();
		}
	}

	public override void RefreshVisible()
	{
		if (IsMainButton && !IsHiddenByButtonDisappear)
		{
			if (!IsVisible())
			{
				RefreshWhenDisable();
			}
			else if (!IsShowOrShowing)
			{
				Show();
			}
		}
		else
		{
			base.RefreshVisible();
		}
	}

	public override void RefreshEnable(bool bForce = false)
	{
		if (BehaviorButtonData != null)
		{
			SetSkillItemEnable(BehaviorButtonData.IsEnable(), bForce);
		}
		else
		{
			base.RefreshEnable(bForce);
		}
	}

	public override void RefreshSkillCoolDown()
	{
		if (SkillButtonData == null)
		{
			FinishSkillCoolDown();
		}
		else
		{
			base.RefreshSkillCoolDown();
		}
	}

	public void PlaySwitchCd()
	{
		HideCdText = true;
		float num = (float)(GamepadData?.SwitchInteractData.SwitchTime ?? 0) * (float)TimeUtil.Instance.Millisecond;
		PlaySkillTimeDown(num, num);
	}

	public void RefreshByBehaviorButtonData(BehaviorButtonData behaviorButtonData)
	{
		ResetButtonDisappearStateForReuse();
		SkillButtonData = null;
		BehaviorButtonData = behaviorButtonData;
		if (behaviorButtonData.ButtonType == 104)
		{
			SkillButtonUiGamepadDataBase? gamepadData = GamepadData;
			if (gamepadData != null && gamepadData.SwitchInteractData.IsSwitchInteractOpen && GamepadData.SwitchInteractData.State == EGamepadSwitchInteractState.Explore)
			{
				SkillButtonData skillButtonDataByButton = SkillButtonUiModel.Instance.GetSkillButtonDataByButton(ESkillButtonType.幻象1);
				if (skillButtonDataByButton != null && skillButtonDataByButton.IsVisible())
				{
					skillButtonDataByButton.GetSkillId();
					SwitchInteract(enable: true, skillButtonDataByButton);
					return;
				}
			}
		}
		ResetSkillCoolDown();
		SetTextureHandleId = 0;
		SetSpriteHandleId = 0;
		OnCoolDownFinishedCallback = null;
		PressActionType = EInputAction.None;
		RefreshDynamicEffect();
		CancelLoadDynamicEffectNiagara();
		CancelLoadCdCompletedNiagara();
		UltraComponent?.SetComponentActive(visibility: false);
		NumComponent?.SetComponentActive(visibility: false);
		DotIndicatorComponent?.SetComponentActive(bShow: false);
		SwitchComponent?.SetComponentActive(visibility: false);
		LongPressComponent?.SetComponentActive(visibility: false);
		ConfigLongPressComponent?.SetComponentActive(visibility: false);
		ExtraEffectComponent?.SetComponentActive(visibility: false);
		RefreshVisible();
		RefreshSkillIcon();
		RefreshSkillName();
		RefreshKey();
		RefreshEnable();
		if (SrcBehaviorButtonData != null)
		{
			SwitchInteract(enable: false);
		}
	}

	protected override bool CheckSkillIconIsTexture(string skillIconPath)
	{
		if (SkillButtonData != null)
		{
			return base.CheckSkillIconIsTexture(skillIconPath);
		}
		return false;
	}

	public override void RefreshSkillIcon()
	{
		if (BehaviorButtonData != null)
		{
			SetSkillIcon(BehaviorButtonData.GetSkillTexturePath());
		}
		else
		{
			base.RefreshSkillIcon();
		}
	}

	public override bool IsVisible()
	{
		if (GamepadData.GetIsPressCombineButton() && (KeyName == EKey.Gamepad_LeftTrigger || KeyName == EKey.Gamepad_RightTrigger))
		{
			return false;
		}
		if (BehaviorButtonData != null)
		{
			return BehaviorButtonData.IsVisible();
		}
		ISkillButtonData? skillButtonData = SkillButtonData;
		if (skillButtonData != null && skillButtonData.GetButtonType() == ESkillButtonType.副开火 && GamepadData.IsAim())
		{
			return true;
		}
		return base.IsVisible();
	}

	public override void Deactivate()
	{
		base.Deactivate();
		IsRefreshOnce = false;
	}

	public override void Reset()
	{
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
		base.Reset();
	}

	public override void RefreshKey()
	{
		if (IsMainButton || IsLeftButton)
		{
			KeyItem.SetActive(visibility: false);
			return;
		}
		SetKeyName(KeyName);
		KeyItem.SetActive(visibility: true);
	}

	public override void OnInputAction(bool bForcePlayClickEffect = false)
	{
		if (BehaviorButtonData != null)
		{
			if (BehaviorButtonData.IsEnable() && BehaviorButtonData.IsVisible())
			{
				ClickEffect?.Play();
			}
		}
		else
		{
			base.OnInputAction(bForcePlayClickEffect);
		}
	}

	public void PlayPressCombineButtonSeq()
	{
		InitLevelSequencePlayer();
		LevelSequencePlayer.StopCurrentSequence();
		LevelSequencePlayer.PlaySequencePurely("ClickLbIn");
		((UUIItem)CombinePressTipSprite).SetUIActive(true);
		IsPlayPressSeq = true;
		ClickEffect?.Stop();
	}

	public void PlayReleaseCombineButtonSeq()
	{
		if (IsPlayPressSeq)
		{
			IsPlayPressSeq = false;
			InitLevelSequencePlayer();
			LevelSequencePlayer.StopCurrentSequence();
			LevelSequencePlayer.PlaySequencePurely("ClickLbOut");
			((UUIItem)CombinePressTipSprite).SetUIActive(false);
			ClickEffect?.Stop();
		}
	}

	private void InitLevelSequencePlayer()
	{
		if (LevelSequencePlayer == null)
		{
			LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		}
	}
}
