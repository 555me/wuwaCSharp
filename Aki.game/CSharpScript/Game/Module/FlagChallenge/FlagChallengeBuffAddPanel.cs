using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.FlagChallenge;

public class FlagChallengeBuffAddPanel : UiPanelBase
{
	public int ActivityId;

	public GenericLayout<FlagChallengeBuffAddItem, FlagChallengeBuffAddItemData> ItemLayout;

	private Action? CloseCallback;

	public FlagChallengeBuffAddPanel(int activityId)
	{
		ActivityId = activityId;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUILayoutBase)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUILayoutBase)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnBtnMask)) };
	}

	protected override void OnStart()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		UUILayoutBase layoutBase = GetLayoutBase(1);
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		AUIBaseActor gridActor = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
		ItemLayout = new GenericLayout<FlagChallengeBuffAddItem, FlagChallengeBuffAddItemData>(layoutBase, CreateItem, gridActor);
		((ULGUIBehaviour)GetLayoutBase(6)).RootUIComp.Get().SetUIActive(false);
		GetItem(7).SetUIActive(false);
	}

	protected override void OnBeforeShow()
	{
		UpdateView();
	}

	protected override void OnBeforeDestroy()
	{
		if (GetActive())
		{
			CloseCallback?.Invoke();
		}
	}

	private void OnBtnMask()
	{
		SetActive(visibility: false);
		CloseCallback?.Invoke();
	}

	private FlagChallengeBuffAddItem CreateItem()
	{
		return new FlagChallengeBuffAddItem();
	}

	public void UpdateView()
	{
		UpdateTitle();
		UpdateLvAddDesc();
		UpdateList();
	}

	public void UpdateTitle()
	{
		string text = "Morale_title_22";
		GetText(4).ShowTextNew(text);
		((UUIItem)GetText(8)).SetUIActive(false);
	}

	public void UpdateList()
	{
		List<FlagChallengeBuffAddItemData> allRoleAttrAddList = FlagChallengeModel.Instance.GetAllRoleAttrAddList(ActivityId);
		ItemLayout.RefreshByData(allRoleAttrAddList);
	}

	public void UpdateLvAddDesc()
	{
		GetText(5).SetText(FlagChallengeModel.Instance.GetAllRoleAttrAddDesc(ActivityId), true);
	}

	public void SetCloseCallback(Action callback)
	{
		CloseCallback = callback;
	}
}
