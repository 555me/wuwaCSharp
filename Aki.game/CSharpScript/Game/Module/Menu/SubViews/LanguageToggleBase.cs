using System;
using System.Collections.Generic;
using System.Text;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.SubViews;

public class LanguageToggleBase : UiPanelBase
{
	protected readonly StringBuilder ProgressBuilder = new StringBuilder();

	protected int Index;

	protected bool PreToggled;

	protected Action<LanguageToggleBase, EToggleState>? SelectedCallBack;

	protected UUIText? MainText;

	public void Initialize(UUIItem toggleItem, int index, bool isToggled)
	{
		Index = index;
		PreToggled = isToggled;
		CreateThenShowByActor(((UActorComponent)toggleItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(DoSelected)) };
	}

	protected override void OnStart()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (PreToggled)
		{
			GetExtendToggle(0).SetToggleState((EToggleState)1, false, false, false);
		}
		MainText = GetText(1);
	}

	protected override void OnBeforeDestroyImplement()
	{
		((FScriptDelegate)GetExtendToggle(0).CanExecuteChange).Unbind();
		ProgressBuilder.Clear();
	}

	private void DoSelected(EToggleState state)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		SelectedCallBack?.Invoke(this, state);
		OnSelected();
	}

	public void SetSelectedCallBack(Action<LanguageToggleBase, EToggleState> callBack)
	{
		SelectedCallBack = callBack;
	}

	public void SetMainText(string textId)
	{
		MainText.ShowTextNew(textId);
	}

	public string GetMainText()
	{
		return MainText.text;
	}

	public int GetIndex()
	{
		return Index;
	}

	public void UnSelect()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
		OnUnSelected();
	}

	protected virtual void OnSelected()
	{
	}

	protected virtual void OnUnSelected()
	{
	}
}
