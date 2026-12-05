using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi.RoleDevelop.Data;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public class RoleDevelopOverviewPanel : UiPanelBase
{
	private enum EComponentType
	{
		EmptyItem,
		ContentItem,
		FinishSprite,
		JumpButton,
		RecommendRootItem,
		RecommendButton,
		MaterialVerticalLayout,
		MaterialItem,
		PhantomJumpButton,
		PhantomVerticalLayout,
		PhantomItem,
		ChooseButton,
		MaterialTitleText,
		JumpButtonText,
		RecommendHintText,
		PhantomRootItem,
		JumpRootItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					RoleController.Instance.RequestRoleDevelopVisionRecommendData();
					UniTask val = RoleController.Instance.RequestRoleDevelopDependentData();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private GenericLayout<RoleDevelopOverviewMaterialItem, RoleDevelopOverviewMaterialItemData> MaterialItemLayout;

	private GenericLayout<RoleDevelopProjectPhantomSuitItem, RoleDevelopPhantomSuitData> PhantomSuitLayout;

	private int SelectPlanId;

	private int? SelectFirstVisionMonsterId = 0;

	private int FetterInitRoleId;

	protected override void OnRegisterComponent()
	{
		int num = 17;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickJumpBtn));
		num++;
		span2[num] = (5, new Action(OnClickRecommendBtn));
		num++;
		span2[num] = (8, new Action(OnClickPhantomJumpBtn));
		num++;
		span2[num] = (11, new Action(OnClickChooseBtn));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		MaterialItemLayout = new GenericLayout<RoleDevelopOverviewMaterialItem, RoleDevelopOverviewMaterialItemData>((UUILayoutBase)(object)GetVerticalLayout(6), CreateMaterialItem);
		PhantomSuitLayout = new GenericLayout<RoleDevelopProjectPhantomSuitItem, RoleDevelopPhantomSuitData>((UUILayoutBase)(object)GetVerticalLayout(9), CreatePhantomSuitItem);
		EventSystem.Instance.Add<int, int>(EEventName.OnCommonItemCountAnyChange, OnCommonItemCountAnyChange);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove<int, int>(EEventName.OnCommonItemCountAnyChange, OnCommonItemCountAnyChange);
	}

	public void RefreshView(bool forceRefresh = false)
	{
		int devTargetRoleId = RoleDevelopModel.Instance.DevTargetRoleId;
		bool flag = devTargetRoleId > 0;
		GetItem(0).SetUIActive(!flag);
		GetItem(1).SetUIActive(flag);
		if (!flag)
		{
			return;
		}
		bool flag2 = RoleModel.Instance.IsRoleOwned(devTargetRoleId);
		bool flag3 = RoleDevelopUtil.GetHotRoleGachaIds(devTargetRoleId, checkValid: true).Count > 0;
		GetItem(16).SetUIActive(flag2 | flag3);
		LguiUtil.Instance.SetLocalTextNew(GetText(13), (flag3 && !flag2) ? "RoleProject_GuideBookTitle02" : "RoleProject_GuideBookTitle01");
		RoleDevelopData roleDevelopData = RoleDevelopModel.Instance.GetRoleDevelopData(devTargetRoleId);
		if (roleDevelopData == null)
		{
			return;
		}
		RoleDevelopProjectBaseData projectData = roleDevelopData.GetProjectData();
		RoleDevelopRoleBaseData developRoleData = roleDevelopData.GetDevelopRoleData();
		if (FetterInitRoleId != devTargetRoleId)
		{
			SelectPlanId = developRoleData.GetRecommendPlanId();
			SelectFirstVisionMonsterId = developRoleData.GetRecommendFirstVisionMonsterId();
			FetterInitRoleId = devTargetRoleId;
		}
		bool flag4 = flag2 && IsWeaponQualityLow(devTargetRoleId);
		List<RoleDevelopNeedItem> skillPlanNeedItems = projectData.GetSkillPlanNeedItems();
		List<RoleDevelopNeedItem> list = CollectNeedItems(devTargetRoleId);
		if (list == null)
		{
			return;
		}
		List<RoleDevelopItemGroup> list2 = RoleDevelopUtil.BuildGroupItemDataByNeedItems(list, useSubGroup: true, sortByType: true, excludeSatisfied: true);
		List<RoleDevelopOverviewMaterialItemData> list3 = new List<RoleDevelopOverviewMaterialItemData>();
		foreach (RoleDevelopItemGroup item in list2)
		{
			list3.Add(new RoleDevelopOverviewMaterialItemData
			{
				GroupItem = item,
				JumpCallback = OnMaterialJump
			});
		}
		MaterialItemLayout.RefreshByData(list3);
		bool flag5 = CheckMaterialsSufficient(list);
		bool flag6 = developRoleData.GetRoleLevel() >= projectData.GetRoleTargetLevel();
		bool flag7 = skillPlanNeedItems.Count == 0;
		bool flag8 = developRoleData.GetWeaponLevel() >= projectData.GetWeaponTargetLevel();
		bool num = ((flag6 & flag7) && !flag4) & flag8;
		UUIText text = GetText(12);
		if (num)
		{
			LguiUtil.Instance.SetLocalTextNew(text, "RoleProject_ChoseRole_FinishTips");
		}
		else if (flag5)
		{
			LguiUtil.Instance.SetLocalTextNew(text, "RoleProject_ChoseRole_ItemTips02");
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(text, "RoleProject_GuideBookTitle00");
		}
		((UUIItem)GetSprite(2)).SetUIActive(flag5);
		GetItem(4).SetUIActive(flag4);
		if (flag4)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(14), "RoleProject_GuideBookTips01");
		}
		if (RoleDevelopUtil.IsAnyProspectRole(devTargetRoleId))
		{
			GetItem(15).SetUIActive(false);
			return;
		}
		GetItem(15).SetUIActive(true);
		RefreshPhantomSuitList(forceRefresh);
	}

	private bool CheckMaterialsSufficient(List<RoleDevelopNeedItem> needItems)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (RoleDevelopNeedItem needItem in needItems)
		{
			if (!RoleDevelopUtil.IsUnknownItem(needItem.ItemId))
			{
				dictionary.TryGetValue(needItem.ItemId, out var value);
				dictionary[needItem.ItemId] = value + needItem.Count;
			}
		}
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			if (InventoryModel.Instance.GetItemCountByConfigId(item.Key) < item.Value)
			{
				return false;
			}
		}
		return true;
	}

	private bool IsWeaponQualityLow(int roleId)
	{
		ERoleDevelopWeaponState weaponState = RoleDevelopUtil.GetWeaponState(roleId);
		if (weaponState != ERoleDevelopWeaponState.NotEquipped)
		{
			return weaponState == ERoleDevelopWeaponState.QualityLow;
		}
		return true;
	}

	private void OnClickJumpBtn()
	{
		int devTargetRoleId = RoleDevelopModel.Instance.DevTargetRoleId;
		if (devTargetRoleId <= 0)
		{
			return;
		}
		if (RoleModel.Instance.IsRoleOwned(devTargetRoleId))
		{
			RoleController.Instance.OpenRoleMainView(ERoleAgentType.Normal, devTargetRoleId);
			return;
		}
		List<int> hotRoleGachaIds = RoleDevelopUtil.GetHotRoleGachaIds(devTargetRoleId, checkValid: true);
		if (hotRoleGachaIds.Count > 0)
		{
			GachaController.Instance.OpenGachaView(hotRoleGachaIds[0]);
		}
	}

	private void OnClickRecommendBtn()
	{
		int developRoleId = RoleDevelopModel.Instance.DevTargetRoleId;
		if (developRoleId > 0 && RoleModel.Instance.IsRoleOwned(developRoleId) && IsWeaponQualityLow(developRoleId))
		{
			OpenRoleMainViewData param = new OpenRoleMainViewData
			{
				AgentType = ERoleAgentType.Normal,
				FinishCallback = (bool success, int viewId) =>
				{
					UiManager.Instance.OpenView(EUiViewName.RoleDevelopRootView, new RoleDevelopRootViewData
					{
						RoleId = developRoleId,
						CategoryType = ERoleDevelopCategoryType.Weapon
					});
				}
			};
			RoleController.Instance.OpenRoleMainViewByParam(param);
		}
	}

	private RoleDevelopOverviewMaterialItem CreateMaterialItem()
	{
		return new RoleDevelopOverviewMaterialItem();
	}

	private RoleDevelopProjectPhantomSuitItem CreatePhantomSuitItem()
	{
		return new RoleDevelopProjectPhantomSuitItem();
	}

	private void OnMaterialJump(RoleDevelopItemGroup groupItem)
	{
		int devTargetRoleId = RoleDevelopModel.Instance.DevTargetRoleId;
		if (devTargetRoleId > 0)
		{
			RoleDevelopUtil.HandleItemJump(devTargetRoleId, groupItem);
		}
	}

	private void RefreshPhantomSuitList(bool forceRefresh)
	{
		int devTargetRoleId = RoleDevelopModel.Instance.DevTargetRoleId;
		RoleDevelopData roleDevelopData = RoleDevelopModel.Instance.GetRoleDevelopData(devTargetRoleId);
		if (roleDevelopData == null)
		{
			return;
		}
		if (!forceRefresh && PhantomSuitLayout.GetDisplayGridNum() > 0)
		{
			PhantomSuitLayout.RefreshWithoutDataSync();
			return;
		}
		List<RoleDevelopPhantomSuitData> recommendPhantomSuits = roleDevelopData.GetDevelopRoleData().GetRecommendPhantomSuits(SelectPlanId, SelectFirstVisionMonsterId);
		if (recommendPhantomSuits.Count > 0)
		{
			recommendPhantomSuits[0].IsNeedFetterButton = true;
		}
		else
		{
			LogEmptyPhantomSuit(devTargetRoleId);
		}
		PhantomSuitLayout.RefreshByData(recommendPhantomSuits);
	}

	private void LogEmptyPhantomSuit(int roleId)
	{
		List<VisionFetterRecommendInfo> roleFetterRecommendInfo = VisionRecommendModel.Instance.GetRoleFetterRecommendInfo(roleId);
		string text = "null";
		if (roleFetterRecommendInfo != null)
		{
			text = "";
			foreach (VisionFetterRecommendInfo item in roleFetterRecommendInfo)
			{
				text += $"{item.GetPlanId()}:{item.GetRecommendFetterGroupId()}:{item.GetUsage()}|";
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("roleId", roleId);
		buffer[1] = ("panelPlanId", SelectPlanId);
		buffer[2] = ("modelPlanId", RoleDevelopModel.Instance.SelectPlanId);
		buffer[3] = ("firstMonsterId", SelectFirstVisionMonsterId);
		buffer[4] = ("recommend", text);
		instance.Info((ELogModule)289, (ELogAuthor)88, "培养总览声骸套装为空", (ReadOnlySpan<(string, object)>)buffer);
	}

	private void OnClickPhantomJumpBtn()
	{
		int devTargetRoleId = RoleDevelopModel.Instance.DevTargetRoleId;
		if (devTargetRoleId > 0)
		{
			VisionRecommendViewOpenParam param = new VisionRecommendViewOpenParam
			{
				RoleId = devTargetRoleId,
				IsFromRoleDev = true,
				SuccessCallBack = OnChangeFetterGroupSuccessCallBack,
				GetSelectedPlanIdCallBack = OnGetSelectedPlanIdCallBack,
				GetSelectedFirstVisionMonsterIdCallBack = OnGetSelectedFirstVisionMonsterIdCallBack
			};
			UiManager.Instance.OpenView(EUiViewName.VisionNewRecommendView, param);
		}
	}

	private void OnCommonItemCountAnyChange(int configId, int count)
	{
		List<RoleDevelopOverviewMaterialItem> list = MaterialItemLayout?.GetLayoutItemList();
		if (list != null)
		{
			if (GetCurrentMaterialGroupCount() != list.Count)
			{
				RefreshView();
			}
			else
			{
				MaterialItemLayout?.RefreshWithoutDataSync();
			}
		}
	}

	private int GetCurrentMaterialGroupCount()
	{
		int devTargetRoleId = RoleDevelopModel.Instance.DevTargetRoleId;
		if (devTargetRoleId <= 0)
		{
			return 0;
		}
		List<RoleDevelopNeedItem> list = CollectNeedItems(devTargetRoleId);
		if (list == null)
		{
			return 0;
		}
		return RoleDevelopUtil.BuildGroupItemDataByNeedItems(list, useSubGroup: true, sortByType: true, excludeSatisfied: true).Count;
	}

	private List<RoleDevelopNeedItem>? CollectNeedItems(int developRoleId)
	{
		RoleDevelopData roleDevelopData = RoleDevelopModel.Instance.GetRoleDevelopData(developRoleId);
		if (roleDevelopData == null)
		{
			return null;
		}
		RoleDevelopProjectBaseData projectData = roleDevelopData.GetProjectData();
		bool num = RoleModel.Instance.IsRoleOwned(developRoleId) && IsWeaponQualityLow(developRoleId);
		List<RoleDevelopNeedItem> list = new List<RoleDevelopNeedItem>();
		list.AddRange(projectData.GetRoleUpgradeNeedItems());
		list.AddRange(projectData.GetRoleBreachNeedItems());
		list.AddRange(projectData.GetSkillPlanNeedItems());
		if (!num)
		{
			list.AddRange(projectData.GetWeaponUpgradeNeedItems());
			list.AddRange(projectData.GetWeaponBreachNeedItems());
		}
		return list;
	}

	private void OnClickChooseBtn()
	{
		RoleController.OpenRoleDevelopSelectTargetView(ERoleDevelopUpdateTargetSource.Detection);
	}

	private void OnChangeFetterGroupSuccessCallBack(int roleId, int planId, int? firstVisionMonsterId)
	{
		SelectPlanId = planId;
		SelectFirstVisionMonsterId = firstVisionMonsterId;
		RefreshPhantomSuitList(forceRefresh: true);
		RoleController.Instance.RequestUpdateDevelopTarget(roleId, ERoleDevelopUpdateTargetSource.Detection, planId, firstVisionMonsterId);
	}

	private int OnGetSelectedPlanIdCallBack(int roleId)
	{
		return SelectPlanId;
	}

	private int OnGetSelectedFirstVisionMonsterIdCallBack(int roleId)
	{
		return SelectFirstVisionMonsterId.GetValueOrDefault();
	}
}
