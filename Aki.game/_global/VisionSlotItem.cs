using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class VisionSlotItem : UiPanelBase
{
	private enum ESlotComponent
	{
		ShowStateD,
		ShowStateC,
		ShowStateB,
		ShowStateA
	}

	public VisionSlotItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
	}

	public void Update(VisionSlotData data)
	{
		GetItem(0).SetUIActive(false);
		GetItem(1).SetUIActive(false);
		GetItem(2).SetUIActive(false);
		GetItem(3).SetUIActive(false);
		if (data.SlotState == EVisionSlotState.Lock)
		{
			GetItem(0).SetUIActive(true);
		}
		else if (data.SlotState == EVisionSlotState.PreviewUnLock)
		{
			GetItem(1).SetUIActive(true);
		}
		else if (data.SlotState == EVisionSlotState.UnlockAndNoProp)
		{
			GetItem(2).SetUIActive(true);
		}
		else if (data.SlotState == EVisionSlotState.UnlockAndHaveProp)
		{
			GetItem(3).SetUIActive(true);
		}
	}
}
