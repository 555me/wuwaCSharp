using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Interaction;

public abstract class InteractionLongPressButton : UiPanelBase
{
	private UUIButtonComponent? PressButton;

	private Action<bool>? OnPressCallback;

	private Entity? BoundEntity;

	protected abstract void ResolveComponents();

	protected abstract void SetProgress(float progress);

	protected virtual void RefreshKeyItem(string? actionName)
	{
	}

	protected virtual void HideKeyItem()
	{
	}

	protected virtual void PlayEnterSequence()
	{
	}

	protected override void OnStart()
	{
		ResolveComponents();
		SetProgress(0f);
		SetActive(visibility: false);
	}

	protected override void OnBeforeDestroy()
	{
		UUIButtonComponent? pressButton = PressButton;
		if (pressButton != null)
		{
			((FScriptDelegate)pressButton.OnPointDownCallBack).Unbind();
		}
		UUIButtonComponent? pressButton2 = PressButton;
		if (pressButton2 != null)
		{
			((FScriptDelegate)pressButton2.OnPointUpCallBack).Unbind();
		}
		UUIButtonComponent? pressButton3 = PressButton;
		if (pressButton3 != null)
		{
			((FScriptDelegate)pressButton3.OnPointExitCallBack).Unbind();
		}
		PressButton = null;
		OnPressCallback = null;
		UnbindEntity();
	}

	public void BindEntity(Entity? entity, string? actionName = null)
	{
		if (BoundEntity != entity)
		{
			UnbindEntity();
			if (entity != null && ((ObjectBase)entity).Valid)
			{
				BoundEntity = entity;
				EventSystem.Instance.AddWithTarget<float>(entity, EEventName.OnInteractionLongPressProgressChange, OnInteractionLongPressProgressChange);
				SetProgress(0f);
				RefreshKeyItem(actionName);
				SetActive(visibility: true);
				PlayEnterSequence();
			}
		}
	}

	public void UnbindEntity()
	{
		if (BoundEntity != null)
		{
			if (EventSystem.Instance.HasWithTarget<float>(BoundEntity, EEventName.OnInteractionLongPressProgressChange, OnInteractionLongPressProgressChange))
			{
				EventSystem.Instance.RemoveWithTarget<float>(BoundEntity, EEventName.OnInteractionLongPressProgressChange, OnInteractionLongPressProgressChange);
			}
			BoundEntity = null;
		}
		HideKeyItem();
		SetActive(visibility: false);
	}

	public void BindPress(Action<bool>? callback)
	{
		OnPressCallback = callback;
	}

	protected void SetupPressButton(UUIButtonComponent? button)
	{
		PressButton = button;
		UUIButtonComponent? pressButton = PressButton;
		if (pressButton != null)
		{
			((UUISelectableComponent)pressButton).SetSelfInteractive(true);
		}
		UUIButtonComponent? pressButton2 = PressButton;
		if (pressButton2 != null)
		{
			pressButton2.OnPointDownCallBack.Bind((Action)OnButtonPointDown);
		}
		UUIButtonComponent? pressButton3 = PressButton;
		if (pressButton3 != null)
		{
			pressButton3.OnPointUpCallBack.Bind((Action)OnButtonPointUp);
		}
		UUIButtonComponent? pressButton4 = PressButton;
		if (pressButton4 != null)
		{
			pressButton4.OnPointExitCallBack.Bind((Action)OnButtonPointUp);
		}
	}

	private void OnInteractionLongPressProgressChange(float progress)
	{
		SetProgress(progress);
	}

	private void OnButtonPointDown()
	{
		SetProgress(0f);
		OnPressCallback?.Invoke(obj: true);
	}

	private void OnButtonPointUp()
	{
		SetProgress(0f);
		OnPressCallback?.Invoke(obj: false);
	}
}
