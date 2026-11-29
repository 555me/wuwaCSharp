using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Input;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleSkillConfigLongPressItem : UiPanelBase
{
	private enum EChildType
	{
		ProgressTexA,
		PnlFlagA,
		PnlFlagB,
		FlagNumB,
		AniFlagSwitch,
		PnlBarA,
		PnlBarB,
		ProgressTexB,
		FlagBg
	}

	private enum EState
	{
		StateA,
		StateB
	}

	private enum ESkillButtonHoldFxRestoreMode
	{
		WithSimulate,
		WithAttribute
	}

	private BattleSkillInputHandler? InputHandler;

	private EState CurState;

	public bool TargetActive;

	private UUITexture? ProgressTexA;

	private EInputAction? Action;

	private float Duration;

	private float StartTime;

	private bool IsInputFeedbackOnly;

	private string? InputFeedbackActionName;

	private bool IsFirstShow = true;

	private BattleUiTweenAnimPlayer TweenAnimPlayer = new BattleUiTweenAnimPlayer();

	private List<EInputAction>? ExtraActions;

	private bool EnableBarB;

	private ESkillButtonHoldFxRestoreMode UpdateRestoreMode;

	private SkillButtonData? SkillButtonData;

	private UUITexture? ProgressTexB;

	private UUISprite? FlagBg;

	private float InitEnergyB;

	private float EnergyMaxB = 1f;

	private readonly MotorcyclePercentMachine RestoreMachine = new MotorcyclePercentMachine();

	[StaticVariableRuleIgnore]
	private static FColor FlagColorDefault;

	[StaticVariableRuleIgnore]
	private static FColor FlagColorGray;

	[StaticVariableRuleIgnore]
	private static bool IsFlagColorInited;

	private bool FlagState = true;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ProgressTexA = GetTexture(0);
		ProgressTexA.SetFillAmount(0f);
		TweenAnimPlayer.InitTweenAnim(4, GetItem(4));
		SetComponentActive(TargetActive);
		InputHandler = new BattleSkillInputHandler();
		InputHandler.InitCallback(OnSkillLongPressStart, OnSkillLongPressEnd);
		if (Action.HasValue)
		{
			InputHandler.SetActionType(Action.Value);
			InputHandler.AddActionTypes(ExtraActions);
		}
		InitBarB();
		SetState(EState.StateA, force: true);
		SetEnableBarB(EnableBarB, force: true);
	}

	protected override void OnBeforeShow()
	{
		if (InputHandler != null)
		{
			InputController.Instance.AddInputHandler(InputHandler);
		}
	}

	protected override void OnAfterHide()
	{
		ResetInputFeedback();
		if (InputHandler != null)
		{
			InputController.Instance.RemoveInputHandler(InputHandler);
		}
	}

	public void SetComponentActive(bool visibility)
	{
		if (TargetActive == visibility && !IsFirstShow)
		{
			return;
		}
		TargetActive = visibility;
		if (!InAsyncLoading())
		{
			IsFirstShow = false;
			SetActive(visibility);
			UUITexture? progressTexA = ProgressTexA;
			if (progressTexA != null)
			{
				progressTexA.SetFillAmount(0f);
			}
		}
	}

	public void SetAction(in EInputAction action)
	{
		if (!(Action == action))
		{
			Action = action;
			ResetInputFeedback();
			InputHandler?.SetActionType(action);
			InputHandler?.AddActionTypes(ExtraActions);
			StopProgressA();
			UUITexture? progressTexA = ProgressTexA;
			if (progressTexA != null)
			{
				progressTexA.SetFillAmount(0f);
			}
		}
	}

	public void SetSharedFxActions(List<EInputAction>? actions)
	{
		ExtraActions = actions;
		InputHandler?.AddActionTypes(actions);
	}

	private bool IsValidAction(EInputAction action)
	{
		if (ExtraActions != null && ExtraActions.Contains(action))
		{
			return true;
		}
		if (Action != action)
		{
			return false;
		}
		return true;
	}

	public void SetDuration(float duration)
	{
		Duration = duration * (float)TimeUtil.Instance.InverseMillisecond;
	}

	private void OnSkillLongPressStart(EInputAction action)
	{
		if (!IsInputFeedbackOnly && InputFeedbackActionName == null && IsValidAction(action))
		{
			StartProgress();
		}
	}

	private void OnSkillLongPressEnd(EInputAction action)
	{
		if (!IsInputFeedbackOnly && InputFeedbackActionName == null && IsValidAction(action))
		{
			StopProgressA();
			UUITexture? progressTexA = ProgressTexA;
			if (progressTexA != null)
			{
				progressTexA.SetFillAmount(0f);
			}
		}
	}

	public void SetInputFeedbackOnly(bool enabled)
	{
		if (IsInputFeedbackOnly != enabled)
		{
			IsInputFeedbackOnly = enabled;
			InputFeedbackActionName = null;
			StopProgressA();
		}
	}

	public void SetInputFeedback(string actionName, bool isPressed)
	{
		if (!isPressed)
		{
			if (InputFeedbackActionName == actionName)
			{
				ResetInputFeedback();
			}
			return;
		}
		EInputAction? eInputAction = ((Action?.Name == actionName) ? Action : ((EInputAction?)null));
		if (!eInputAction.HasValue && ExtraActions != null)
		{
			foreach (EInputAction extraAction in ExtraActions)
			{
				if (extraAction.Name == actionName)
				{
					eInputAction = extraAction;
					break;
				}
			}
		}
		if (eInputAction.HasValue && TargetActive && IsShowOrShowing)
		{
			InputFeedbackActionName = actionName;
			if (StartTime <= 0f)
			{
				StartProgress();
			}
		}
	}

	public void ResetInputFeedback()
	{
		if (InputFeedbackActionName != null)
		{
			InputFeedbackActionName = null;
			StopProgressA();
		}
	}

	private void StartProgress()
	{
		if (!(Duration <= 0f))
		{
			StartTime = (float)Time.Instance.WorldTime;
		}
	}

	private void StopProgressA()
	{
		StartTime = 0f;
		UUITexture? progressTexA = ProgressTexA;
		if (progressTexA != null)
		{
			progressTexA.SetFillAmount(0f);
		}
	}

	public void Tick(float delta)
	{
		if (CurState == EState.StateA)
		{
			if (StartTime <= 0f || Duration <= 0f)
			{
				return;
			}
			float num = (float)Time.Instance.WorldTime - StartTime;
			float num2 = Math.Min(1f, num / Duration);
			if (num2 == 1f)
			{
				StopProgressA();
				return;
			}
			UUITexture? progressTexA = ProgressTexA;
			if (progressTexA != null)
			{
				progressTexA.SetFillAmount(num2);
			}
		}
		else
		{
			TickProgressB(delta);
		}
	}

	private void SetState(EState state, bool force = false)
	{
		if (CurState == state && !force)
		{
			return;
		}
		bool flag = state == EState.StateA;
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		if (state == EState.StateA)
		{
			UUITexture? progressTexA = ProgressTexA;
			if (progressTexA != null)
			{
				progressTexA.SetFillAmount(0f);
			}
		}
		else
		{
			UUIText? text = GetText(3);
			if (text != null)
			{
				text.SetText("0", true);
			}
			UUITexture? progressTexB = ProgressTexB;
			if (progressTexB != null)
			{
				progressTexB.SetFillAmount(0f);
			}
		}
		CurState = state;
	}

	private void SetEnableBarB(bool enableBarB, bool force = false)
	{
		if (EnableBarB != enableBarB || force)
		{
			EnableBarB = enableBarB;
			UUIItem? item = GetItem(1);
			if (item != null)
			{
				item.SetUIActive(!EnableBarB);
			}
			UUIItem? item2 = GetItem(2);
			if (item2 != null)
			{
				item2.SetUIActive(EnableBarB);
			}
		}
	}

	private void InitBarB()
	{
		if (ProgressTexB == null)
		{
			ProgressTexB = GetTexture(7);
			GetText(3).SetText("0", true);
			FlagBg = GetSprite(8);
		}
		RefreshAttributeValue(InitEnergyB);
	}

	public void SetCustomLogicParam(SkillButtonData? skillButtonData, int from = -1, int param = 0)
	{
		if (skillButtonData == null)
		{
			return;
		}
		SkillButtonData = skillButtonData;
		bool flag = skillButtonData.AttributeUsageMode == ESkillButtonAttributeUsageMode.RecoverWithStack;
		SetEnableBarB(flag);
		if (!flag)
		{
			SetState(EState.StateA);
			return;
		}
		if (from == 7 || skillButtonData.HasHoldRingFxRestore())
		{
			UpdateRestoreMode = ESkillButtonHoldFxRestoreMode.WithSimulate;
			if (param > 0 || skillButtonData.HasHoldRingFxRestore())
			{
				var (percent, value) = skillButtonData.GetHoldRingFxRestoreInfo();
				RestoreMachine.Init(percent, value);
				RestoreMachine.SetTargetPercent(1f);
			}
			else
			{
				RestoreMachine.Init(0f, 0.001f);
				RestoreMachine.SetTargetPercent(0f);
				ProgressTexB.SetFillAmount(0f);
			}
		}
		else
		{
			UpdateRestoreMode = ESkillButtonHoldFxRestoreMode.WithAttribute;
		}
		int[] attributeUsageParams = skillButtonData.AttributeUsageParams;
		EnergyMaxB = ((attributeUsageParams == null) ? 1 : Math.Max(attributeUsageParams[0], 1));
		RefreshAttributeValue(skillButtonData.GetAttribute());
		TickProgressB(0f);
	}

	private void TickProgressB(float delta)
	{
		if (CurState == EState.StateB && UpdateRestoreMode == ESkillButtonHoldFxRestoreMode.WithSimulate && RestoreMachine.Update(delta * Time.Instance.TimeDilation))
		{
			ProgressTexB.SetFillAmount(RestoreMachine.GetCurPercent());
		}
	}

	public void RefreshAttributeValue(float curEnergy)
	{
		if (!EnableBarB)
		{
			return;
		}
		if (ProgressTexB == null)
		{
			InitEnergyB = curEnergy;
			return;
		}
		float num = curEnergy / EnergyMaxB;
		if (num >= 1f)
		{
			SetState(EState.StateA);
		}
		else
		{
			SetState(EState.StateB);
		}
		SetFlagEnable(num >= 1f);
		if (CurState == EState.StateB && UpdateRestoreMode == ESkillButtonHoldFxRestoreMode.WithAttribute)
		{
			ProgressTexB.SetFillAmount(num);
		}
		int num2 = (int)Math.Floor(curEnergy / EnergyMaxB);
		if ((SkillButtonData?.HoldRingFxRestoreFxNum ?? 0) < num2)
		{
			TweenAnimPlayer?.PlayTweenAnim(4);
		}
		GetText(3).SetText(num2.ToString(), true);
		if (SkillButtonData != null)
		{
			SkillButtonData.HoldRingFxRestoreFxNum = num2;
		}
	}

	private void SetFlagEnable(bool enable)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (EnableBarB && FlagBg != null)
		{
			if (!IsFlagColorInited)
			{
				FlagColorGray = FColor.FromHex(ConfigCommonParamById.GetStringConfig("SkillButton_HoldFx_Flag_Gray"));
				FlagColorDefault = ((UUIItem)FlagBg).GetColor();
				IsFlagColorInited = true;
			}
			if (FlagState != enable)
			{
				FlagState = enable;
				((UUIItem)FlagBg).SetColor(enable ? FlagColorDefault : FlagColorGray);
			}
		}
	}
}
