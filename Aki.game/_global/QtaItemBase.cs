using System;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.QuickTimeAction;
using CSharpScript.Game.Module.QuickTimeAction.Context;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class QtaItemBase : UiPanelBase
{
	protected int QtaHandle;

	protected bool IsMobile;

	protected bool IsQtaActive;

	protected bool IsQtaPlayStart;

	protected bool IsQtaStart;

	protected bool IsQtaEnd;

	protected bool CanInteractive;

	protected bool IsQtaPause;

	protected TimerHandle? TickTimer;

	protected int TickInterval = 20;

	protected BattleUiTweenAnimPlayer TweenAnimPlayer = new BattleUiTweenAnimPlayer();

	public virtual void SetPreloadQta(int qtaId)
	{
	}

	public virtual void SetQtaContext(QtaContextBase context)
	{
	}

	public void PlayQtaStart()
	{
		OnPlayQtaStart();
	}

	protected virtual void OnPlayQtaStart()
	{
	}

	protected override void OnRegisterComponent()
	{
		IsMobile = Info.Instance.IsInTouch();
	}

	protected override void OnStart()
	{
		UUIItem floatUnit = UiLayer.Instance.GetFloatUnit(ELayerType.BattleFloat, 2);
		if (floatUnit != null)
		{
			GetOriginalItem().SetUIParent(floatUnit, false);
		}
		EventSystem.Instance.Emit(EEventName.DisableCustomInputData, ((UnrealUObject)RootActor).GetName());
		BattleUiModel.Instance.ChildViewData.AddCallback(EBattleUiChild.PanelQta, OnBattleUiVisibleChanged);
		EventSystem.Instance.Add(EEventName.TriggerUiTimeDilation, (Action)OnTriggerUiTimeDilation);
		EventSystem.Instance.Add<int?>(EEventName.QtaEnd, OnQtaEnd);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Emit(EEventName.EnableCacheCustomInputData, ((UnrealUObject)RootActor).GetName());
		BattleUiModel.Instance.ChildViewData.RemoveCallback(EBattleUiChild.PanelQta, OnBattleUiVisibleChanged);
		EventSystem.Instance.Remove(EEventName.TriggerUiTimeDilation, (Action)OnTriggerUiTimeDilation);
		EventSystem.Instance.Remove(EEventName.QtaEnd, (Delegate)new Action<int?>(OnQtaEnd));
		ClearTickTimer();
	}

	protected override void OnAfterShow()
	{
		base.OnAfterShow();
		ResumeQta();
	}

	protected override void OnBeforeHide()
	{
		base.OnBeforeHide();
		PauseQta();
	}

	protected void InitTweenAnim(int itemId)
	{
		TweenAnimPlayer.InitTweenAnim(itemId, GetItem(itemId));
	}

	private void OnQtaEnd(int? handleId)
	{
		if (QtaHandle == handleId)
		{
			HandleQtaEnd();
		}
	}

	private void OnBattleUiVisibleChanged()
	{
		RefreshOnBattleUiVisibleChanged();
	}

	private void OnTriggerUiTimeDilation()
	{
		if (!IsQtaEnd)
		{
			if (Time.Instance.TimeDilation == 0f)
			{
				PauseQta();
			}
			else
			{
				ResumeQta(delay: true);
			}
		}
	}

	protected virtual void RefreshOnBattleUiVisibleChanged()
	{
	}

	public virtual void OnQtaMoment(EQtaMomentName moment)
	{
	}

	protected virtual void HandleQtaEnd()
	{
	}

	protected void Tick(float delta)
	{
		OnTick(delta);
	}

	protected virtual void OnTick(float delta)
	{
	}

	protected void PauseQta()
	{
		if (!IsQtaPause && !IsQtaEnd)
		{
			TimerHandle? tickTimer = TickTimer;
			if (tickTimer != null)
			{
				tickTimer.Pause();
			}
			IsQtaPause = true;
			if (IsQtaActive)
			{
				OnQtaPause();
			}
		}
	}

	protected void ResumeQta(bool delay = false)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		if (!IsQtaPause || IsQtaEnd)
		{
			return;
		}
		TimerHandle? tickTimer = TickTimer;
		if (tickTimer != null)
		{
			tickTimer.Resume();
		}
		IsQtaPause = false;
		if (!IsQtaActive)
		{
			return;
		}
		if (delay)
		{
			TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				UUIItem? originalItem = GetOriginalItem();
				if (originalItem != null && ((UnrealObject)originalItem).IsValid())
				{
					OnQtaResume();
				}
			}), (Stat)null, (string)null);
		}
		else
		{
			OnQtaResume();
		}
	}

	protected virtual void OnQtaPause()
	{
	}

	protected virtual void OnQtaResume()
	{
	}

	public bool IsValidInput()
	{
		if (!CanInteractive || IsQtaEnd || IsQtaPause)
		{
			return false;
		}
		return true;
	}

	protected void SetQtaActive(QtaContextBase context)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		IsQtaActive = true;
		ClearTickTimer();
		TickTimer = TimerSystem.Instance.Forever((TTimerAction)((float delta) =>
		{
			Tick(delta);
		}), (float)TickInterval, 1f, (Stat)null, (string)null, true);
		if (context.Source == EQtaSource.Battle)
		{
			if (!BattleUiModel.Instance.ChildViewData.GetChildVisible(EBattleUiChild.PanelQta))
			{
				PauseQta();
			}
			else if (Time.Instance.TimeDilation == 0f)
			{
				PauseQta();
			}
		}
	}

	protected void ClearTickTimer()
	{
		if (TickTimer != null)
		{
			TimerSystem.Instance.Remove(TickTimer);
			TickTimer = null;
		}
	}
}
