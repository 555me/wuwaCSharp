using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.RoleDev;
using CSharpScript.Game.Module.RoleUi.RoleDevelop;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleDevWeaponDevItem : GridProxyAbstract<RoleDevWeaponDevItemDataBase>
{
	private enum EComponent
	{
		PanelSwitch,
		BtnSwitch,
		PanelWeaponType,
		IconWeaponType,
		WeaponItem,
		TxtWeaponName,
		TxtGoalLevel,
		BtnJump,
		BtnPerfectJump,
		PanelDetailLayout,
		PanelDetailItem,
		BtnCall,
		RightItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevWeaponDevItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevWeaponDevItem roleDevWeaponDevItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					roleDevWeaponDevItem.ItemGrid = new SmallItemGrid();
					roleDevWeaponDevItem.ItemGrid.Initialize(((UActorComponent)roleDevWeaponDevItem.GetItem(4)).GetOwner());
					roleDevWeaponDevItem.DetailVerticalLayout = new GenericLayout<RoleDevDetailItem, IRoleDevDetailItemData>((UUILayoutBase)(object)roleDevWeaponDevItem.GetVerticalLayout(9), roleDevWeaponDevItem.CreateDetailItem);
					roleDevWeaponDevItem.NormalButtonItem = new ButtonItem();
					list.Add(roleDevWeaponDevItem.NormalButtonItem.CreateThenShowByActorAsync(((UActorComponent)roleDevWeaponDevItem.GetItem(7)).GetOwner()));
					roleDevWeaponDevItem.NormalButtonItem.SetFunction(roleDevWeaponDevItem.OnClickDevJump);
					roleDevWeaponDevItem.HighLightButtonItem = new ButtonItem();
					list.Add(roleDevWeaponDevItem.HighLightButtonItem.CreateThenShowByActorAsync(((UActorComponent)roleDevWeaponDevItem.GetItem(8)).GetOwner()));
					roleDevWeaponDevItem.HighLightButtonItem.SetFunction(roleDevWeaponDevItem.OnClickDevJump);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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

	private SmallItemGrid? ItemGrid;

	private GenericLayout<RoleDevDetailItem, IRoleDevDetailItemData>? DetailVerticalLayout;

	private int? RoleId;

	private RoleDevWeaponDevItemDataBase? Data;

	private ButtonItem? NormalButtonItem;

	private ButtonItem? HighLightButtonItem;

	public Action? OnClickBtnSwitch;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUISprite)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIVerticalLayout)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIButtonComponent)),
			(12, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(1, new Action(OnClickSwitch)),
			(11, new Action(OnClickCall))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickedGrid(MediumItemGridExtendCallback _)
	{
		if (Data != null)
		{
			int valueOrDefault = (WeaponModel.Instance.GetWeaponInstanceByRoleId(RoleId.Value)?.GetIncId()).GetValueOrDefault();
			int? num = Data?.WeaponConfigId;
			if (valueOrDefault > 0)
			{
				ItemController.Instance.OpenItemTipsByItemUid(valueOrDefault, num.Value);
			}
			else
			{
				ItemController.Instance.OpenItemTipsByItemId(num.GetValueOrDefault());
			}
		}
	}

	public override void Refresh(RoleDevWeaponDevItemDataBase data, bool isSelected, int gridIndex)
	{
		Refresh(data);
	}

	public void Refresh(RoleDevWeaponDevItemDataBase data)
	{
		Data = data;
		RoleId = data.RoleId;
		RefreshItemGrid(data);
		RefreshWeaponViewItem(data);
	}

	public void RefreshItemGrid(RoleDevWeaponDevItemDataBase data)
	{
		int weaponConfigId = data.WeaponConfigId;
		ItemGrid?.SetExtendToggleEnable(weaponConfigId > 0);
		ItemGrid?.SetToggleInteractive(weaponConfigId > 0);
		if (weaponConfigId > 0)
		{
			ItemGrid?.BindOnExtendToggleClicked(OnClickedGrid);
		}
	}

	public void RefreshWeaponViewItem(RoleDevWeaponDevItemDataBase data)
	{
		RefreshWeaponDisplay(data);
		RefreshGoalLevelText(data);
		DetailVerticalLayout.RefreshByData(data.DetailItems);
	}

	private void RefreshWeaponDisplay(RoleDevWeaponDevItemDataBase data)
	{
		switch (data.RoleType)
		{
		case ERoleDevDataType.Obtained:
			RefreshObtainedWeapon(data);
			break;
		case ERoleDevDataType.NotObtained:
			RefreshNotObtainedWeapon(data);
			break;
		case ERoleDevDataType.Forecast:
			RefreshForecastWeapon(data);
			break;
		}
	}

	private void RefreshNotObtainedWeapon(RoleDevWeaponDevItemDataBase data)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		GetItem(12).SetUIActive(false);
		Nullable roleDevProjectConfig = RoleDevConfig.Instance.GetRoleDevProjectConfig(data.RoleId);
		if (roleDevProjectConfig.HasValue)
		{
			RoleDevConfig instance = RoleDevConfig.Instance;
			RoleDevProject value = roleDevProjectConfig.Value;
			Nullable roleDevWeaponItemConfig = instance.GetRoleDevWeaponItemConfig(value.WeaponType);
			if (roleDevWeaponItemConfig.HasValue)
			{
				RoleDevWeaponItem value2 = roleDevWeaponItemConfig.Value;
				string weaponTypeIcon = value2.WeaponTypeIcon;
				value2 = roleDevWeaponItemConfig.Value;
				SetWeaponIconAndName(weaponTypeIcon, value2.WeaponTypeDescribe);
				SetNotObtainedButtonStates(data);
			}
		}
	}

	private void RefreshObtainedWeapon(RoleDevWeaponDevItemDataBase data)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		GetItem(12).SetUIActive(true);
		Nullable weaponConfigByItemId = WeaponConfig.Instance.GetWeaponConfigByItemId(data.WeaponConfigId);
		if (weaponConfigByItemId.HasValue)
		{
			ApplyWeaponItemGrid(weaponConfigByItemId.Value, data);
			SetWeaponName(data.WeaponName);
			SetObtainedButtonStates(data);
		}
	}

	private void RefreshForecastWeapon(RoleDevWeaponDevItemDataBase data)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		GetItem(12).SetUIActive(false);
		IRoleDevProsProjectConfig roleDevProsProjectConfig = RoleDevConfig.Instance.GetRoleDevProsProjectConfig(data.RoleId);
		if (roleDevProsProjectConfig != null)
		{
			Nullable roleDevWeaponItemConfig = RoleDevConfig.Instance.GetRoleDevWeaponItemConfig(roleDevProsProjectConfig.WeaponType);
			if (roleDevWeaponItemConfig.HasValue)
			{
				RoleDevWeaponItem value = roleDevWeaponItemConfig.Value;
				string weaponTypeIcon = value.WeaponTypeIcon;
				value = roleDevWeaponItemConfig.Value;
				SetWeaponIconAndName(weaponTypeIcon, value.WeaponTypeDescribe);
				SetNotObtainedButtonStates(data);
			}
		}
	}

	private void SetWeaponIconAndName(string iconPath, string weaponName)
	{
		ItemGrid.SetIconByPath(iconPath);
		LguiUtil.Instance.SetLocalTextNew(GetText(5), weaponName);
		ItemGrid.SetBottomTextVisible(bVisible: false);
		ItemGrid.SetQuality();
	}

	private void SetNotObtainedButtonStates(RoleDevWeaponDevItemDataBase data)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		bool flag = data.RoleType == ERoleDevDataType.Forecast;
		((ULGUIBehaviour)GetButton(11)).RootUIComp.Get().SetUIActive(false);
		GetItem(0).SetUIActive(!flag);
		GetItem(7).SetUIActive(false);
		GetItem(8).SetUIActive(false);
	}

	private void ApplyWeaponItemGrid(WeaponConf weaponConfig, RoleDevWeaponDevItemDataBase data)
	{
		PropSmallItemGrid propSmallItemGrid = new PropSmallItemGrid();
		propSmallItemGrid.ItemConfigId = weaponConfig.ItemId;
		propSmallItemGrid.BottomTextId = "Text_LevelShow_Text";
		propSmallItemGrid.BottomTextParameter = new object[1] { data.WeaponLevel };
		propSmallItemGrid.Data = data;
		PropSmallItemGrid parameters = propSmallItemGrid;
		ItemGrid.Apply(parameters);
	}

	private void SetWeaponName(string weaponName)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(5), weaponName);
	}

	private void SetObtainedButtonStates(RoleDevWeaponDevItemDataBase data)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(11)).RootUIComp.Get().SetUIActive(data.IsCall);
		RefreshButtonTexts(data);
		bool isHighQuality = data.IsHighQuality;
		GetItem(0).SetUIActive(isHighQuality);
	}

	private void RefreshGoalLevelText(RoleDevWeaponDevItemDataBase data)
	{
		UUIText text = GetText(6);
		if (data.WeaponLevel == data.WeaponGoalUpgradeLevel && !data.WeaponIsMaxLevel)
		{
			LguiUtil.Instance.SetLocalTextNew(text, "RoleProject_Tips04");
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(text, "RoleProject_TargetLevel", data.WeaponGoalUpgradeLevel);
		}
		((UUIItem)text).SetUIActive(!data.WeaponIsMaxLevel);
	}

	private void RefreshButtonTexts(RoleDevWeaponDevItemDataBase data)
	{
		int num;
		string text;
		if (data.WeaponLevel != data.WeaponGoalUpgradeLevel || data.WeaponIsMaxLevel)
		{
			num = (data.WeaponIsMaxLevel ? 1 : 0);
			if (num == 0)
			{
				text = "RoleProject_Button01";
				goto IL_002e;
			}
		}
		else
		{
			num = 1;
		}
		text = "RoleProject_Button02";
		goto IL_002e;
		IL_002e:
		string textId = text;
		NormalButtonItem?.SetLocalTextNew(textId);
		HighLightButtonItem?.SetLocalTextNew(textId);
		if (num != 0)
		{
			NormalButtonItem?.SetUiActive(visibility: true);
			HighLightButtonItem?.SetUiActive(visibility: false);
		}
		else
		{
			NormalButtonItem?.SetUiActive(!data.IsAllMaterialEnough);
			HighLightButtonItem?.SetUiActive(data.IsAllMaterialEnough);
		}
		NormalButtonItem?.SetFunction(OnClickDevJump);
		HighLightButtonItem?.SetFunction(OnClickDevJump);
	}

	private RoleDevDetailItem CreateDetailItem()
	{
		return new RoleDevDetailItem();
	}

	private void OpenWeaponRootView()
	{
		WeaponInstance weaponInstanceByRoleId = WeaponModel.Instance.GetWeaponInstanceByRoleId(RoleId.Value);
		if (weaponInstanceByRoleId != null)
		{
			int skinIdByRoleId = WeaponSkinModel.Instance.GetSkinIdByRoleId(weaponInstanceByRoleId.GetRoleId());
			WeaponRootViewParam param = new WeaponRootViewParam
			{
				WeaponIncId = weaponInstanceByRoleId.GetIncId().Value,
				WeaponSkinId = skinIdByRoleId,
				IsFromRoleRootView = false
			};
			UiManager.Instance.OpenView(EUiViewName.WeaponRootView, param);
		}
	}

	private void OnClickSwitch()
	{
		OnClickBtnSwitch?.Invoke();
	}

	private void OnClickDevJump(int _)
	{
		bool flag = (Data.WeaponLevel == Data.WeaponGoalUpgradeLevel && !Data.WeaponIsMaxLevel) || Data.WeaponIsMaxLevel;
		RoleDevController.Instance.LogRoleDevSubPageClick(RoleId.Value, ERoleDevMainPage.Weapon, flag ? ERoleDevSubPageButton.WeaponGoToView : ERoleDevSubPageButton.WeaponGoToCultivation);
		OpenWeaponRootView();
	}

	private void OnClickCall()
	{
		UiManager.Instance.OpenView(EUiViewName.GachaMainView, Data.GachaId);
	}
}
