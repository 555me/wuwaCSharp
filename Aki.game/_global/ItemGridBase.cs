using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class ItemGridBase : UiPanelBase
{
	protected object? Data;

	private readonly Dictionary<Type, ItemGridComponent> ComponentMap = new Dictionary<Type, ItemGridComponent>();

	private readonly HashSet<ItemGridComponent> LoadingComponentSet = new HashSet<ItemGridComponent>();

	private readonly HashSet<ItemGridComponent> VisibleComponents = new HashSet<ItemGridComponent>();

	private readonly List<ItemGridComponent> UnderTextComponentList = new List<ItemGridComponent>();

	private readonly List<ItemGridComponent> BottomComponentList = new List<ItemGridComponent>();

	private readonly List<ItemGridComponent> TopComponentList = new List<ItemGridComponent>();

	private UUIItem? TopAdditionItem;

	private UUIItem? BottomAdditionItem;

	private UUIItem? UnderTextAdditionItem;

	protected LongPressButtonItem LongPressButton = new LongPressButtonItem();

	public bool IsHover;

	protected bool IsSelected;

	protected bool IsForceSelected;

	private bool IsExtendToggleEnable = true;

	protected bool IsAnyComponentLoading;

	protected bool UseFixedAsync;

	public Action? AllComponentLoadedCallback;

	private Action<MediumItemGridExtendCallback>? OnExtendToggleStateChangedCallback;

	private Action<MediumItemGridExtendCallback>? OnExtendTogglePressCallback;

	private Action<MediumItemGridExtendCallback>? OnExtendToggleReleaseCallback;

	private Action<MediumItemGridExtendCallback>? OnExtendToggleClickedCallback;

	private Func<object?, bool, EToggleState, bool>? OnCanExecuteChangeCallback;

	private Action<bool, ItemGridBase, object?>? OnLongPressActiveCallback;

	private Func<ItemGridBase, object?, bool>? CanItemLongPressCallback;

	public void Initialize(AActor? rootActor = null)
	{
		if (rootActor != null)
		{
			CreateThenShowByActor(rootActor);
		}
	}

	protected override void OnStartImplement()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		TopAdditionItem = OnSetTopAdditionItem();
		BottomAdditionItem = OnSetBottomAdditionItem();
		UnderTextAdditionItem = OnSetUnderTextAdditionItem();
		LongPressButton.Initialize(OneOf<UUIButtonComponent, UUIExtendToggle>.op_Implicit(GetItemGridExtendToggle()), OnLongPressActivate, ExtendTogglePress, ExtendToggleRelease);
		LongPressButton.SetTickConditionDelegate(CanItemLongPressClick);
		AddEvents();
	}

	protected override void OnBeforeDestroyImplement()
	{
		TopAdditionItem = null;
		BottomAdditionItem = null;
		UnderTextAdditionItem = null;
		UnderTextComponentList.Clear();
		BottomComponentList.Clear();
		TopComponentList.Clear();
		LongPressButton?.Clear();
		LongPressButton = null;
		IsAnyComponentLoading = false;
		UnBindOnExtendTogglePress();
		UnBindOnExtendToggleRelease();
		UnBindOnExtendToggleStateChanged();
		UnBindOnExtendToggleClicked();
		UnBindOnCanExecuteChange();
		UnBindLongPress();
		UnBindComponentEvents();
		ClearVisibleComponent();
		ClearItemGridComponents();
		RemoveEvents();
	}

	protected virtual UUIItem? OnSetUnderTextAdditionItem()
	{
		Log.Instance.Error((ELogModule)51, (ELogAuthor)76, "没有实现OnSetUnderTextAdditionItem", default(ReadOnlySpan<(string, object)>));
		return null;
	}

	protected virtual UUIItem? OnSetBottomAdditionItem()
	{
		Log.Instance.Error((ELogModule)51, (ELogAuthor)38, "没有实现OnSetBottomAdditionItem", default(ReadOnlySpan<(string, object)>));
		return null;
	}

	protected virtual UUIItem? OnSetTopAdditionItem()
	{
		Log.Instance.Error((ELogModule)51, (ELogAuthor)38, "没有实现OnSetBottomAdditionItem", default(ReadOnlySpan<(string, object)>));
		return null;
	}

	public virtual UUIExtendToggle? GetItemGridExtendToggle()
	{
		Log.Instance.Error((ELogModule)51, (ELogAuthor)38, "没有实现GetItemGridExtendToggle", default(ReadOnlySpan<(string, object)>));
		return null;
	}

	protected void AddEvents()
	{
		UUIExtendToggle itemGridExtendToggle = GetItemGridExtendToggle();
		if (itemGridExtendToggle == null)
		{
			Log.Instance.Error((ELogModule)51, (ELogAuthor)64, GetType().Name + "::GetItemGridExtendToggle return empty UUIExtendToggle!", default(ReadOnlySpan<(string, object)>));
			return;
		}
		itemGridExtendToggle.OnStateChange.Add((Action<EToggleState>)ExtendToggleStateChanged);
		itemGridExtendToggle.CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
		itemGridExtendToggle.OnHover.Add((Action)ExtendToggleHover);
		itemGridExtendToggle.OnUnHover.Add((Action)ExtendToggleUnHover);
		OnAddEvents();
	}

	protected void RemoveEvents()
	{
		UUIExtendToggle itemGridExtendToggle = GetItemGridExtendToggle();
		if (itemGridExtendToggle == null)
		{
			Log.Instance.Error((ELogModule)51, (ELogAuthor)64, GetType().Name + "::GetItemGridExtendToggle return empty UUIExtendToggle!", default(ReadOnlySpan<(string, object)>));
			return;
		}
		itemGridExtendToggle.OnStateChange.Remove((Action<EToggleState>)ExtendToggleStateChanged);
		((FScriptDelegate)itemGridExtendToggle.CanExecuteChange).Unbind();
		itemGridExtendToggle.OnHover.Remove((Action)ExtendToggleHover);
		itemGridExtendToggle.OnUnHover.Remove((Action)ExtendToggleUnHover);
		OnRemoveEvents();
	}

	protected virtual void UnBindComponentEvents()
	{
	}

	protected virtual void OnAddEvents()
	{
	}

	protected virtual void OnRemoveEvents()
	{
	}

	private void ExtendTogglePress()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		OnExtendTogglePress();
		if (OnExtendTogglePressCallback != null)
		{
			MediumItemGridExtendCallback obj = new MediumItemGridExtendCallback
			{
				MediumItemGrid = this,
				State = GetItemGridExtendToggle().GetToggleState(),
				Data = Data
			};
			OnExtendTogglePressCallback(obj);
		}
	}

	protected virtual void OnExtendTogglePress()
	{
	}

	private void ExtendToggleRelease()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		OnExtendToggleRelease();
		if (OnExtendToggleReleaseCallback != null)
		{
			MediumItemGridExtendCallback obj = new MediumItemGridExtendCallback
			{
				MediumItemGrid = this,
				State = GetItemGridExtendToggle().GetToggleState(),
				Data = Data
			};
			OnExtendToggleReleaseCallback(obj);
		}
		OnExtendToggleClicked();
		if (OnExtendToggleClickedCallback != null)
		{
			MediumItemGridExtendCallback obj2 = new MediumItemGridExtendCallback
			{
				MediumItemGrid = this,
				State = GetItemGridExtendToggle().GetToggleState(),
				Data = Data
			};
			OnExtendToggleClickedCallback(obj2);
		}
	}

	protected virtual void OnExtendToggleRelease()
	{
	}

	protected virtual void OnExtendToggleClicked()
	{
	}

	private void ExtendToggleStateChanged(EToggleState state)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		OnExtendToggleStateChanged(state);
		if (OnExtendToggleStateChangedCallback != null)
		{
			MediumItemGridExtendCallback obj = new MediumItemGridExtendCallback
			{
				MediumItemGrid = this,
				State = state,
				Data = Data
			};
			OnExtendToggleStateChangedCallback(obj);
		}
	}

	protected virtual void OnExtendToggleStateChanged(EToggleState state)
	{
	}

	private bool CanExecuteChange()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (OnCanExecuteChangeCallback != null)
		{
			return OnCanExecuteChangeCallback(Data, IsForceSelected, GetItemGridExtendToggle().GetToggleState());
		}
		return OnCanExecuteChange();
	}

	protected virtual bool OnCanExecuteChange()
	{
		return true;
	}

	private void ExtendToggleHover()
	{
		IsHover = true;
	}

	private void ExtendToggleUnHover()
	{
		IsHover = false;
	}

	public virtual void SetSelected(bool bSelected, bool bForce = false)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle itemGridExtendToggle = GetItemGridExtendToggle();
		if (bSelected)
		{
			if (bForce)
			{
				itemGridExtendToggle.SetToggleStateForce((EToggleState)1, false, false, false);
			}
			else
			{
				itemGridExtendToggle.SetToggleState((EToggleState)1, false, false, false);
			}
		}
		else if (bForce)
		{
			itemGridExtendToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
		else
		{
			itemGridExtendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		IsSelected = bSelected;
		IsForceSelected = bForce;
	}

	public void SetExtendToggleEnable(bool bEnable, bool bForce = false)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (IsExtendToggleEnable != bEnable || bForce)
		{
			IsExtendToggleEnable = bEnable;
			UUIExtendToggle itemGridExtendToggle = GetItemGridExtendToggle();
			if (bEnable)
			{
				SetSelected(IsSelected, bForce);
			}
			else
			{
				itemGridExtendToggle.SetToggleState((EToggleState)2, false, false, false);
			}
		}
	}

	public void BindOnExtendTogglePress(Action<MediumItemGridExtendCallback> onItemButtonPress)
	{
		OnExtendTogglePressCallback = onItemButtonPress;
	}

	public void UnBindOnExtendTogglePress()
	{
		OnExtendTogglePressCallback = null;
	}

	public void BindOnExtendToggleRelease(Action<MediumItemGridExtendCallback> onItemButtonRelease)
	{
		OnExtendToggleReleaseCallback = onItemButtonRelease;
	}

	public void UnBindOnExtendToggleRelease()
	{
		OnExtendToggleReleaseCallback = null;
	}

	public void BindOnExtendToggleStateChanged(Action<MediumItemGridExtendCallback> onItemButtonClicked)
	{
		OnExtendToggleStateChangedCallback = onItemButtonClicked;
	}

	public void UnBindOnExtendToggleStateChanged()
	{
		OnExtendToggleStateChangedCallback = null;
	}

	public void BindOnExtendToggleClicked(Action<MediumItemGridExtendCallback> onExtendToggleClickedCallback)
	{
		OnExtendToggleClickedCallback = onExtendToggleClickedCallback;
	}

	public void UnBindOnExtendToggleClicked()
	{
		OnExtendToggleClickedCallback = null;
	}

	public void BindOnCanExecuteChange(Func<object?, bool, EToggleState, bool> onCanExecuteChange)
	{
		OnCanExecuteChangeCallback = onCanExecuteChange;
	}

	public void UnBindOnCanExecuteChange()
	{
		OnCanExecuteChangeCallback = null;
	}

	public void BindLongPress(LongPressButtonItem.ELongPressConfigId longPressConfigId, Action<bool, ItemGridBase, object?> callback, Func<ItemGridBase, object?, bool>? canLongPressCallBack = null)
	{
		LongPressButton.Deactivate();
		LongPressButton.Activate(longPressConfigId);
		OnLongPressActiveCallback = callback;
		CanItemLongPressCallback = canLongPressCallBack;
	}

	public void UnBindLongPress()
	{
		OnLongPressActiveCallback = null;
		CanItemLongPressCallback = null;
	}

	protected void OnLongPressActivate(bool isShortPress)
	{
		if (OnLongPressActiveCallback != null)
		{
			OnLongPressActiveCallback(isShortPress, this, Data);
		}
	}

	protected bool CanItemLongPressClick()
	{
		if (CanItemLongPressCallback == null)
		{
			return true;
		}
		return CanItemLongPressCallback(this, Data);
	}

	protected ItemGridComponent? RefreshComponent(Type gridClass, bool? bNewIfNull, object? @params = null)
	{
		ItemGridComponent itemGridComponent = GetItemGridComponent(gridClass);
		if (@params == null)
		{
			itemGridComponent?.SetActive(visibility: false);
			if (itemGridComponent != null)
			{
				VisibleComponents.Remove(itemGridComponent);
			}
			return itemGridComponent;
		}
		if (itemGridComponent == null && bNewIfNull == true)
		{
			itemGridComponent = AddItemGridComponent(gridClass);
		}
		if (itemGridComponent != null)
		{
			itemGridComponent.Refresh(@params);
			AddToComponentList(itemGridComponent);
			if (!UseFixedAsync && !itemGridComponent.IsCreating)
			{
				HandleVisibleComponents(itemGridComponent);
			}
		}
		return itemGridComponent;
	}

	private void HandleVisibleComponents(ItemGridComponent component)
	{
		if (component.IsShowOrShowing)
		{
			VisibleComponents.Add(component);
		}
		else
		{
			VisibleComponents.Remove(component);
		}
	}

	protected void SetComponentVisible(ItemGridComponent component, bool bVisible)
	{
		if (component != null)
		{
			if (bVisible)
			{
				VisibleComponents.Add(component);
			}
			else
			{
				VisibleComponents.Remove(component);
			}
			component.SetActive(bVisible);
		}
	}

	private ItemGridComponent AddItemGridComponent(Type gridClass)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		if (ComponentMap.TryGetValue(gridClass, out ItemGridComponent value))
		{
			return value;
		}
		value = (ItemGridComponent)Activator.CreateInstance(gridClass);
		switch (value.GetLayoutLevel())
		{
		case EItemGridComponentLayoutLevel.Top:
			value.Initialize(TopAdditionItem, UseFixedAsync);
			break;
		case EItemGridComponentLayoutLevel.Bottom:
			value.Initialize(BottomAdditionItem, UseFixedAsync);
			break;
		case EItemGridComponentLayoutLevel.UnderText:
			value.Initialize(UnderTextAdditionItem, UseFixedAsync);
			break;
		}
		if (UseFixedAsync)
		{
			value.OnComponentVisibleChanged = OnComponentVisibleChanged;
		}
		ComponentMap[gridClass] = value;
		LoadingComponentSet.Add(value);
		IsAnyComponentLoading = true;
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<ItemGridComponent>(value.Load(), (Action<ItemGridComponent>)OnLoadComponentCompleted));
		return value;
	}

	private void OnComponentVisibleChanged(ItemGridComponent component, bool bVisible)
	{
		if (bVisible)
		{
			VisibleComponents.Add(component);
		}
		else
		{
			VisibleComponents.Remove(component);
		}
	}

	private void OnLoadComponentCompleted(ItemGridComponent? component)
	{
		if (!UseFixedAsync)
		{
			HandleVisibleComponents(component);
		}
		LoadingComponentSet.Remove(component);
		if (LoadingComponentSet.Count <= 0)
		{
			IsAnyComponentLoading = false;
			RefreshComponentVisible();
			RefreshComponentHierarchyIndex();
			AllComponentLoadedCallback?.Invoke();
		}
	}

	protected void RefreshComponentVisible()
	{
		if (UseFixedAsync && IsAnyComponentLoading)
		{
			return;
		}
		foreach (ItemGridComponent value in ComponentMap.Values)
		{
			if (!VisibleComponents.Contains(value))
			{
				value.SetActive(visibility: false);
			}
		}
	}

	protected void ClearVisibleComponent()
	{
		if (UseFixedAsync && IsAnyComponentLoading)
		{
			foreach (ItemGridComponent value in ComponentMap.Values)
			{
				if (value.InAsyncLoading())
				{
					value.Refresh();
				}
			}
		}
		VisibleComponents.Clear();
	}

	private void AddToComponentList(ItemGridComponent component)
	{
		switch (component.GetLayoutLevel())
		{
		case EItemGridComponentLayoutLevel.Top:
			TopComponentList.Add(component);
			break;
		case EItemGridComponentLayoutLevel.Bottom:
			BottomComponentList.Add(component);
			break;
		case EItemGridComponentLayoutLevel.UnderText:
			UnderTextComponentList.Add(component);
			break;
		}
	}

	protected void ClearComponentList()
	{
		UnderTextComponentList.Clear();
		BottomComponentList.Clear();
		TopComponentList.Clear();
	}

	protected void RefreshComponentHierarchyIndex()
	{
		if (!IsAnyComponentLoading)
		{
			for (int i = 0; i < TopComponentList.Count; i++)
			{
				TopComponentList[i].SetHierarchyIndex(i);
			}
			for (int j = 0; j < BottomComponentList.Count; j++)
			{
				BottomComponentList[j].SetHierarchyIndex(j);
			}
			for (int k = 0; k < UnderTextComponentList.Count; k++)
			{
				UnderTextComponentList[k].SetHierarchyIndex(k);
			}
		}
	}

	protected T? GetItemGridComponent<T>(Type ctor) where T : ItemGridComponent
	{
		if (ComponentMap.TryGetValue(ctor, out ItemGridComponent value))
		{
			return value as T;
		}
		return null;
	}

	protected ItemGridComponent? GetItemGridComponent(Type ctor)
	{
		ComponentMap.TryGetValue(ctor, out ItemGridComponent value);
		return value;
	}

	protected void HiddenAllItemGridComponents()
	{
		foreach (ItemGridComponent value in ComponentMap.Values)
		{
			value.SetActive(visibility: false);
		}
	}

	protected void SetItemGridComponentVisible(Type ctor, bool bVisible)
	{
		if (ComponentMap.TryGetValue(ctor, out ItemGridComponent value))
		{
			value.SetActive(bVisible);
		}
	}

	protected void ClearItemGridComponents()
	{
		ComponentMap.Clear();
		LoadingComponentSet.Clear();
		ClearComponentList();
	}

	public void SetToggleInteractive(bool state)
	{
		((UUISelectableComponent)GetItemGridExtendToggle()).SetSelfInteractive(state);
	}

	public void SetUseFixedAsync(bool bUseFixedAsync)
	{
		UseFixedAsync = bUseFixedAsync;
	}
}
