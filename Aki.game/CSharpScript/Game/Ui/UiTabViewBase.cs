using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public abstract class UiTabViewBase : UiPanelBase
{
	private int TickId = -1;

	protected bool IsFirstShow = true;

	protected object? Params;

	private readonly Dictionary<Type, UiTabViewBehavior> TabBehaviorMap = new Dictionary<Type, UiTabViewBehavior>();

	protected List<TOperation> OperationList = new List<TOperation>();

	protected object? ExtraParams;

	public UiBehaviorLevelSequence? UiViewSequence;

	private EUiTabViewName? TabViewName;

	public void SetTabViewName(EUiTabViewName tabViewName)
	{
		TabViewName = tabViewName;
	}

	protected override void OnBeforeShowImplement()
	{
		if (TickId == -1)
		{
			TickId = TickSystem.Instance.Add((Action<float>)TickHandler, "TabViewTick", (ETickingGroup)0, true, 0, false).Id;
		}
		AddEventListener();
	}

	protected override void OnAfterHideImplement()
	{
		if (TickId != -1)
		{
			TickSystem.Instance.Remove(TickId);
			TickId = -1;
		}
		EventSystem.Instance.Emit(EEventName.CloseTabView, TabViewName.Value);
		RemoveEventListener();
	}

	protected virtual void AddEventListener()
	{
	}

	protected virtual void RemoveEventListener()
	{
	}

	protected override void OnBeforeCreateImplement()
	{
		UiViewSequence = new UiBehaviorLevelSequence(this);
		AddUiBehavior(UiViewSequence);
	}

	protected override void OnStartImplement()
	{
		InitBehavior();
		OnInitBehaviour();
		foreach (TOperation operation in OperationList)
		{
			operation();
		}
		OperationList.Clear();
		BeginBehavior();
	}

	private void TickHandler(float deltaTime)
	{
		OnTickUiTabViewBase(deltaTime);
	}

	public T AddUiTabViewBehavior<T>() where T : UiTabViewBehavior, new()
	{
		Type typeFromHandle = typeof(T);
		if (!TabBehaviorMap.TryGetValue(typeFromHandle, out UiTabViewBehavior value))
		{
			value = new T();
			TabBehaviorMap[typeFromHandle] = value;
		}
		else
		{
			Log.Instance.Error((ELogModule)42, (ELogAuthor)10, "功能模块添加重复,查看是否重复添加", default(ReadOnlySpan<(string, object)>));
		}
		return (T)value;
	}

	public T GetTabBehavior<T>() where T : UiTabViewBehavior
	{
		Type typeFromHandle = typeof(T);
		if (TabBehaviorMap.TryGetValue(typeFromHandle, out UiTabViewBehavior value))
		{
			return (T)value;
		}
		return null;
	}

	protected override void OnAfterShowImplement()
	{
		EventSystem.Instance.Emit(EEventName.OpenTabView, TabViewName, this);
	}

	private void InitBehavior()
	{
		foreach (UiTabViewBehavior value in TabBehaviorMap.Values)
		{
			value.Init();
		}
	}

	private void BeginBehavior()
	{
		foreach (UiTabViewBehavior value in TabBehaviorMap.Values)
		{
			value.Begin();
		}
	}

	private void ShowBehaviorFromView()
	{
		foreach (UiTabViewBehavior value in TabBehaviorMap.Values)
		{
			value.ShowFromView();
		}
	}

	private void ShowBehaviorFromToggle()
	{
		foreach (UiTabViewBehavior value in TabBehaviorMap.Values)
		{
			value.ShowFromToggle();
		}
	}

	private void HideBehavior()
	{
		foreach (UiTabViewBehavior value in TabBehaviorMap.Values)
		{
			value.Hide();
		}
	}

	private void DestroyBehavior()
	{
		foreach (UiTabViewBehavior value in TabBehaviorMap.Values)
		{
			value.Destroy();
		}
	}

	protected virtual void OnInitBehaviour()
	{
	}

	protected virtual void OnHideUiTabViewBase(bool fromToggle)
	{
	}

	protected virtual void OnTickUiTabViewBase(float deltaTime)
	{
	}

	protected virtual void OnShowUiTabViewFromToggle()
	{
	}

	protected virtual void OnShowUiTabViewFromView()
	{
	}

	public void ShowUiTabViewFromToggle()
	{
		Show();
		OnShowUiTabViewFromToggle();
		ShowBehaviorFromToggle();
		IsFirstShow = false;
	}

	public void ShowUiTabViewFromView()
	{
		Show();
		OnShowUiTabViewFromView();
		ShowBehaviorFromView();
		IsFirstShow = false;
	}

	public void HideUiTabView(bool fromToggle)
	{
		Hide();
		OnHideUiTabViewBase(fromToggle);
		HideBehavior();
	}

	protected override void OnBeforeDestroyImplement()
	{
		DestroyBehavior();
	}

	public void SetParams(object param)
	{
		Params = param;
	}

	public void SetExtraParams(object extraParams)
	{
		ExtraParams = extraParams;
	}

	public string GetViewName()
	{
		EUiTabViewName? tabViewName = TabViewName;
		if (!tabViewName.HasValue)
		{
			return null;
		}
		return tabViewName.GetValueOrDefault();
	}

	public void CancelAsyncLoad()
	{
		ClearUiPrefabLoadModule();
	}
}
