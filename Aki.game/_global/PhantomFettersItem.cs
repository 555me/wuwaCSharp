using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class PhantomFettersItem : GridProxyAbstract<PhantomFetterItemData>
{
	private PhantomFetterItemData? ItemData;

	private VisionFetterSuitItem? VisionFetterSuitItem;

	private Action<PhantomFetterItemData>? OnItemButtonClickedCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnItemButtonClicked)) };
	}

	protected override void OnStart()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		VisionFetterSuitItem = new VisionFetterSuitItem(GetItem(2));
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(VisionFetterSuitItem.Init(), (Action)(() =>
		{
			VisionFetterSuitItem.SetActive(visibility: true);
		})));
		GetItem(3).SetUIActive(false);
		GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
	}

	public override void Refresh(PhantomFetterItemData data, bool isSelected, int gridIndex)
	{
		ItemData = data;
		RefreshName();
		RefreshSuitElement();
		RefreshUnlockText();
		RefreshLikeItemState();
		Selected(isSelected, fire: false);
	}

	private void RefreshLikeItemState()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		PhantomFetterGroup value = ItemData.PhantomFetterGroup.Value;
		int id = value.Id;
		if (ItemData.RecommendGroupIds.Count > 0)
		{
			GetItem(5).SetUIActive(ItemData.RecommendGroupIds.Contains(id));
			return;
		}
		List<VisionFetterRecommendInfo> roleFetterRecommendInfo = VisionRecommendModel.Instance.GetRoleFetterRecommendInfo(ItemData.RoleId);
		bool uIActive = false;
		if (roleFetterRecommendInfo != null)
		{
			foreach (VisionFetterRecommendInfo item in roleFetterRecommendInfo)
			{
				if (item.GetRecommendFetterGroupId() == id)
				{
					uIActive = true;
					break;
				}
			}
		}
		GetItem(5).SetUIActive(uIActive);
	}

	public void RefreshName()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		UUIText? text = GetText(1);
		PhantomFetterGroup value = ItemData.PhantomFetterGroup.Value;
		text.ShowTextNew(value.FetterGroupName);
	}

	public void RefreshUnlockText()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		PhantomFetterGroup value = ItemData.PhantomFetterGroup.Value;
		int id = value.Id;
		int[] fetterGroupMonsterIdArray = PhantomBattleModel.Instance.GetFetterGroupMonsterIdArray(id);
		int monsterFindCountByMonsterIdArray = PhantomBattleModel.Instance.GetMonsterFindCountByMonsterIdArray(fetterGroupMonsterIdArray);
		LguiUtil.Instance.SetLocalTextNew(GetText(4), "Illustration_Progress_Iteration", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { monsterFindCountByMonsterIdArray, fetterGroupMonsterIdArray.Length }));
	}

	public void BindOnItemButtonClickedCallback(Action<PhantomFetterItemData> onItemButtonClicked)
	{
		OnItemButtonClickedCallback = onItemButtonClicked;
	}

	public override void OnSelected(bool fireEvent)
	{
		Selected(bSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		Selected(bSelected: false);
	}

	private void RefreshSuitElement()
	{
		VisionFetterSuitItem.Update(ItemData.PhantomFetterGroup);
	}

	private void Selected(bool bSelected, bool fire = true)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (bSelected)
		{
			extendToggle.SetToggleState((EToggleState)1, fire, false, false);
		}
		else
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
	}

	private void OnItemButtonClicked(EToggleState state)
	{
		if (OnItemButtonClickedCallback != null)
		{
			OnItemButtonClickedCallback(ItemData);
		}
	}
}
