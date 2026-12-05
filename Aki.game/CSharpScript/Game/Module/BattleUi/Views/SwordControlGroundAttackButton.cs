using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.Input.Enum;
using CSharpScript.Core.Common;
using CSharpScript.Game.Input;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SwordControlGroundAttackButton : UiPanelBase
{
	private enum EChildType
	{
		CoolDownItem,
		CoolDownBarSprite,
		CoolDownText,
		SkillSprite,
		SkillTexture,
		SkillButton,
		CdCompletedNiagara,
		DynamicEffectNiagara,
		ExtraContainer,
		ExploreSkillEquip,
		ClickEffectNiagara,
		SkillNameText,
		LinkExplosionNiagara
	}

	private UUIButtonComponent? SkillButton;

	private BattleUiNiagaraItem? ClickEffect;

	private UUIText? SkillNameText;

	private bool IsInteractive;

	private bool HasBindInputAction;

	private bool HasPressedAttackInput;

	private static CSharpScript.Game.Input.EInputAction AttackAction => CSharpScript.Game.Input.EInputAction.攻击;

	private static string AttackActionName => AttackAction.Name;

	public SwordControlGroundAttackButton()
	{
		SkipDestroyActor = true;
	}

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUINiagara));
		num2++;
		span[num2] = (7, typeof(UUINiagara));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUINiagara));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUINiagara));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		SkillButton = GetButton(5);
		ClickEffect = new BattleUiNiagaraItem(GetUiNiagara(10));
		SkillNameText = GetText(11);
		UUIText? skillNameText = SkillNameText;
		if (skillNameText != null)
		{
			((UUIItem)skillNameText).SetUIActive(false);
		}
		UUINiagara? uiNiagara = GetUiNiagara(6);
		if (uiNiagara != null)
		{
			uiNiagara.SetNiagaraUIActive(false, false);
		}
		UUINiagara? uiNiagara2 = GetUiNiagara(7);
		if (uiNiagara2 != null)
		{
			uiNiagara2.SetNiagaraUIActive(false, true);
		}
		UUINiagara? uiNiagara3 = GetUiNiagara(12);
		if (uiNiagara3 != null)
		{
			uiNiagara3.SetNiagaraUIActive(false, true);
		}
		BindButtonEvent();
		BindInputAction();
		SetInteractive(IsInteractive, force: true);
	}

	protected override void OnBeforeDestroy()
	{
		ReleaseAttackInput();
		UnBindInputAction();
		UnBindButtonEvent();
		ClickEffect?.Stop();
		ClickEffect = null;
		SkillButton = null;
		SkillNameText = null;
	}

	public void SetInteractive(bool interactive, bool force = false)
	{
		if (IsInteractive != interactive || force)
		{
			IsInteractive = interactive;
			UUIButtonComponent? skillButton = SkillButton;
			if (skillButton != null)
			{
				((UUISelectableComponent)skillButton).SetSelfInteractive(interactive);
			}
			if (!interactive)
			{
				ReleaseAttackInput();
			}
		}
	}

	private void BindButtonEvent()
	{
		UUIButtonComponent? skillButton = SkillButton;
		if (skillButton != null)
		{
			skillButton.OnPointDownCallBack.Bind((Action)OnPressButton);
		}
		UUIButtonComponent? skillButton2 = SkillButton;
		if (skillButton2 != null)
		{
			skillButton2.OnPointUpCallBack.Bind((Action)OnReleaseButton);
		}
		UUIButtonComponent? skillButton3 = SkillButton;
		if (skillButton3 != null)
		{
			skillButton3.OnPointCancelCallBack.Bind((Action)OnReleaseButton);
		}
	}

	private void UnBindButtonEvent()
	{
		UUIButtonComponent? skillButton = SkillButton;
		if (skillButton != null)
		{
			((FScriptDelegate)skillButton.OnPointDownCallBack).Unbind();
		}
		UUIButtonComponent? skillButton2 = SkillButton;
		if (skillButton2 != null)
		{
			((FScriptDelegate)skillButton2.OnPointUpCallBack).Unbind();
		}
		UUIButtonComponent? skillButton3 = SkillButton;
		if (skillButton3 != null)
		{
			((FScriptDelegate)skillButton3.OnPointCancelCallBack).Unbind();
		}
	}

	private void BindInputAction()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		if (!HasBindInputAction && (int)Info.Instance.OperationType != 1)
		{
			InputDistributeController.Instance.BindAction(AttackActionName, OnInputAction);
			HasBindInputAction = true;
		}
	}

	private void UnBindInputAction()
	{
		if (HasBindInputAction)
		{
			InputDistributeController.Instance.UnBindAction(AttackActionName, OnInputAction);
			HasBindInputAction = false;
		}
	}

	private void OnInputAction(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		if (!HasPressedAttackInput && !(actionName != AttackActionName) && actionType == InputDistributeDefine.EActionType.Press && CanPlayClickEffect())
		{
			ClickEffect?.Play();
		}
	}

	private void OnPressButton()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Invalid comparison between Unknown and I4
		if (CanPlayClickEffect() && !HasPressedAttackInput)
		{
			ClickEffect?.Play();
			HasPressedAttackInput = true;
			if (!InputDistributeController.Instance.InputAction(AttackActionName, bPress: true) && (int)Info.Instance.OperationType != 1)
			{
				InputController.Instance.InputAction(AttackAction, EInputState.Press);
			}
		}
	}

	private void OnReleaseButton()
	{
		ReleaseAttackInput();
	}

	private bool CanPlayClickEffect()
	{
		if (IsInteractive && IsUiActiveInHierarchy())
		{
			return BattleInputModel.Instance?.GetInputEnable(AttackAction) ?? true;
		}
		return false;
	}

	private void ReleaseAttackInput()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		if (HasPressedAttackInput)
		{
			HasPressedAttackInput = false;
			if (!InputDistributeController.Instance.InputAction(AttackActionName, bPress: false) && (int)Info.Instance.OperationType != 1)
			{
				InputController.Instance.InputAction(AttackAction, EInputState.Release);
			}
		}
	}

	public void SetSkillNameText(string? textStringId)
	{
		if (string.IsNullOrEmpty(textStringId))
		{
			UUIText? skillNameText = SkillNameText;
			if (skillNameText != null)
			{
				((UUIItem)skillNameText).SetUIActive(false);
			}
			return;
		}
		LguiUtil.Instance.SetLocalTextNew(SkillNameText, textStringId);
		UUIText? skillNameText2 = SkillNameText;
		if (skillNameText2 != null)
		{
			((UUIItem)skillNameText2).SetUIActive(true);
		}
	}
}
