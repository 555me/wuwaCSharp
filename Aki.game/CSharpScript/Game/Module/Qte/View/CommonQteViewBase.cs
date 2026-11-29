using System;
using AkiClient.Game.Aki.Data.Qte;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Qte.View;

public abstract class CommonQteViewBase : UiTickViewBase
{
	protected CommonQteViewBase(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	public abstract void SetQteContext(CommonQteContextBase context);

	public abstract void PlayQteStart();

	public abstract void OnInputTest();
}
public abstract class CommonQteViewBase<TContextType>(UiViewInfo viewInfo) : CommonQteViewBase(viewInfo) where TContextType : CommonQteContextBase
{
	protected bool IsMobile;

	protected bool IsQteActive;

	protected bool IsQtePlayStart;

	protected bool IsQteStart;

	protected bool IsQteEnd;

	protected bool IsQteInteractive;

	protected bool IsQtePause;

	protected bool HasBindAction;

	protected string QteAction = "";

	protected int QteHandle = -1;

	protected TContextType? CommonQteContext;

	protected float LoopDuration;

	protected bool IsShowBorder;

	protected bool IsBindEvents;

	protected override void OnRegisterComponent()
	{
		IsMobile = Info.Instance.IsInTouch();
	}

	protected override void OnStart()
	{
		UUIItem floatUnit = UiLayer.Instance.GetFloatUnit(ELayerType.BattleFloat, 2);
		if (floatUnit != null)
		{
			SetParentUiItem(floatUnit);
		}
	}

	protected override void OnBeforeDestroy()
	{
		UnbindEvents();
		UnbindAction();
		if (!IsQteEnd)
		{
			TContextType? commonQteContext = CommonQteContext;
			if (commonQteContext != null && commonQteContext.IsActive())
			{
				CommonQteController.Instance.StopQte(CommonQteContext.HandleId);
			}
		}
		CommonQteContext = null;
		QteHandle = -1;
		QteAction = "";
	}

	protected void BindAction()
	{
		if (HasBindAction)
		{
			return;
		}
		HasBindAction = true;
		if (!IsMobile && IsUseBaseAction() && !string.IsNullOrEmpty(QteAction))
		{
			InputDistributeController.Instance.BindActionIgnoreLimit(QteAction, OnInputCallback);
			if (QteAction == "幻象1")
			{
				InputDistributeController.Instance.BindActionIgnoreLimit("通用交互", OnInputInteract);
			}
		}
		OnBindAction();
	}

	protected void UnbindAction()
	{
		if (!HasBindAction)
		{
			return;
		}
		HasBindAction = false;
		if (!IsMobile && IsUseBaseAction() && !string.IsNullOrEmpty(QteAction))
		{
			InputDistributeController.Instance.UnBindActionIgnoreLimit(QteAction, OnInputCallback);
			if (QteAction == "幻象1")
			{
				InputDistributeController.Instance.UnBindActionIgnoreLimit("通用交互", OnInputInteract);
			}
		}
		OnUnbindAction();
	}

	protected virtual void OnBindAction()
	{
	}

	protected virtual void OnUnbindAction()
	{
	}

	protected virtual bool IsUseBaseAction()
	{
		return true;
	}

	protected void OnInputCallback(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		if (IsValidInput())
		{
			switch (actionType)
			{
			case InputDistributeDefine.EActionType.Press:
				OnInputPress();
				break;
			case InputDistributeDefine.EActionType.Release:
				OnInputRelease();
				break;
			}
		}
	}

	private void OnInputInteract(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		if (!Info.Instance.IsInGamepad())
		{
			return;
		}
		SkillButtonUiModel instance = SkillButtonUiModel.Instance;
		if (instance != null && instance.GamepadData?.SwitchInteractData.IsSwitchInteractOpen == true)
		{
			SkillButtonUiModel instance2 = SkillButtonUiModel.Instance;
			if (instance2 != null && instance2.GamepadData?.SwitchInteractData.State == EGamepadSwitchInteractState.Explore && QteAction == "幻象1")
			{
				OnInputCallback(QteAction, actionType, inputIdentification);
			}
		}
	}

	protected virtual void OnInputPress()
	{
	}

	protected virtual void OnInputRelease()
	{
	}

	public override void OnInputTest()
	{
		OnInputPress();
	}

	protected override void OnAfterShow()
	{
		base.OnAfterShow();
		ResumeQte();
	}

	protected override void OnBeforeHide()
	{
		base.OnBeforeHide();
		PauseQte();
	}

	private void BindEvents()
	{
		if (!IsBindEvents)
		{
			IsBindEvents = true;
			EventSystem.Instance.Emit(EEventName.DisableCustomInputData, (string)ViewInfo.Name);
			BattleUiModel.Instance.ChildViewData.AddCallback(EBattleUiChild.PanelQTE, OnBattleUiVisibleChanged);
			EventSystem.Instance.Add(EEventName.TriggerUiTimeDilation, (Action)OnTriggerUiTimeDilation);
			EventSystem.Instance.Add(EEventName.CommonQteEnd, (Delegate)new Action<int?>(OnCommonQteEnd));
		}
	}

	private void UnbindEvents()
	{
		if (IsBindEvents)
		{
			IsBindEvents = false;
			EventSystem.Instance.Emit(EEventName.EnableCacheCustomInputData, (string)ViewInfo.Name);
			BattleUiModel.Instance.ChildViewData.RemoveCallback(EBattleUiChild.PanelQTE, OnBattleUiVisibleChanged);
			EventSystem.Instance.Remove(EEventName.TriggerUiTimeDilation, (Action)OnTriggerUiTimeDilation);
			EventSystem.Instance.Remove(EEventName.CommonQteEnd, (Delegate)new Action<int?>(OnCommonQteEnd));
		}
	}

	private void OnCommonQteEnd(int? handleId)
	{
		if (QteHandle == handleId)
		{
			HandleQteEnd();
		}
	}

	private void OnBattleUiVisibleChanged()
	{
		if (CommonQteContext != null && CommonQteContext.Source == EQteSource.Battle)
		{
			bool childVisible = BattleUiModel.Instance.ChildViewData.GetChildVisible(EBattleUiChild.PanelQTE);
			if (GetActive() != childVisible)
			{
				SetActive(childVisible);
			}
		}
	}

	private void OnTriggerUiTimeDilation()
	{
		if (!IsQteEnd && !CommonQteController.Instance.IsSelfTriggeringTimeDilationChange())
		{
			if (Time.Instance.TimeDilation == 0f)
			{
				PauseQte();
			}
			else
			{
				ResumeQte(delay: true);
			}
		}
	}

	protected void PauseQte()
	{
		if (!IsQtePause && !IsQteEnd)
		{
			IsQtePause = true;
			if (IsQteActive)
			{
				OnQtePause();
			}
		}
	}

	protected void ResumeQte(bool delay = false)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected Obj, but got Unknown
		if (!IsQtePause || IsQteEnd)
		{
			return;
		}
		IsQtePause = false;
		if (!IsQteActive)
		{
			return;
		}
		if (delay)
		{
			TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				UUIItem? rootItem = RootItem;
				if (rootItem != null && ((UnrealObject)rootItem).IsValid())
				{
					OnQteResume();
				}
			}), (Stat)null, (string)null);
		}
		else
		{
			OnQteResume();
		}
	}

	protected virtual void OnQtePause()
	{
		UnbindAction();
		if (CommonQteContext != null)
		{
			CommonQteController.Instance.PauseQte(CommonQteContext.HandleId);
		}
	}

	protected virtual void OnQteResume()
	{
		if (IsQteActive)
		{
			BindAction();
		}
		if (CommonQteContext != null)
		{
			CommonQteController.Instance.ResumeQte(CommonQteContext.HandleId);
		}
		if (!IsQtePlayStart)
		{
			PlayQteStart();
		}
	}

	protected void HandleQteEnd()
	{
		if (!IsQteEnd)
		{
			IsQteEnd = true;
			OnHandleQteEnd();
			UnbindAction();
		}
	}

	protected virtual void OnHandleQteEnd()
	{
	}

	protected bool IsValidInput()
	{
		if (!IsQteInteractive || IsQteEnd || IsQtePause)
		{
			return false;
		}
		return true;
	}

	public override void SetQteContext(CommonQteContextBase context)
	{
		if (IsContextMatched(context))
		{
			QteHandle = context.HandleId;
			CommonQteContext = (TContextType)context;
			string action = context.GetAction();
			if (!string.IsNullOrEmpty(action))
			{
				QteAction = action;
				OnRefreshActionUi(action);
			}
			LoopDuration = (float)Math.Max(0.0, (double)context.Duration * TimeUtil.Instance.Millisecond);
			IsQteInteractive = false;
			IsShowBorder = false;
			object uiConfig = context.GetUiConfig();
			if (uiConfig != null)
			{
				ApplyBaseUiConfig(uiConfig);
			}
			TryApplyQteUiConfig(uiConfig);
			TryApplyQteIcon(context);
			RefreshUiOffset();
			SetQteActive(context);
			PlayQteStart();
		}
	}

	private void ApplyBaseUiConfig(object uiConfig)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		bool isQteInteractive;
		if (uiConfig is SCommonQte_SingleClick sCommonQte_SingleClick)
		{
			isQteInteractive = sCommonQte_SingleClick.InteractiveTiming == TEnumAsByte<ECommonQteInteractiveTiming>.op_Implicit(ECommonQteInteractiveTiming.始终);
		}
		else if (uiConfig is SCommonQte_ContinuousClick sCommonQte_ContinuousClick)
		{
			isQteInteractive = sCommonQte_ContinuousClick.InteractiveTiming == TEnumAsByte<ECommonQteInteractiveTiming>.op_Implicit(ECommonQteInteractiveTiming.始终);
		}
		else
		{
			isQteInteractive = ((uiConfig is SCommonQte_LongPress sCommonQte_LongPress) ? (sCommonQte_LongPress.InteractiveTiming == TEnumAsByte<ECommonQteInteractiveTiming>.op_Implicit(ECommonQteInteractiveTiming.始终)) : (uiConfig is SCommonQte_Drag sCommonQte_Drag && sCommonQte_Drag.InteractiveTiming == TEnumAsByte<ECommonQteInteractiveTiming>.op_Implicit(ECommonQteInteractiveTiming.始终)));
		}
		IsQteInteractive = isQteInteractive;
		isQteInteractive = ((uiConfig is SCommonQte_SingleClick sCommonQte_SingleClick2) ? sCommonQte_SingleClick2.IsShowBorder : (uiConfig is SCommonQte_ContinuousClick sCommonQte_ContinuousClick2 && sCommonQte_ContinuousClick2.IsShowBorder));
		IsShowBorder = isQteInteractive;
	}

	protected virtual bool IsContextMatched(CommonQteContextBase context)
	{
		return context is TContextType;
	}

	protected virtual void OnRefreshActionUi(string action)
	{
	}

	protected virtual void TryApplyQteUiConfig(object? uiConfig)
	{
	}

	protected virtual void TryApplyQteIcon(CommonQteContextBase context)
	{
		ULGUITexturePackerSpriteData val = context.Resource?.Icon;
		if (val != null)
		{
			OnRefreshIcon(val);
		}
	}

	protected virtual void OnRefreshIcon(ULGUITexturePackerSpriteData sprite)
	{
	}

	protected void SetQteActive(CommonQteContextBase context)
	{
		IsQteActive = true;
		if (context.Source == EQteSource.CG)
		{
			UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.VideoView);
			if (viewByName != null)
			{
				UUIItem rootItem = viewByName.GetRootItem();
				if (rootItem != null)
				{
					GetRootItem().SetUIParent(rootItem, false);
				}
			}
		}
		else if (context.Source == EQteSource.Battle)
		{
			bool childVisible = BattleUiModel.Instance.ChildViewData.GetChildVisible(EBattleUiChild.PanelQTE);
			if (GetActive() != childVisible)
			{
				SetActive(childVisible);
			}
			if (!childVisible || Time.Instance.TimeDilation == 0f)
			{
				PauseQte();
			}
		}
		else if (context.Source == EQteSource.Level && Time.Instance.TimeDilation == 0f)
		{
			PauseQte();
		}
		BindEvents();
		if (!IsQtePause)
		{
			BindAction();
		}
	}

	public override void PlayQteStart()
	{
		Log.Instance.Info((ELogModule)200, (ELogAuthor)68, "[CommonQteViewBase] PlayQteStart", default(ReadOnlySpan<(string, object)>));
		if (IsQtePlayStart || !IsQteActive || IsQteEnd || IsQtePause || CommonQteContext == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("IsQtePlayStart", IsQtePlayStart);
			buffer[1] = ("IsQteActive", IsQteActive);
			buffer[2] = ("IsQteEnd", IsQteEnd);
			buffer[3] = ("IsQtePause", IsQtePause);
			buffer[4] = ("CommonQteContext", CommonQteContext?.HandleId);
			instance.Info((ELogModule)200, (ELogAuthor)68, "[CommonQteViewBase] PlayQteStart Failed", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			IsQtePlayStart = true;
			OnPlayQteStart();
			CommonQteController.Instance.SetExpiredTimer(CommonQteContext);
		}
	}

	protected virtual void OnPlayQteStart()
	{
	}

	protected override void OnTick(float delta)
	{
		if (!IsQteStart || IsQteEnd || IsQtePause)
		{
			return;
		}
		if (CommonQteContext == null || CommonQteContext.IsInvalid())
		{
			HandleQteEnd();
			return;
		}
		CommonQteContext.UpdateTime(delta);
		if (CommonQteContext != null)
		{
			OnTickQteView(delta);
		}
		CommonQteModel instance = CommonQteModel.Instance;
		if (instance != null && instance.IsRefreshMode)
		{
			RefreshUiOffset();
		}
	}

	protected virtual void OnTickQteView(float delta)
	{
	}

	protected virtual void RefreshUiOffset()
	{
	}
}
