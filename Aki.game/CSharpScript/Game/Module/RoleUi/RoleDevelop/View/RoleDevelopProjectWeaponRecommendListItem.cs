using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public class RoleDevelopProjectWeaponRecommendListItem : GridProxyAbstract<RoleDevelopProjectWeaponRecommendListItemData>
{
	private enum EComponentType
	{
		WeaponItem,
		WeaponName,
		BtnCall,
		BtnJump,
		PanelNotObtained,
		TxtNotObtained,
		BtnItemAccess,
		PanelStateGreen
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevelopProjectWeaponRecommendListItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevelopProjectWeaponRecommendListItem roleDevelopProjectWeaponRecommendListItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_018a;
					}
					roleDevelopProjectWeaponRecommendListItem.WeaponItemGrid = new SmallItemGrid();
					roleDevelopProjectWeaponRecommendListItem.WeaponItemGrid.Initialize(((UActorComponent)roleDevelopProjectWeaponRecommendListItem.GetItem(0)).GetOwner());
					roleDevelopProjectWeaponRecommendListItem.WeaponItemGrid.BindOnCanExecuteChange(roleDevelopProjectWeaponRecommendListItem.OnWeaponGridCanExecuteChange);
					roleDevelopProjectWeaponRecommendListItem.WeaponItemGrid.BindOnExtendToggleClicked(roleDevelopProjectWeaponRecommendListItem.OnClickWeaponGrid);
					roleDevelopProjectWeaponRecommendListItem.ButtonJump = new ButtonItem();
					val2 = roleDevelopProjectWeaponRecommendListItem.ButtonJump.CreateThenShowByActorAsync(((UActorComponent)roleDevelopProjectWeaponRecommendListItem.GetItem(3)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				roleDevelopProjectWeaponRecommendListItem.ButtonJump.SetFunction(roleDevelopProjectWeaponRecommendListItem.OnClickJump);
				roleDevelopProjectWeaponRecommendListItem.ButtonJump.SetLocalTextNew("RoleProject_Tips02");
				roleDevelopProjectWeaponRecommendListItem.ButtonItemAccess = new ButtonItem();
				val2 = roleDevelopProjectWeaponRecommendListItem.ButtonItemAccess.CreateThenShowByActorAsync(((UActorComponent)roleDevelopProjectWeaponRecommendListItem.GetItem(6)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
					return;
				}
				goto IL_018a;
				IL_018a:
				val.GetResult();
				roleDevelopProjectWeaponRecommendListItem.ButtonItemAccess.SetFunction(roleDevelopProjectWeaponRecommendListItem.OnClickItemAccess);
				roleDevelopProjectWeaponRecommendListItem.ButtonItemAccess.SetLocalTextNew("RoleProject_Button04");
				roleDevelopProjectWeaponRecommendListItem.ButtonItemAccess.SetRedDotVisible(bVisible: false);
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

	private RoleDevelopProjectWeaponRecommendListItemData? Data;

	private SmallItemGrid WeaponItemGrid;

	private ButtonItem ButtonJump;

	private ButtonItem ButtonItemAccess;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickCall));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Refresh(RoleDevelopProjectWeaponRecommendListItemData data, bool isSelected, int gridIndex)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		int recommendWeaponId = data.RecommendWeaponId;
		Nullable weaponConfigByItemId = WeaponConfig.Instance.GetWeaponConfigByItemId(recommendWeaponId);
		int developRoleId = data.DevelopRoleId;
		bool flag = RoleModel.Instance.IsRoleOwned(developRoleId);
		WeaponInstance weaponInstanceByRoleId = WeaponModel.Instance.GetWeaponInstanceByRoleId(developRoleId);
		bool flag2 = flag && weaponInstanceByRoleId != null && weaponInstanceByRoleId.GetItemId() == recommendWeaponId;
		List<int> weaponGachaIds = GetWeaponGachaIds(recommendWeaponId);
		bool flag3 = InventoryModel.Instance.GetItemCountByConfigId(recommendWeaponId) > 0;
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(1);
		WeaponConf value = weaponConfigByItemId.Value;
		instance.SetLocalTextNew(text, value.WeaponName);
		GetItem(7).SetUIActive(flag2);
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(!flag2 && weaponGachaIds.Count > 0);
		PropSmallItemGrid parameters = new PropSmallItemGrid
		{
			ItemConfigId = recommendWeaponId,
			Data = data
		};
		WeaponItemGrid.Apply(parameters);
		if (flag3 && !flag2)
		{
			string textId = (flag ? "RoleProject_Button05" : "RoleProject_Button06");
			ButtonJump.SetLocalTextNew(textId);
			ButtonJump.SetUiActive(flag3);
		}
		else
		{
			ButtonJump.SetUiActive(visibility: false);
		}
		UUIItem item = GetItem(4);
		if (flag3)
		{
			ButtonItemAccess.SetUiActive(visibility: false);
			item.SetUIActive(false);
			return;
		}
		Nullable weaponJumpGroupConfigByWeaponId = RoleDevConfig.Instance.GetWeaponJumpGroupConfigByWeaponId(recommendWeaponId);
		RoleDevWeaponJumpGroup value2 = weaponJumpGroupConfigByWeaponId.Value;
		if (value2.JumpPath != 0)
		{
			ButtonItem buttonItemAccess = ButtonItemAccess;
			value2 = weaponJumpGroupConfigByWeaponId.Value;
			buttonItemAccess.SetLocalTextNew(value2.PathDescribe);
			ButtonItemAccess.SetUiActive(visibility: true);
			item.SetUIActive(false);
			return;
		}
		ButtonItemAccess.SetUiActive(visibility: false);
		item.SetUIActive(true);
		if (weaponGachaIds.Count > 0)
		{
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(5);
			value2 = weaponJumpGroupConfigByWeaponId.Value;
			instance2.SetLocalTextNew(text2, value2.PathDescribe);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(5), "RoleProject_Access_None");
		}
	}

	private List<int> GetWeaponGachaIds(int weaponId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable weaponJumpGroupConfigByWeaponId = RoleDevConfig.Instance.GetWeaponJumpGroupConfigByWeaponId(weaponId);
		if (!weaponJumpGroupConfigByWeaponId.HasValue)
		{
			return new List<int>();
		}
		RoleDevWeaponJumpGroup value = weaponJumpGroupConfigByWeaponId.Value;
		int jumpType = value.JumpType;
		if (jumpType != 1 && jumpType != 2)
		{
			return new List<int>();
		}
		return RoleDevelopUtil.GetHotWeaponGachaIds(weaponId, checkValid: true);
	}

	private void OpenWeaponReplaceView()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		int developRoleId = Data.DevelopRoleId;
		int recommendWeaponId = Data.RecommendWeaponId;
		WeaponInstance weaponInstanceByRoleId = WeaponModel.Instance.GetWeaponInstanceByRoleId(developRoleId);
		WeaponModel instance = WeaponModel.Instance;
		WeaponConf value = weaponInstanceByRoleId.GetWeaponConfig().Value;
		List<WeaponItemData> weaponListFromReplace = instance.GetWeaponListFromReplace(value.WeaponType);
		int sortId = SortConfig.Instance.GetSortId(EFilterSortGroupId.UseWayWeaponResonanceAndReplace);
		Sort value2 = SortConfig.Instance.GetSortConfig(sortId).Value;
		SortResultData sortResultData = new SortResultData();
		sortResultData.SetConfigId(value2.Id);
		sortResultData.SetIsAscending(value: false);
		int ruleId = value2.GetBaseSortListBytes()[0];
		string sortRuleName = SortConfig.Instance.GetSortRuleName(ruleId, (ESortDataType)value2.DataId);
		sortResultData.SetSelectBaseSort(new SortViewBaseSort(ruleId, sortRuleName));
		SortModel.Instance.SortDataList(weaponListFromReplace, value2.Id, sortResultData);
		int num = -1;
		int num2 = -1;
		foreach (WeaponItemData item in weaponListFromReplace)
		{
			if (item.GetConfigId() != recommendWeaponId)
			{
				continue;
			}
			WeaponInstance weaponDataByIncId = WeaponModel.Instance.GetWeaponDataByIncId(item.GetUniqueId());
			if (weaponDataByIncId != null)
			{
				if (weaponDataByIncId.GetRoleId() == 0)
				{
					num2 = item.GetUniqueId();
					break;
				}
				if (num < 0)
				{
					num = item.GetUniqueId();
				}
			}
		}
		if (num2 < 0)
		{
			num2 = num;
		}
		RoleDevelopUtil.OpenWeaponReplaceView(developRoleId, num2);
	}

	private void OpenInventoryView()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		int recommendWeaponId = Data.RecommendWeaponId;
		WeaponConf value = WeaponConfig.Instance.GetWeaponConfigByItemId(recommendWeaponId).Value;
		List<WeaponItemData> weaponListFromReplace = WeaponModel.Instance.GetWeaponListFromReplace(value.WeaponType);
		int sortId = SortConfig.Instance.GetSortId(EFilterSortGroupId.UseWayWeaponResonanceAndReplace);
		Sort value2 = SortConfig.Instance.GetSortConfig(sortId).Value;
		SortResultData sortResultData = new SortResultData();
		sortResultData.SetConfigId(value2.Id);
		sortResultData.SetIsAscending(value: false);
		int ruleId = value2.GetBaseSortListBytes()[0];
		string sortRuleName = SortConfig.Instance.GetSortRuleName(ruleId, (ESortDataType)value2.DataId);
		sortResultData.SetSelectBaseSort(new SortViewBaseSort(ruleId, sortRuleName));
		SortModel.Instance.SortDataList(weaponListFromReplace, value2.Id, sortResultData);
		int? num = null;
		foreach (WeaponItemData item in weaponListFromReplace)
		{
			if (item.GetConfigId() == recommendWeaponId)
			{
				num = item.GetUniqueId();
				break;
			}
		}
		UiManager.Instance.OpenView(EUiViewName.InventoryView, num);
	}

	private void OnClickCall()
	{
		if (Data != null)
		{
			List<int> weaponGachaIds = GetWeaponGachaIds(Data.RecommendWeaponId);
			if (weaponGachaIds.Count > 0)
			{
				UiManager.Instance.OpenView(EUiViewName.GachaMainView, weaponGachaIds[0]);
			}
		}
	}

	private bool OnWeaponGridCanExecuteChange(object data, bool isForceSelected, EToggleState state)
	{
		return false;
	}

	private void OnClickWeaponGrid(MediumItemGridExtendCallback callback)
	{
		if (Data != null)
		{
			ItemController.Instance.OpenItemTipsByItemId(Data.RecommendWeaponId);
		}
	}

	private void OnClickJump(int value)
	{
		if (Data != null)
		{
			RoleDevelopProjectWeaponRecommendListItemData data = Data;
			if (RoleModel.Instance.IsRoleOwned(Data.DevelopRoleId))
			{
				OpenWeaponReplaceView();
			}
			else
			{
				OpenInventoryView();
			}
			if (data.LogRoleId.HasValue && data.LogMainPage.HasValue && data.LogSubPage.HasValue)
			{
				RoleController.Instance.LogRoleDevelopClick(data.LogRoleId.Value, data.LogMainPage.Value, data.LogSubPage.Value);
			}
		}
	}

	private void OnClickItemAccess(int value)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (Data == null)
		{
			return;
		}
		Nullable weaponJumpGroupConfigByWeaponId = RoleDevConfig.Instance.GetWeaponJumpGroupConfigByWeaponId(Data.RecommendWeaponId);
		if (weaponJumpGroupConfigByWeaponId.HasValue)
		{
			RoleDevWeaponJumpGroup value2 = weaponJumpGroupConfigByWeaponId.Value;
			if (value2.JumpType == 3)
			{
				value2 = weaponJumpGroupConfigByWeaponId.Value;
				SkipTaskManager.RunByConfigId(value2.JumpPath);
			}
		}
	}
}
