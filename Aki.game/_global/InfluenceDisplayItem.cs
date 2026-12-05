using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class InfluenceDisplayItem : UiPanelBase
{
	private enum EInfluenceDisplayItem
	{
		CountryName,
		InfluenceName,
		Toggle,
		NeutralState,
		Progress,
		BelongState,
		HostilityState,
		LockState,
		ContentItem,
		TextureBg,
		RedDot
	}

	private ContentItem? ContentItem;

	private EInfluenceRelation Relation;

	private int InfluenceId;

	private TToggleFunction? ToggleFunction;

	private int Index;

	public InfluenceDisplayItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action<EToggleState>(ShowContent));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetExtendToggle(2).CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
		ContentItem = new ContentItem(GetItem(8));
		ContentItem.SetActive(visibility: false);
	}

	private bool CanExecuteChange()
	{
		bool flag = IsUnLock();
		if (!flag)
		{
			ScrollingTipsController.Instance.ShowTipsById("InfluenceLockTips");
		}
		return flag;
	}

	private void ShowContent(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state == 1)
		{
			SetActiveToggleState();
		}
		else
		{
			SetContentDisActive();
		}
		ToggleFunction?.Invoke(state, Index);
	}

	protected override void OnBeforeDestroy()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(2);
		extendToggle.SetToggleState((EToggleState)0, false, false, false);
		((FScriptDelegate)extendToggle.CanExecuteChange).Unbind();
		UnBindRedDot();
		ContentItem.Destroy();
		ContentItem = null;
	}

	public void UpdateItem(int influenceId, int countryId)
	{
		InfluenceId = influenceId;
		InfluenceInstance influenceInstance = InfluenceReputationModel.Instance.GetInfluenceInstance(influenceId);
		if (influenceInstance != null)
		{
			Relation = influenceInstance.Relation;
		}
		UpdateState(influenceId, countryId);
		BindRedDot();
	}

	public void SetToggleState(EToggleState state, bool bFire = false)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(2).SetToggleState(state, bFire, false, false);
	}

	public void SetToggleFunction(TToggleFunction callback)
	{
		ToggleFunction = callback;
	}

	public void SetIndex(int index)
	{
		Index = index;
	}

	public void SetActiveToggleState()
	{
		ContentItem.SetActive(visibility: true);
		ContentItem.BindRedDot();
		GetItem(10).SetUIActive(false);
	}

	public void SetDisActiveToggleState()
	{
		SetToggleState((EToggleState)0);
		SetContentDisActive();
	}

	private void SetContentDisActive()
	{
		ContentItem.SetActive(visibility: false);
		BindRedDot();
	}

	private void UpdateState(int influenceId, int countryId)
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(0);
		UUIText text2 = GetText(1);
		UUITexture texture = GetTexture(9);
		GetItem(5).SetUIActive(Relation == EInfluenceRelation.Belong);
		GetItem(3).SetUIActive(Relation == EInfluenceRelation.Neutral);
		GetItem(6).SetUIActive(Relation == EInfluenceRelation.Hostility);
		GetItem(7).SetUIActive(Relation == EInfluenceRelation.None);
		if (Relation == EInfluenceRelation.None)
		{
			((UUIItem)text).SetUIActive(false);
			((UUIItem)texture).SetUIActive(false);
			LguiUtil.Instance.SetLocalText(text2, "InfluenceLockName");
			return;
		}
		Influence value = InfluenceConfig.Instance.GetInfluenceConfig(influenceId).Value;
		UUIText text3 = GetText(0);
		if (!string.IsNullOrEmpty(value.ExtraDesc))
		{
			((UUIItem)text3).SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(text3, value.ExtraDesc);
		}
		else
		{
			((UUIItem)text3).SetUIActive(false);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(1), value.Title);
		ContentItem.UpdateItem(influenceId, countryId, Relation);
		if (Relation == EInfluenceRelation.Neutral)
		{
			(int, int) reputationProgress = InfluenceReputationModel.Instance.GetReputationProgress(influenceId);
			GetSprite(4).SetFillAmount((float)reputationProgress.Item1 / (float)reputationProgress.Item2);
		}
		((UUIItem)texture).SetUIActive(true);
		SetTextureByPath(value.Logo, texture);
	}

	private void BindRedDot()
	{
		RedDotController.Instance.BindRedDot(ERedDotName.InfluenceReward, GetItem(10), null, InfluenceId);
	}

	private void UnBindRedDot()
	{
		RedDotController.Instance.UnBindRedDot(ERedDotName.InfluenceReward);
	}

	public bool IsUnLock()
	{
		return Relation != EInfluenceRelation.None;
	}
}
