using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ShipTogetherView : UiViewBase
{
	private class EChildType
	{
		public const int RoleLoopScrollView = 0;

		public const int RoleItem = 1;

		public const int ConfirmBtn = 2;
	}

	private LoopScrollView<ShipTogetherRoleItem, IShipTogetherRoleItemData>? RoleScrollView;

	private UUIExtendToggle? CurrentSelectToggle;

	public ShipTogetherView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUILoopScrollViewComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (2, new Action(OnClickConfirmBtn)) };
	}

	protected override void OnStart()
	{
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(0);
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		RoleScrollView = new LoopScrollView<ShipTogetherRoleItem, IShipTogetherRoleItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CreateLoopItem);
		ShipTogetherModel.Instance.CurrentSelectTogetherRoleId = ShipTogetherModel.Instance.RiderSharingRoleId;
	}

	protected override void OnBeforeShow()
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		RoleInstance[] roleList = RoleModel.Instance.GetRoleList();
		List<int> currentFormationList = FormationModel.Instance.CurrentFormationData?.RoleIdList;
		List<IShipTogetherRoleItemData> list = new List<IShipTogetherRoleItemData>();
		List<int> originalIdList = new List<int>();
		foreach (int item3 in currentFormationList)
		{
			if (item3 > 100000)
			{
				List<int> list2 = originalIdList;
				Nullable trialRoleConfig = RoleConfig.Instance.GetTrialRoleConfig(item3);
				int item;
				if (!trialRoleConfig.HasValue)
				{
					item = 0;
				}
				else
				{
					TrialRoleInfo valueOrDefault = trialRoleConfig.GetValueOrDefault();
					item = valueOrDefault.ParentId;
				}
				list2.Add(item);
			}
		}
		RoleInstance[] array = roleList;
		foreach (RoleInstance roleInstance in array)
		{
			if (!RoleModel.Instance.IsMainRole(roleInstance.GetRoleId()))
			{
				ShipTogetherRoleItemData item2 = new ShipTogetherRoleItemData
				{
					RoleInstance = roleInstance,
					IsInFormation = (currentFormationList.Contains(roleInstance.GetRoleId()) || originalIdList.Contains(roleInstance.GetRoleId()))
				};
				list.Add(item2);
			}
		}
		list.Sort((IShipTogetherRoleItemData a, IShipTogetherRoleItemData b) =>
		{
			RoleInstance roleInstance2 = a.RoleInstance;
			RoleInstance roleInstance3 = b.RoleInstance;
			bool flag = currentFormationList.Contains(roleInstance2.GetRoleId()) || originalIdList.Contains(roleInstance2.GetRoleId());
			bool flag2 = currentFormationList.Contains(roleInstance3.GetRoleId()) || originalIdList.Contains(roleInstance3.GetRoleId());
			if (!flag && !flag2)
			{
				int favorLevel = roleInstance2.GetFavorData().GetFavorLevel();
				int favorLevel2 = roleInstance3.GetFavorData().GetFavorLevel();
				if (favorLevel != favorLevel2)
				{
					return favorLevel2 - favorLevel;
				}
				return roleInstance3.GetRoleCreateTime() - roleInstance2.GetRoleCreateTime();
			}
			if (flag & flag2)
			{
				return 0;
			}
			return flag ? 1 : (-1);
		});
		RoleScrollView?.RefreshByData(list);
	}

	private ShipTogetherRoleItem CreateLoopItem()
	{
		ShipTogetherRoleItem shipTogetherRoleItem = new ShipTogetherRoleItem();
		shipTogetherRoleItem.BindOnClickToggleCallBack(RoleItemToggleCallBack);
		return shipTogetherRoleItem;
	}

	private void RoleItemToggleCallBack(UUIExtendToggle? toggle, int roleId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentSelectToggle != toggle)
		{
			UUIExtendToggle? currentSelectToggle = CurrentSelectToggle;
			if (currentSelectToggle != null)
			{
				currentSelectToggle.SetToggleState((EToggleState)0, false, false, false);
			}
		}
		CurrentSelectToggle = toggle;
		ShipTogetherModel.Instance.CurrentSelectTogetherRoleId = roleId;
	}

	private void OnClickConfirmBtn()
	{
		if (ShipTogetherModel.Instance.CurrentSelectTogetherRoleId != -1)
		{
			EventSystem.Instance.Emit(EEventName.OnChangeRideSharingPassenger, ShipTogetherModel.Instance.CurrentSelectTogetherRoleId, 1);
		}
		else
		{
			EventSystem.Instance.Emit(EEventName.OnRemoveRideSharingPassenger, -1, -1);
		}
		CloseMe();
	}
}
