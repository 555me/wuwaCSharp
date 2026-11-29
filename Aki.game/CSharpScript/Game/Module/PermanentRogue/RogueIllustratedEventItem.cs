using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.PermanentRogue;

public class RogueIllustratedEventItem : GridProxyAbstract<int>
{
	private int EventIdKey;

	private SignState State;

	private Action<int, SignState>? OnItemButtonClickedCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem))
		};
	}

	protected override void OnStartImplement()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.OnStateChange.Add((Action<EToggleState>)ExtendToggleStateChanged);
		}
	}

	protected override void OnBeforeDestroyImplement()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.OnStateChange.Remove((Action<EToggleState>)ExtendToggleStateChanged);
		}
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Invalid comparison between Unknown and I4
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		EventIdKey = data;
		RogueResCollection value = ConfigRogueResCollectionByIdKey.GetConfig(data, true).Value;
		State = ActivityPermanentRogueModel.Instance.GetCollectItemState(EventIdKey);
		GetItem(2).SetUIActive((int)State == 1);
		RogueResGridEvent value2;
		if ((int)State == 0)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "RogueRes_CollectionEventLock");
		}
		else if (value.Type == 1)
		{
			Nullable config = ConfigRogueResGridEventById.GetConfig(value.Id, true);
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			value2 = config.Value;
			instance.SetLocalTextNew(text, value2.Title);
		}
		else if (value.Type == 2)
		{
			Nullable config2 = ConfigRogueResGridEventById.GetConfig(value.Id, true);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(1);
			value2 = config2.Value;
			instance2.SetLocalTextNew(text2, value2.Title);
		}
		SetSelected(isSelected);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false);
	}

	public void SetSelected(bool bSelected, bool bForce = false)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (bSelected)
		{
			if (bForce)
			{
				extendToggle.SetToggleStateForce((EToggleState)1, false, false, false);
			}
			else
			{
				extendToggle.SetToggleState((EToggleState)1, false, false, false);
			}
		}
		else if (bForce)
		{
			extendToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
		else
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
	}

	public void BindOnItemButtonClickedCallback(Action<int, SignState> onItemButtonClicked)
	{
		OnItemButtonClickedCallback = onItemButtonClicked;
	}

	private void ExtendToggleStateChanged(EToggleState state)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (OnItemButtonClickedCallback != null)
		{
			OnItemButtonClickedCallback(EventIdKey, State);
		}
	}
}
