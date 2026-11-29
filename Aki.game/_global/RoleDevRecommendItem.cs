using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.RoleDev;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleDevRecommendItem : GridProxyAbstract<RoleDevWeaponSubRecommendItemDataBase>
{
	private enum EComponent
	{
		WeaponItem,
		WeaponName,
		BtnCall,
		BtnJump,
		PanelNotObtained,
		TxtNotObtained,
		BtnMoonCard,
		PanelStateGreen
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevRecommendItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevRecommendItem roleDevRecommendItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleDevRecommendItem.ButtonJump = new ButtonItem();
					roleDevRecommendItem.ButtonMoonCard = new ButtonItem();
					roleDevRecommendItem.ItemGrid = new SmallItemGrid();
					roleDevRecommendItem.ItemGrid.Initialize(((UActorComponent)roleDevRecommendItem.GetItem(0)).GetOwner());
					roleDevRecommendItem.ItemGrid.BindOnExtendToggleClicked(roleDevRecommendItem.OnClickedGrid);
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						roleDevRecommendItem.ButtonJump.CreateThenShowByActorAsync(((UActorComponent)roleDevRecommendItem.GetItem(3)).GetOwner()),
						roleDevRecommendItem.ButtonMoonCard.CreateThenShowByActorAsync(((UActorComponent)roleDevRecommendItem.GetItem(6)).GetOwner())
					});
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

	private ButtonItem? ButtonJump;

	private ButtonItem? ButtonMoonCard;

	private SmallItemGrid? ItemGrid;

	private RoleDevWeaponSubRecommendItemDataBase? Data;

	private int ItemIndexInternal;

	public int ItemIndex => ItemIndexInternal;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (2, new Action(OnClickCall)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickedGrid(MediumItemGridExtendCallback _)
	{
		int? num = Data?.WeaponId;
		if (num.HasValue)
		{
			ItemController.Instance.OpenItemTipsByItemId(num.Value);
		}
	}

	protected override void OnStart()
	{
		InitUiVisibility();
		InitButton();
	}

	private void InitUiVisibility()
	{
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(7);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	private void InitButton()
	{
		ButtonJump.SetFunction(OnClickJump);
		ButtonJump.SetLocalTextNew("RoleProject_Tips02");
		ButtonMoonCard.SetFunction(OnClickMoonCard);
		ButtonMoonCard.SetLocalTextNew("RoleProject_Button04");
		ButtonMoonCard.SetRedDotVisible(bVisible: false);
	}

	public override void Refresh(RoleDevWeaponSubRecommendItemDataBase data, bool isSelected, int gridIndex)
	{
		Data = data;
		ItemIndexInternal = gridIndex;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.WeaponName);
		RefreshPanel(data);
	}

	private void RefreshPanel(RoleDevWeaponSubRecommendItemDataBase data)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(data.IsEquipped);
		}
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(!data.IsEquipped && data.IsCall);
		RefreshJumpButton(data);
		RefreshPathButton(data);
		RefreshItemGrid(data);
	}

	private void RefreshItemGrid(RoleDevWeaponSubRecommendItemDataBase data)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Nullable weaponConfigByItemId = WeaponConfig.Instance.GetWeaponConfigByItemId(data.WeaponId);
		if (weaponConfigByItemId.HasValue)
		{
			PropSmallItemGrid propSmallItemGrid = new PropSmallItemGrid();
			WeaponConf value = weaponConfigByItemId.Value;
			propSmallItemGrid.ItemConfigId = value.ItemId;
			propSmallItemGrid.Data = data;
			PropSmallItemGrid parameters = propSmallItemGrid;
			ItemGrid.Apply(parameters);
		}
	}

	private void RefreshJumpButton(RoleDevWeaponSubRecommendItemDataBase data)
	{
		if (ButtonJump != null)
		{
			if (data.IsObtained && !data.IsEquipped)
			{
				string textId = (data.HasRole ? "RoleProject_Button05" : "RoleProject_Button06");
				ButtonJump.SetLocalTextNew(textId);
				int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(Data.WeaponId);
				ButtonJump.SetUiActive(itemCountByConfigId > 0);
			}
			else
			{
				ButtonJump.SetUiActive(visibility: false);
			}
		}
	}

	private void RefreshPathButton(RoleDevWeaponSubRecommendItemDataBase data)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(4);
		if (InventoryModel.Instance.GetItemCountByConfigId(data.WeaponId) > 0)
		{
			ButtonMoonCard.SetUiActive(visibility: false);
			item.SetUIActive(false);
			return;
		}
		RoleDevWeaponJumpGroup val;
		if (data.WeaponJumpGroupConfig.HasValue)
		{
			val = data.WeaponJumpGroupConfig.Value;
			if (val.JumpPath != 0)
			{
				ButtonItem? buttonMoonCard = ButtonMoonCard;
				val = data.WeaponJumpGroupConfig.Value;
				buttonMoonCard.SetLocalTextNew(val.PathDescribe);
				ButtonMoonCard.SetUiActive(visibility: true);
				item.SetUIActive(false);
				return;
			}
		}
		ButtonMoonCard.SetUiActive(visibility: false);
		item.SetUIActive(true);
		if (data.WeaponJumpGroupConfig.HasValue && !data.IsCall)
		{
			val = data.WeaponJumpGroupConfig.Value;
			if (val.JumpType == 1)
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(5), "RoleProject_Access_None");
				return;
			}
		}
		Nullable weaponJumpGroupConfig = data.WeaponJumpGroupConfig;
		object obj;
		if (!weaponJumpGroupConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			val = weaponJumpGroupConfig.GetValueOrDefault();
			obj = val.PathDescribe;
		}
		if (obj == null)
		{
			obj = "";
		}
		string textStringId = (string)obj;
		LguiUtil.Instance.SetLocalTextNew(GetText(5), textStringId);
	}

	private void OnClickCall()
	{
		RoleDevWeaponSubRecommendItemDataBase? data = Data;
		if (data != null && data.GachaId > 0)
		{
			JumpToGachaInterface();
		}
	}

	private void OnClickJump(int _)
	{
		if (Data != null)
		{
			if (Data.HasRole)
			{
				JumpToWeaponReplaceInterface();
			}
			else
			{
				JumpToBackpackInterface();
			}
			ERoleDevSubPageButton eRoleDevSubPageButton = ERoleDevSubPageButton.GoToEquip1;
			eRoleDevSubPageButton = ItemIndex switch
			{
				0 => ERoleDevSubPageButton.GoToEquip1, 
				1 => ERoleDevSubPageButton.GoToEquip2, 
				2 => ERoleDevSubPageButton.GoToEquip3, 
				_ => ERoleDevSubPageButton.GoToEquip1, 
			};
			RoleDevController.Instance.LogRoleDevSubPageClick(Data.RoleId, ERoleDevMainPage.Weapon, eRoleDevSubPageButton);
		}
	}

	private void JumpToWeaponReplaceInterface()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		WeaponInstance weaponInstanceByRoleId = WeaponModel.Instance.GetWeaponInstanceByRoleId(Data.RoleId);
		if (weaponInstanceByRoleId == null)
		{
			return;
		}
		WeaponModel instance = WeaponModel.Instance;
		WeaponConf value = weaponInstanceByRoleId.GetWeaponConfig().Value;
		List<WeaponItemData> weaponListFromReplace = instance.GetWeaponListFromReplace(value.WeaponType);
		int sortId = SortConfig.Instance.GetSortId(EFilterSortGroupId.UseWayWeaponResonanceAndReplace);
		Nullable sortConfig = SortConfig.Instance.GetSortConfig(sortId);
		if (!sortConfig.HasValue)
		{
			return;
		}
		SortResultData sortResultData = new SortResultData();
		Sort value2 = sortConfig.Value;
		sortResultData.SetConfigId(value2.Id);
		sortResultData.SetIsAscending(value: false);
		value2 = sortConfig.Value;
		int ruleId = value2.BaseSortList()[0];
		SortConfig instance2 = SortConfig.Instance;
		value2 = sortConfig.Value;
		string sortRuleName = instance2.GetSortRuleName(ruleId, (ESortDataType)value2.DataId);
		sortResultData.SetSelectBaseSort(new SortViewBaseSort(ruleId, sortRuleName));
		SortModel instance3 = SortModel.Instance;
		value2 = sortConfig.Value;
		instance3.SortDataList(weaponListFromReplace, value2.Id, sortResultData);
		int num = -1;
		int num2 = -1;
		foreach (WeaponItemData item in weaponListFromReplace)
		{
			if (item.GetConfigId() != Data.WeaponId)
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
		RoleDevUtils.OpenWeaponReplaceView(Data.RoleId, num2);
	}

	private void JumpToBackpackInterface()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		Nullable weaponConfigByItemId = WeaponConfig.Instance.GetWeaponConfigByItemId(Data.WeaponId);
		if (!weaponConfigByItemId.HasValue)
		{
			return;
		}
		WeaponModel instance = WeaponModel.Instance;
		WeaponConf value = weaponConfigByItemId.Value;
		List<WeaponItemData> weaponListFromReplace = instance.GetWeaponListFromReplace(value.WeaponType);
		int sortId = SortConfig.Instance.GetSortId(EFilterSortGroupId.UseWayWeaponResonanceAndReplace);
		Nullable sortConfig = SortConfig.Instance.GetSortConfig(sortId);
		if (!sortConfig.HasValue)
		{
			return;
		}
		SortResultData sortResultData = new SortResultData();
		Sort value2 = sortConfig.Value;
		sortResultData.SetConfigId(value2.Id);
		sortResultData.SetIsAscending(value: false);
		value2 = sortConfig.Value;
		int ruleId = value2.BaseSortList()[0];
		SortConfig instance2 = SortConfig.Instance;
		value2 = sortConfig.Value;
		string sortRuleName = instance2.GetSortRuleName(ruleId, (ESortDataType)value2.DataId);
		sortResultData.SetSelectBaseSort(new SortViewBaseSort(ruleId, sortRuleName));
		SortModel instance3 = SortModel.Instance;
		value2 = sortConfig.Value;
		instance3.SortDataList(weaponListFromReplace, value2.Id, sortResultData);
		int? num = null;
		foreach (WeaponItemData item in weaponListFromReplace)
		{
			if (item.GetConfigId() == Data.WeaponId)
			{
				num = item.GetUniqueId();
				break;
			}
		}
		UiManager.Instance.OpenView(EUiViewName.InventoryView, num);
	}

	private void OnClickMoonCard(int _)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		RoleDevWeaponSubRecommendItemDataBase? data = Data;
		if (data != null && data.WeaponJumpGroupConfig.HasValue)
		{
			RoleDevWeaponJumpGroup value = Data.WeaponJumpGroupConfig.Value;
			if (value.JumpType == 3)
			{
				value = Data.WeaponJumpGroupConfig.Value;
				JumpToConfiguredPath(value.JumpPath);
			}
		}
	}

	private void JumpToConfiguredPath(int jumpPath)
	{
		RunByConfigId(jumpPath);
	}

	private void RunByConfigId(int id, object? @params = null)
	{
		SkipTaskManager.RunByConfigId(id, @params);
	}

	private void JumpToGachaInterface()
	{
		UiManager.Instance.OpenView(EUiViewName.GachaMainView, Data.GachaId);
	}
}
