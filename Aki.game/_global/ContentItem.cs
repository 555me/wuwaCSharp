using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class ContentItem : UiPanelBase
{
	private enum EContentItem
	{
		Content,
		Confirm,
		RedDot,
		Tips
	}

	private int InfluenceId;

	private int CountryId;

	public ContentItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(ConfirmClick));
		BtnBindInfo = list2;
	}

	private void ConfirmClick()
	{
		ReputationDetailsData param = new ReputationDetailsData
		{
			InfluenceId = InfluenceId,
			CountryId = CountryId
		};
		UiManager.Instance.OpenView(EUiViewName.ReputationDetailsView, param);
	}

	public void UpdateItem(int influenceId, int countryId, EInfluenceRelation relation)
	{
		InfluenceId = influenceId;
		CountryId = countryId;
		UpdateContent();
		UpdateState(relation);
	}

	private void UpdateState(EInfluenceRelation relation)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent button = GetButton(1);
		UUIText text = GetText(3);
		switch (relation)
		{
		case EInfluenceRelation.Belong:
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
			((UUIItem)text).SetUIActive(true);
			LguiUtil.Instance.SetLocalText(text, "InfluenceBelongTips");
			break;
		case EInfluenceRelation.Hostility:
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
			((UUIItem)text).SetUIActive(true);
			LguiUtil.Instance.SetLocalText(text, "InfluenceHostilityTips");
			break;
		case EInfluenceRelation.Neutral:
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(true);
			((UUIItem)text).SetUIActive(false);
			break;
		default:
			Log.Instance.Error((ELogModule)172, (ELogAuthor)10, "出现未知关系类型", new ReadOnlySpan<(string, object)>(("Relation", (object)relation)));
			break;
		}
	}

	private void UpdateContent()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Influence value = InfluenceConfig.Instance.GetInfluenceConfig(InfluenceId).Value;
		LguiUtil.Instance.SetLocalTextNew(GetText(0), value.Introduction);
	}

	public void BindRedDot()
	{
		RedDotController.Instance.BindRedDot(ERedDotName.InfluenceReward, GetItem(2), null, InfluenceId);
	}
}
