using System;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public abstract class HonamiStoryViewBase : BattleVisibleChildView
{
	protected const EFormationAttributeId AttributeId = EFormationAttributeId.HonamiStoryLifeSupport;

	private const float ROOT_TRANSLUCENT_ALPHA = 0.2f;

	protected float DangerPercent;

	protected float NormalPercent;

	private EHpStateType StateType;

	protected int HpTextType;

	protected int InTweenType;

	protected int OutTweenType;

	protected string DangerPercentConfigId = string.Empty;

	protected EFunctionType? ShowFunctionType;

	protected EFunctionType? HideFunctionType;

	private UiSequencePlayer? SequencePlayer;

	private BattleUiTweenAnimPlayer? TweenPlayer;

	protected override void OnStart()
	{
		OnInitData();
		InitChildType(EBattleUiChild.Ignore);
		SequencePlayer = new UiSequencePlayer(RootItem);
		DangerPercent = ConfigCommonParamById.GetFloatConfig(DangerPercentConfigId).GetValueOrDefault();
		NormalPercent = 1f - DangerPercent;
		UUIText? text = GetText(HpTextType);
		text.SetRichText(true);
		text.SetGameRichText(true);
		TweenPlayer = new BattleUiTweenAnimPlayer();
		TweenPlayer.InitTweenAnim(InTweenType, GetItem(InTweenType));
		TweenPlayer.InitTweenAnim(OutTweenType, GetItem(OutTweenType));
		bool num = !ShowFunctionType.HasValue || FunctionModel.Instance.IsOpen((int)ShowFunctionType.Value);
		bool flag = !HideFunctionType.HasValue || FunctionModel.Instance.IsOpen((int)HideFunctionType.Value);
		if (!num || (HideFunctionType.HasValue & flag))
		{
			SetVisible(1, bVisible: false);
		}
		if (!num || !flag)
		{
			EventSystem.Instance.Add<EFunctionType, bool>(EEventName.OnFunctionOpenSet, OnFunctionOpenUpdate);
			EventSystem.Instance.Add<EFunctionType, bool>(EEventName.OnFunctionOpenUpdate, OnFunctionOpenUpdate);
		}
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
		TweenPlayer?.Clear();
		TweenPlayer = null;
		if (EventSystem.Instance.Has(EEventName.OnFunctionOpenSet, (Delegate)new Action<EFunctionType, bool>(OnFunctionOpenUpdate)))
		{
			EventSystem.Instance.Remove(EEventName.OnFunctionOpenSet, (Delegate)new Action<EFunctionType, bool>(OnFunctionOpenUpdate));
		}
		if (EventSystem.Instance.Has(EEventName.OnFunctionOpenUpdate, (Delegate)new Action<EFunctionType, bool>(OnFunctionOpenUpdate)))
		{
			EventSystem.Instance.Remove(EEventName.OnFunctionOpenUpdate, (Delegate)new Action<EFunctionType, bool>(OnFunctionOpenUpdate));
		}
	}

	protected override void OnBeforeShow()
	{
		UUIItem? rootItem = RootItem;
		UiViewBase? viewByName = UiManager.Instance.GetViewByName(EUiViewName.PlotViewHUD);
		rootItem.SetAlpha((viewByName != null && viewByName.IsShow) ? 0.2f : 1f);
		EventSystem.Instance.Add(EEventName.PlotViewChange, (Delegate)new Action<EUiViewName, bool>(OnPlotViewChange));
		FormationAttributeController.Instance.AddValueListener(EFormationAttributeId.HonamiStoryLifeSupport, OnAttributeChanged);
		FormationAttributeController.Instance.AddMaxListener(EFormationAttributeId.HonamiStoryLifeSupport, OnAttributeChanged);
		RefreshAttribute(isInit: true);
	}

	protected override void OnAfterHide()
	{
		EventSystem.Instance.Remove(EEventName.PlotViewChange, (Delegate)new Action<EUiViewName, bool>(OnPlotViewChange));
		FormationAttributeController.Instance.RemoveValueListener(EFormationAttributeId.HonamiStoryLifeSupport, OnAttributeChanged);
		FormationAttributeController.Instance.RemoveMaxListener(EFormationAttributeId.HonamiStoryLifeSupport, OnAttributeChanged);
	}

	private void OnPlotViewChange(EUiViewName viewName, bool isShow)
	{
		if (!(viewName != EUiViewName.PlotViewHUD))
		{
			if (isShow)
			{
				TweenPlayer.StopTweenAnim(InTweenType);
				TweenPlayer.PlayTweenAnim(OutTweenType);
			}
			else
			{
				TweenPlayer.StopTweenAnim(OutTweenType);
				TweenPlayer.PlayTweenAnim(InTweenType);
			}
		}
	}

	private void OnAttributeChanged(EFormationAttributeId attributeId, float newValue, float oldValue)
	{
		RefreshAttribute();
	}

	private void RefreshAttribute(bool isInit = false)
	{
		float value = FormationAttributeController.Instance.GetValue(EFormationAttributeId.HonamiStoryLifeSupport);
		float max = FormationAttributeController.Instance.GetMax(EFormationAttributeId.HonamiStoryLifeSupport);
		float num = value / max;
		EHpStateType eHpStateType = EHpStateType.Normal;
		if (num == 0f)
		{
			eHpStateType = EHpStateType.Dead;
		}
		else if (num <= DangerPercent)
		{
			eHpStateType = EHpStateType.Danger;
		}
		if (isInit || eHpStateType != StateType)
		{
			OnRefreshState(eHpStateType);
			string sequenceName = "Start";
			switch (eHpStateType)
			{
			case EHpStateType.Normal:
				sequenceName = (isInit ? "Start" : "Recover");
				break;
			case EHpStateType.Danger:
				sequenceName = "Red";
				break;
			case EHpStateType.Dead:
				sequenceName = "Ovr";
				break;
			}
			PlaySequence(sequenceName);
		}
		StateType = eHpStateType;
		OnRefreshAttribute(num, eHpStateType);
		GetText(HpTextType).SetText(GetHpText(eHpStateType, value, max), true);
	}

	private string GetHpText(EHpStateType state, float curValue, float maxValue)
	{
		return state switch
		{
			EHpStateType.Danger => $"<color=#ec5a7aff>{Math.Ceiling(curValue)}</color><color=#ffffff>/{Math.Ceiling(maxValue)}</color>", 
			EHpStateType.Dead => $"<color=#ec5a7aff>{Math.Ceiling(curValue)}/{Math.Ceiling(maxValue)}</color>", 
			_ => $"<color=#ffffff>{Math.Ceiling(curValue)}/{Math.Ceiling(maxValue)}</color>", 
		};
	}

	private void OnFunctionOpenUpdate(EFunctionType functionType, bool isOpen)
	{
		if (functionType == ShowFunctionType || functionType == HideFunctionType)
		{
			bool num = !ShowFunctionType.HasValue || FunctionModel.Instance.IsOpen((int)ShowFunctionType.Value);
			bool flag = !HideFunctionType.HasValue || FunctionModel.Instance.IsOpen((int)HideFunctionType.Value);
			bool flag2 = !num || (HideFunctionType.HasValue & flag);
			SetVisible(1, !flag2);
		}
	}

	private void PlaySequence(string sequenceName)
	{
		SequencePlayer.StopPrevSequence(needEvent: false, toLastFrame: true);
		SequencePlayer.PlaySequencePurely(sequenceName);
	}

	protected virtual void OnInitData()
	{
	}

	protected virtual void OnRefreshState(EHpStateType state)
	{
	}

	protected virtual void OnRefreshAttribute(float percent, EHpStateType state)
	{
	}
}
