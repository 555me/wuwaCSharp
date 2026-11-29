using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class TowerDetailSwitchItem : UiPanelBase
{
	private class EChildType
	{
		public const int SwitchToggle = 0;

		public const int TitleText = 1;
	}

	private TowerSwitchData? TowerSwitchData;

	public TowerDetailSwitchItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickSwitchToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		extendToggle.SetToggleGroup((AActor)null);
		((FScriptDelegate)extendToggle.CanExecuteChange).Unbind();
		extendToggle.CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
	}

	private bool CanExecuteChange()
	{
		return TowerDetailModel.Instance.CurrentSelectDetailId != TowerSwitchData.Index;
	}

	public void Update(TowerSwitchData data)
	{
		TowerSwitchData = data;
		string name = data.Name;
		GetText(1).SetText(name, true);
		RefreshView();
	}

	private void RefreshView()
	{
		if (TowerDetailModel.Instance.CurrentSelectDetailId != TowerSwitchData.Index)
		{
			GetExtendToggle(0).SetToggleStateForce((EToggleState)0, false, false, false);
		}
		else
		{
			GetExtendToggle(0).SetToggleStateForce((EToggleState)1, false, false, false);
		}
	}

	private void OnClickSwitchToggle(EToggleState toggleState)
	{
		TowerDetailModel.Instance.CurrentSelectDetailId = TowerSwitchData.Index;
		EventSystem.Instance.Emit(EEventName.OnClickSingleTimeTowerDetailSwitchBtn);
	}
}
