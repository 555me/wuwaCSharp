using System;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public abstract class CommonTabItemBase : UiPanelBase, IGridProxy<CommonTabItemData>
{
	protected CommonTabItemData? CurrentData;

	private bool AllowForceSwitch;

	protected Action<int>? SelectedCallBack;

	private Func<int, bool, bool>? CanExecuteChangeFunction;

	public IScrollViewDelegate<IGridProxy<CommonTabItemData>, CommonTabItemData>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	public CommonTabItemBase()
	{
	}

	public virtual void Refresh(CommonTabItemData data, bool isSelected, int gridIndex)
	{
		CurrentData = data;
		OnRefresh(data, isSelected, gridIndex);
	}

	protected virtual void OnRefresh(CommonTabItemData data, bool isSelected, int gridIndex)
	{
	}

	public virtual void Clear()
	{
		OnClear();
	}

	protected virtual void OnClear()
	{
	}

	public virtual void OnSelected(bool fireEvent)
	{
	}

	public virtual void OnDeselected(bool fireEvent)
	{
	}

	public void CreateThenShowByActor(AActor actor)
	{
		CreateThenShowByActor(actor, null);
	}

	public UniTask CreateThenShowByActorAsync(AActor actor)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		return CreateThenShowByActorAsync(actor, null, false);
	}

	public UniTask CreateByActorAsync(AActor actor)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		return CreateByActorAsync(actor, null, false);
	}

	public virtual object GetKey(CommonTabItemData data, int gridIndex)
	{
		return GridIndex;
	}

	public virtual void InitTabItem()
	{
	}

	protected override void OnStart()
	{
		GetTabToggle().CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
	}

	private bool CanExecuteChange()
	{
		if (CanExecuteChangeFunction != null)
		{
			bool result = CanExecuteChangeFunction(GridIndex, AllowForceSwitch);
			AllowForceSwitch = false;
			return result;
		}
		return true;
	}

	public void SetSelectedCallBack(Action<int> callback)
	{
		SelectedCallBack = callback;
	}

	public void SetCanExecuteChange(Func<int, bool, bool> callback)
	{
		CanExecuteChangeFunction = callback;
	}

	public void UpdateTabIcon(string iconPath)
	{
		OnUpdateTabIcon(iconPath);
	}

	public void SetForceSwitch(EToggleState state, bool bFire = false)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		AllowForceSwitch = true;
		SetToggleState(state, bFire);
	}

	public void SetToggleState(EToggleState state, bool bFire = false)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		OnSetToggleState(state, bFire);
	}

	protected abstract void OnUpdateTabIcon(string iconPath);

	protected abstract void OnSetToggleState(EToggleState state, bool bFire);

	protected abstract UUIExtendToggle GetTabToggle();
}
