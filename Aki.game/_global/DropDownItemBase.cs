using System;
using CSharpScript.Game.Ui;
using UnrealEngine;

public abstract class DropDownItemBase : UiPanelBase
{
	protected int Index;

	private Action<int>? ToggleFunction;

	private Func<int, bool>? CanExecuteFunction;

	protected DropDownItemBase(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnStartImplement()
	{
		UUIExtendToggle? dropDownToggle = GetDropDownToggle();
		((FMulticastScriptDelegate)dropDownToggle.OnStateChange).Clear();
		((FScriptDelegate)dropDownToggle.CanExecuteChange).Unbind();
		dropDownToggle.OnStateChange.Add((Action<EToggleState>)OnToggleFunction);
		dropDownToggle.CanExecuteChange.Bind((Func<bool>)OnCanExecuteChange);
	}

	private void OnToggleFunction(EToggleState state)
	{
		ToggleFunction?.Invoke(Index);
	}

	private bool OnCanExecuteChange()
	{
		return CanExecuteFunction?.Invoke(Index) ?? false;
	}

	protected override void OnBeforeDestroyImplement()
	{
		UUIExtendToggle? dropDownToggle = GetDropDownToggle();
		((FMulticastScriptDelegate)dropDownToggle.OnStateChange).Clear();
		((FScriptDelegate)dropDownToggle.CanExecuteChange).Unbind();
	}

	public void SetToggleFunction(Action<int> callback)
	{
		ToggleFunction = callback;
	}

	public void SetCanExecuteFunction(Func<int, bool> callback)
	{
		CanExecuteFunction = callback;
	}

	public void SetToggle(bool bSelected)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(bSelected ? 1 : 0);
		GetDropDownToggle().SetToggleState(val, bSelected, false, false);
	}

	public void SetToggleForce(bool bSelected)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(bSelected ? 1 : 0);
		GetDropDownToggle().SetToggleStateForce(val, bSelected, false, false);
	}

	protected abstract UUIExtendToggle? GetDropDownToggle();
}
public abstract class DropDownItemBase<TData> : DropDownItemBase
{
	protected DropDownItemBase(UUIItem uiItem)
		: base(uiItem)
	{
	}

	public void ShowDropDownItemBase(TData data, int index)
	{
		Index = index;
		OnShowDropDownItemBase(data);
	}

	protected abstract void OnShowDropDownItemBase(TData data);
}
