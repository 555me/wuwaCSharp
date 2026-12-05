using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class InfluenceSearchItem : UiPanelBase
{
	private enum EInfluenceSearchItem
	{
		Texture,
		Name,
		Area,
		Neutral,
		Hostility,
		Belong,
		RedDot,
		Button
	}

	private int CountryId;

	private int InfluenceId;

	public InfluenceSearchItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (7, new Action(ButtonClick));
		BtnBindInfo = list2;
	}

	private void ButtonClick()
	{
		EventSystem.Instance.Emit(EEventName.SearchInfluence, InfluenceId, CountryId);
		UiManager.Instance.CloseView(EUiViewName.InfluenceSearchView);
	}

	protected override void OnBeforeDestroy()
	{
		RedDotController.Instance.UnBindRedDot(ERedDotName.InfluenceReward);
	}

	public void UpdateItem(int influenceId, int countryId)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		InfluenceId = influenceId;
		CountryId = countryId;
		InfluenceInstance influenceInstance = InfluenceReputationModel.Instance.GetInfluenceInstance(influenceId);
		Influence value = InfluenceConfig.Instance.GetInfluenceConfig(influenceInstance.Id).Value;
		SetTextureByPath(value.Logo, GetTexture(0));
		LguiUtil.Instance.SetLocalTextNew(GetText(1), value.Title);
		UUIText text = GetText(2);
		if (!string.IsNullOrEmpty(value.ExtraDesc))
		{
			((UUIItem)text).SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(text, value.ExtraDesc);
		}
		else
		{
			((UUIItem)text).SetUIActive(false);
		}
		UpdateState(influenceInstance.Relation);
		BindRedDot(influenceInstance.Id);
	}

	private void UpdateState(EInfluenceRelation relation)
	{
		GetItem(3).SetUIActive(relation == EInfluenceRelation.Neutral);
		GetItem(4).SetUIActive(relation == EInfluenceRelation.Hostility);
		GetItem(5).SetUIActive(relation == EInfluenceRelation.Belong);
	}

	private void BindRedDot(int influenceId)
	{
		RedDotController.Instance.BindRedDot(ERedDotName.InfluenceReward, GetItem(6), null, influenceId);
	}
}
