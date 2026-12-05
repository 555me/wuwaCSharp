using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class PersonalCardBaseItem : GridProxyAbstract<PersonalCardData>
{
	protected PersonalCardData? CardData;

	protected Nullable CardConfig;

	protected bool NeedShowRedDot = true;

	protected Action<int, PersonalCardData>? OnToggleCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIExtendToggle))
		};
		BtnBindInfo = new List<(int, Delegate)> { (2, new Action<EToggleState>(OnClickToggle)) };
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Add(EEventName.OnPersonalCardRead, (Delegate)new Action<int>(OnPersonalCardRead));
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Remove(EEventName.OnPersonalCardRead, (Delegate)new Action<int>(OnPersonalCardRead));
	}

	public override void Refresh(PersonalCardData data, bool isSelected, int gridIndex)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		CardData = data;
		GridIndex = gridIndex;
		CardConfig = InventoryConfig.Instance.GetCardItemConfig(data.CardId);
		RefreshRedDot(data);
		SetToggleState(isSelected);
		BackgroundCard value = CardConfig.Value;
		SetTextureByPath(value.CardPath, GetTexture(0));
	}

	private void RefreshRedDot(PersonalCardData data)
	{
		GetItem(1).SetUIActive(data.IsUnLock && !data.IsRead && NeedShowRedDot);
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		if (OnToggleCallBack != null)
		{
			OnToggleCallBack(GridIndex, CardData);
		}
	}

	public void SetNeedShowRedDot(bool state)
	{
		NeedShowRedDot = state;
	}

	public void SetToggleCallBack(Action<int, PersonalCardData> callBack)
	{
		OnToggleCallBack = callBack;
	}

	public void SetToggleState(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(state ? 1 : 0);
		GetExtendToggle(2).SetToggleState(val, false, false, false);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleState(state: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState(state: false);
	}

	public BackgroundCard GetConfig()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return CardConfig.Value;
	}

	private void OnPersonalCardRead(int cardId)
	{
		if (cardId == CardData.CardId)
		{
			RefreshRedDot(CardData);
		}
	}
}
