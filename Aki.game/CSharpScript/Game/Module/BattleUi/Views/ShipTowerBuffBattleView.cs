using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class ShipTowerBuffBattleView : BattleVisibleChildView
{
	private enum EVisibleReason
	{
		Default = 1
	}

	private enum EChildComponent
	{
		Toggle,
		PanelNode
	}

	private BattleUiHoverTipsD? Panel;

	public override void Initialize(object? param = null)
	{
		base.Initialize(param);
		InitChildType(EBattleUiChild.MiniMap);
		SetVisible(1, bVisible: false);
		Panel = new BattleUiHoverTipsD();
		AddEvents();
	}

	public override void Reset()
	{
		base.Reset();
		RemoveEvents();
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
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.BattleUiToggleShipTowerBuffInfo, (Action)OnToggleShipTowerBuffInfoView);
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.BattleUiToggleShipTowerBuffInfo, (Action)OnToggleShipTowerBuffInfoView);
	}

	public void StartShow()
	{
		Panel.UpdateInfo(ShipTowerModel.Instance.GetInTheBattleBuffInfo());
		SetVisible(1, bVisible: true);
		BattleUiModel.Instance.EnvironmentKeyData?.SetEnvironmentKeyVisible(EEnvironmentKey.ShipTowerBuff, visible: true);
	}

	public void EndShow()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Panel.EndShow();
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, true, false, false);
		}
		SetVisible(1, bVisible: false);
		BattleUiModel.Instance.EnvironmentKeyData?.SetEnvironmentKeyVisible(EEnvironmentKey.ShipTowerBuff, visible: false);
	}

	protected override void OnAfterDestroy()
	{
		BattleUiModel.Instance.EnvironmentKeyData?.SetEnvironmentKeyVisible(EEnvironmentKey.ShipTowerBuff, visible: false);
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)toggleState == 1)
		{
			UUIItem item = GetItem(1);
			Panel.CreateAndShow(item, ShipTowerModel.Instance.GetInTheBattleBuffInfo());
		}
		else
		{
			Panel.EndShow();
		}
	}

	private void OnToggleShipTowerBuffInfoView()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			if ((int)extendToggle.GetToggleState() == 1)
			{
				extendToggle.SetToggleState((EToggleState)0, true, false, false);
			}
			else
			{
				extendToggle.SetToggleState((EToggleState)1, true, false, false);
			}
		}
	}
}
