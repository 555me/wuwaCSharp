using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RacingBetsDangoOddsItem : GridProxyAbstract<IRacingBetsDangoActorData>
{
	private enum EComponent
	{
		Toggle,
		OddsText,
		DangoIcon,
		OddsDangoItem
	}

	private IRacingBetsDangoActorData DangoOddsData;

	private Action<IRacingBetsDangoActorData>? ClickDangoOddsItemCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	protected override void OnStart()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.CanExecuteChange.Bind((Func<bool>)CanToggleExecuteChange);
		}
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Add(EEventName.OnRacingBetsDangoOddsUpdate, (Action)OnRacingBetsDangoOddsUpdate);
	}

	public override void Refresh(IRacingBetsDangoActorData data, bool isSelected, int gridIndex)
	{
		DangoOddsData = data;
		DangoData dangoData = DangoManager.Instance.GetDangoData(DangoOddsData.DangoId);
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText((DangoOddsData.Odds / 100).ToString(), true);
		}
		SetTextureShowUntilLoaded(dangoData.Icon, GetTexture(2));
		RefreshSelect(isSelected: false);
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Remove(EEventName.OnRacingBetsDangoOddsUpdate, (Action)OnRacingBetsDangoOddsUpdate);
	}

	public void RefreshOddsDango(int dangoId)
	{
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(dangoId == DangoOddsData.DangoId);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		RefreshSelect(isSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		RefreshSelect(isSelected: false);
	}

	private void RefreshSelect(bool isSelected)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(isSelected ? 1 : 0), false, false, false);
		}
	}

	public void BindClickGearItemCallBack(Action<IRacingBetsDangoActorData> clickDangoOddsItemCallBack)
	{
		ClickDangoOddsItemCallBack = clickDangoOddsItemCallBack;
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		ClickDangoOddsItemCallBack?.Invoke(DangoOddsData);
	}

	private bool CanToggleExecuteChange()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle == null)
		{
			return true;
		}
		return (int)extendToggle.GetToggleState() != 1;
	}

	private void OnRacingBetsDangoOddsUpdate()
	{
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText((DangoOddsData.Odds / 100).ToString(), true);
		}
	}
}
