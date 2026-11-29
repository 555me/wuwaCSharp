using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleDev;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleDevRoleViewItem : UiPanelBase
{
	private enum EComponent
	{
		SmallRoleItem,
		TxtRoleName,
		TxtGoalLevel,
		PanelItemRight,
		NormalButtonItem,
		HighLightButtonItem,
		BtnCallJump,
		PanelItemNotObtained,
		PanelItemDetailLayout,
		PanelItemList,
		TxtNotObtained
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevRoleViewItem _003C_003E4__this;

		private void MoveNext()
		{
			RoleDevRoleViewItem roleDevRoleViewItem = _003C_003E4__this;
			try
			{
				roleDevRoleViewItem.InitRoleItemGrid();
				roleDevRoleViewItem.InitDetailVerticalLayout();
				roleDevRoleViewItem.InitBtnJumpItem();
				roleDevRoleViewItem.InitBtnPerfectJumpItem();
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

	public UiBehaviorLevelSequence? UiViewSequence;

	private SmallItemGrid? RoleItemGrid;

	public Action<int>? OnClickToggleCallBack;

	public Func<int, bool>? CanClickCallBack;

	private GenericLayout<RoleDevDetailItem, IRoleDevDetailItemData>? DetailVerticalLayout;

	private RoleDevRoleViewItemDataBase? Data;

	private ButtonItem? NormalButtonItem;

	private ButtonItem? HighLightButtonItem;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIVerticalLayout)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (6, new Action(OnClickCallJumpButton)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeCreateImplement()
	{
		UiViewSequence = new UiBehaviorLevelSequence(this);
		AddUiBehavior(UiViewSequence);
	}

	public void Refresh(RoleDevRoleViewItemDataBase data)
	{
		Data = data;
		RefreshRoleItemGrid(data);
		RefreshName(data);
		RefreshCallButton(data);
		RefreshGoalLevelAndPanel(data);
		RefreshDetailList(data);
	}

	private void RefreshRoleItemGrid(RoleDevRoleViewItemDataBase data)
	{
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		if (RoleDevUtils.GetRoleTypeTagByRoleId(data.RoleId) == ERoleTypeTag.Forecast)
		{
			ForecastCharacterSmallItemGrid parameters = new ForecastCharacterSmallItemGrid
			{
				Data = data,
				RoleId = data.RoleId
			};
			RoleItemGrid.Apply(parameters);
			return;
		}
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(data.RoleId);
		if (roleConfig.HasValue)
		{
			int value = RoleModel.Instance.GetRoleInstanceById(data.RoleId)?.GetRoleSkinId() ?? 0;
			int roleLevel = data.RoleLevel;
			CharacterSmallItemGrid characterSmallItemGrid = new CharacterSmallItemGrid();
			characterSmallItemGrid.ItemConfigId = data.RoleId;
			characterSmallItemGrid.SkinId = value;
			characterSmallItemGrid.BottomTextId = "Text_LevelShow_Text";
			characterSmallItemGrid.BottomTextParameter = new object[1] { roleLevel };
			RoleInfo value2 = roleConfig.Value;
			characterSmallItemGrid.ElementId = value2.ElementId;
			characterSmallItemGrid.Data = data;
			CharacterSmallItemGrid parameters2 = characterSmallItemGrid;
			RoleItemGrid.Apply(parameters2);
		}
	}

	private void RefreshName(RoleDevRoleViewItemDataBase data)
	{
		GetText(1).SetText(data.RoleName, true);
	}

	private void RefreshCallButton(RoleDevRoleViewItemDataBase data)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(data.IsCall);
	}

	private void RefreshGoalLevelAndPanel(RoleDevRoleViewItemDataBase data)
	{
		SetGoalLevelTextAndPanel(data);
	}

	private void RefreshDetailList(RoleDevRoleViewItemDataBase data)
	{
		DetailVerticalLayout.RefreshByData(data.DetailItems);
	}

	private void SetGoalLevelTextAndPanel(RoleDevRoleViewItemDataBase data)
	{
		GetItem(3).SetUIActive(true);
		if (RoleModel.Instance.GetRoleInstanceById(data.RoleId) == null)
		{
			((UUIItem)GetText(2)).SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "RoleProject_TargetLevel", data.RoleGoalUpgradeLevel);
			UUIItem? item = GetItem(4);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUIItem? item2 = GetItem(5);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			UUIItem? item3 = GetItem(7);
			if (item3 != null)
			{
				item3.SetUIActive(true);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(10), "RoleProject_Tips07");
		}
		else if (data.RoleLevel == data.RoleGoalUpgradeLevel && !data.RoleLevelIsMax)
		{
			((UUIItem)GetText(2)).SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "RoleProject_Tips04");
			UpdateButtonStateByConditionAndMaterialEnough(data);
			UUIItem? item4 = GetItem(7);
			if (item4 != null)
			{
				item4.SetUIActive(false);
			}
		}
		else if (data.RoleLevelIsMax)
		{
			((UUIItem)GetText(2)).SetUIActive(false);
			UUIItem? item5 = GetItem(4);
			if (item5 != null)
			{
				item5.SetUIActive(false);
			}
			UUIItem? item6 = GetItem(5);
			if (item6 != null)
			{
				item6.SetUIActive(false);
			}
			GetItem(7).SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(GetText(10), "RoleProject_Tips06");
		}
		else
		{
			((UUIItem)GetText(2)).SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "RoleProject_TargetLevel", data.RoleGoalUpgradeLevel);
			UpdateButtonStateByConditionAndMaterialEnough(data);
			UUIItem? item7 = GetItem(7);
			if (item7 != null)
			{
				item7.SetUIActive(false);
			}
		}
		if (data.IsForecast)
		{
			GetItem(3).SetUIActive(false);
			((UUIItem)GetText(2)).SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "RoleProject_TargetLevel", data.RoleGoalUpgradeLevel);
		}
	}

	private void UpdateButtonStateByConditionAndMaterialEnough(RoleDevRoleViewItemDataBase data)
	{
		RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(data.RoleId);
		if (roleInstanceById != null)
		{
			if (!roleInstanceById.GetLevelData().GetRoleNeedBreakUp())
			{
				UpdateButtonByMaterialEnough(data);
				return;
			}
			if (RoleModel.Instance.GetRoleBreachState(data.RoleId) != ERoleBreachState.NoEnoughCondition)
			{
				UpdateButtonByMaterialEnough(data);
				return;
			}
			GetItem(4).SetUIActive(true);
			GetItem(5).SetUIActive(false);
			NormalButtonItem?.SetLocalTextNew("RoleProject_Button02");
		}
	}

	private void UpdateButtonByMaterialEnough(RoleDevRoleViewItemDataBase data)
	{
		if (data.IsAllMaterialEnough)
		{
			GetItem(4).SetUIActive(false);
			GetItem(5).SetUIActive(true);
			HighLightButtonItem?.SetLocalTextNew("RoleProject_Button01");
		}
		else
		{
			GetItem(4).SetUIActive(true);
			GetItem(5).SetUIActive(false);
			NormalButtonItem?.SetLocalTextNew("RoleProject_Button01");
		}
	}

	private RoleDevDetailItem CreateDetailItem()
	{
		return new RoleDevDetailItem();
	}

	private void InitRoleItemGrid()
	{
		RoleItemGrid = new SmallItemGrid();
		RoleItemGrid.Initialize(((UActorComponent)GetItem(0)).GetOwner());
		RoleItemGrid.BindOnCanExecuteChange(CanExecuteChange);
		RoleItemGrid.SetExtendToggleEnable(bEnable: false);
		RoleItemGrid.SetToggleInteractive(state: false);
	}

	private void InitDetailVerticalLayout()
	{
		DetailVerticalLayout = new GenericLayout<RoleDevDetailItem, IRoleDevDetailItemData>((UUILayoutBase)(object)GetVerticalLayout(8), CreateDetailItem);
	}

	private void InitBtnJumpItem()
	{
		NormalButtonItem = new ButtonItem(GetItem(4));
		NormalButtonItem.SetLocalTextNew("RoleProject_Button01");
		NormalButtonItem.SetFunction((int _) =>
		{
			OnClickJumpButton();
		});
	}

	private void InitBtnPerfectJumpItem()
	{
		HighLightButtonItem = new ButtonItem(GetItem(5));
		HighLightButtonItem.SetLocalTextNew("RoleProject_Button01");
		HighLightButtonItem.SetFunction((int _) =>
		{
			OnClickJumpButton();
		});
	}

	private void OnClickJumpButton()
	{
		int roleId = Data.RoleId;
		if (RoleModel.Instance.GetRoleInstanceById(roleId) != null)
		{
			RoleDevController.Instance.LogRoleDevSubPageClick(roleId, ERoleDevMainPage.Role, ERoleDevSubPageButton.RoleGoToCultivation);
			RoleViewViewModel roleViewViewModel = new RoleViewViewModel(roleId, isNeedLoadRole: false);
			roleViewViewModel.FadeInCurveId = ERoleFadeCurveDefine.RoleFadeInCurve;
			roleViewViewModel.FadeOutCurveId = ERoleFadeCurveDefine.RoleFadeOutCurve;
			roleViewViewModel.NeedShowOnViewPlayingStartSequence = true;
			roleViewViewModel.NeedHideOnViewPlayingCloseSequence = true;
			if (Data.IsCanUpgrade)
			{
				RoleController.Instance.OpenRoleViewByViewModel(EUiViewName.RoleLevelUpView, roleViewViewModel);
			}
			else if (Data.IsCanBreach)
			{
				RoleController.Instance.OpenRoleViewByViewModel(EUiViewName.RoleBreachView, roleViewViewModel);
			}
		}
	}

	private void OnClickCallJumpButton()
	{
		UiManager.Instance.OpenView(EUiViewName.GachaMainView, Data.GachaId);
	}

	private bool CanExecuteChange(object? _1, bool _2, EToggleState _3)
	{
		return false;
	}
}
