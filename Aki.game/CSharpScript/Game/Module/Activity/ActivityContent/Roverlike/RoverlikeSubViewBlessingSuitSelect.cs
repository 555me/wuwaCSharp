using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeSubViewBlessingSuitSelect : RoverlikeActionSubViewBase
{
	private class EComponents
	{
		public const int ScrollView = 0;

		public const int ItemAttribute = 1;

		public const int BtnArrowRight = 2;

		public const int BtnArrowLeft = 3;

		public const int RoleLayout = 4;

		public const int ItemRoleTemplate = 5;

		public const int ItemConfirm = 6;
	}

	private GenericScrollViewNew<RoverlikeBlessingCardItem, IRoverlikeBlessingItemData>? AttributeScroll;

	private GenericLayout<RoverlikeBlessingRoleItem, IRoverlikeBlessingRoleData>? RoleLayout;

	private List<IRoverlikeBlessingRoleData> RoleDataList = new List<IRoverlikeBlessingRoleData>();

	private ButtonItem? ConfirmBtn;

	private List<IRoverlikeBlessingSuitData> AllSuitDataList = new List<IRoverlikeBlessingSuitData>();

	private int CurrentSuitIndex;

	private readonly Dictionary<int, int> RoleIdToSuitIndexMap = new Dictionary<int, int>();

	public override ERoverActionSubViewType SubViewType => ERoverActionSubViewType.BlessingSuitSelect;

	public override string ResourceId => "UiItem_RoverlikeBlessingSetChoose";

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnBtnArrowRightClick));
		num++;
		span2[num] = (3, new Action(OnBtnArrowLeftClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		ConfirmBtn = new ButtonItem(GetItem(6));
		ConfirmBtn.SetFunction((int _) =>
		{
			OnConfirmClick();
		});
		AttributeScroll = new GenericScrollViewNew<RoverlikeBlessingCardItem, IRoverlikeBlessingItemData>(GetScrollViewWithScrollbar(0), CreateAttributeItem);
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(4);
		Func<RoverlikeBlessingRoleItem> gridProxyCreateFunction = CreateRoleItem;
		AActor owner = ((UActorComponent)GetItem(5)).GetOwner();
		RoleLayout = new GenericLayout<RoverlikeBlessingRoleItem, IRoverlikeBlessingRoleData>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	private void OnBtnArrowRightClick()
	{
		if (AllSuitDataList.Count > 1)
		{
			CurrentSuitIndex = (CurrentSuitIndex + 1) % AllSuitDataList.Count;
			RefreshCurrentSuit();
		}
	}

	private void OnBtnArrowLeftClick()
	{
		if (AllSuitDataList.Count > 1)
		{
			CurrentSuitIndex = (CurrentSuitIndex - 1 + AllSuitDataList.Count) % AllSuitDataList.Count;
			RefreshCurrentSuit();
		}
	}

	private void OnConfirmClick()
	{
		TryInteractAction(() =>
		{
			IRoverlikeBlessingSuitData roverlikeBlessingSuitData = AllSuitDataList[CurrentSuitIndex];
			if (roverlikeBlessingSuitData != null)
			{
				RoverlikeActivityData currentActivityData = RoverlikeActivityController.Instance.GetCurrentActivityData();
				if (currentActivityData != null)
				{
					RoverlikeController.Instance.RoverRogueBlessGroupSelectRequest(currentActivityData.Id, roverlikeBlessingSuitData.SuitId, (bool isSuccess) =>
					{
						if (isSuccess)
						{
							RoverlikeController.Instance.FinishActionSubView(IncId);
						}
					});
				}
			}
		});
	}

	private void OnRoleItemClick(IRoverlikeBlessingRoleData data)
	{
		if (GetCurrentRoleId() != data.RoleId && RoleIdToSuitIndexMap.TryGetValue(data.RoleId, out var value))
		{
			CurrentSuitIndex = value;
			RefreshCurrentSuit();
		}
	}

	private RoverlikeBlessingCardItem CreateAttributeItem()
	{
		return new RoverlikeBlessingCardItem();
	}

	private RoverlikeBlessingRoleItem CreateRoleItem()
	{
		RoverlikeBlessingRoleItem roverlikeBlessingRoleItem = new RoverlikeBlessingRoleItem();
		roverlikeBlessingRoleItem.BindOnRoleClick(OnRoleItemClick);
		return roverlikeBlessingRoleItem;
	}

	private void RefreshCurrentSuit()
	{
		SelectCurrentRole();
		RefreshAttributeScroll();
	}

	private void InitRoleSlots()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		HashSet<int> hashSet = new HashSet<int>();
		RoleDataList = new List<IRoverlikeBlessingRoleData>();
		RoleIdToSuitIndexMap.Clear();
		for (int i = 0; i < AllSuitDataList.Count; i++)
		{
			Nullable blessGroupConfig = RoverlikeConfig.Instance.GetBlessGroupConfig(AllSuitDataList[i].SuitId);
			if (blessGroupConfig.HasValue)
			{
				RoverRogueBlessGroup value = blessGroupConfig.Value;
				if (!hashSet.Contains(value.BlessRoleId))
				{
					value = blessGroupConfig.Value;
					hashSet.Add(value.BlessRoleId);
					Dictionary<int, int> roleIdToSuitIndexMap = RoleIdToSuitIndexMap;
					value = blessGroupConfig.Value;
					roleIdToSuitIndexMap[value.BlessRoleId] = i;
					RoverlikeBlessingRoleData roverlikeBlessingRoleData = new RoverlikeBlessingRoleData();
					value = blessGroupConfig.Value;
					roverlikeBlessingRoleData.RoleId = value.BlessRoleId;
					roverlikeBlessingRoleData.IsSelected = false;
					RoverlikeBlessingRoleData item = roverlikeBlessingRoleData;
					RoleDataList.Add(item);
				}
			}
		}
		RefreshRoleLayout();
	}

	private void RefreshRoleLayout()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = RoleDataList.Count > 1;
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(uIActive);
		((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(uIActive);
		RoleLayout?.RefreshByData(RoleDataList, () =>
		{
			SelectCurrentRole();
		}, playGridAnim: true);
	}

	private void SelectCurrentRole()
	{
		int currentRoleId = GetCurrentRoleId();
		if (currentRoleId > 0)
		{
			RoleLayout?.SelectGridProxyByKey(currentRoleId);
		}
	}

	private int GetCurrentRoleId()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		IRoverlikeBlessingSuitData roverlikeBlessingSuitData = AllSuitDataList[CurrentSuitIndex];
		if (roverlikeBlessingSuitData == null)
		{
			return 0;
		}
		Nullable blessGroupConfig = RoverlikeConfig.Instance.GetBlessGroupConfig(roverlikeBlessingSuitData.SuitId);
		if (!blessGroupConfig.HasValue)
		{
			return 0;
		}
		RoverRogueBlessGroup valueOrDefault = blessGroupConfig.GetValueOrDefault();
		return valueOrDefault.BlessRoleId;
	}

	private void RefreshAttributeScroll()
	{
		IRoverlikeBlessingSuitData roverlikeBlessingSuitData = AllSuitDataList[CurrentSuitIndex];
		if (roverlikeBlessingSuitData == null)
		{
			return;
		}
		List<IRoverlikeBlessingItemData> list = new List<IRoverlikeBlessingItemData>();
		foreach (int blessingId in roverlikeBlessingSuitData.BlessingIdList)
		{
			list.Add(new RoverlikeBlessingItemData
			{
				BlessId = blessingId,
				AllowToggleInteract = false
			});
		}
		AttributeScroll.RefreshByData(list, OnAttributeScrollRefreshed, playGridAnim: true);
	}

	private void OnAttributeScrollRefreshed()
	{
		EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "RoverlikeBlessingSuitSelect");
	}

	public override void OnRefreshSubView()
	{
		if (OpenParam is IRoverlikeBlessingSuitSelectParam roverlikeBlessingSuitSelectParam && roverlikeBlessingSuitSelectParam.SuitDataList.Count != 0)
		{
			AllSuitDataList = roverlikeBlessingSuitSelectParam.SuitDataList;
			CurrentSuitIndex = roverlikeBlessingSuitSelectParam.SelectedIndex;
			InitRoleSlots();
			RefreshAttributeScroll();
		}
	}
}
