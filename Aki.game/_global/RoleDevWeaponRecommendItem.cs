using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.RoleDev;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleDevWeaponRecommendItem : GridProxyAbstract<RoleDevWeaponRecommendItemDataBase>
{
	private enum EComponent
	{
		BtnSwitch,
		PanelWeaponType,
		IconWeaponType,
		WeaponItem,
		TxtWeaponName,
		TxtGoalLevel,
		PanelRight,
		BtnJump,
		BtnPerfectJump,
		PanelSubLayout,
		PanelSubItem,
		PanelRecommendSwitch,
		BtnCall
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevWeaponRecommendItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevWeaponRecommendItem roleDevWeaponRecommendItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					roleDevWeaponRecommendItem.ItemGrid = new SmallItemGrid();
					roleDevWeaponRecommendItem.ItemGrid.Initialize(((UActorComponent)roleDevWeaponRecommendItem.GetItem(3)).GetOwner());
					roleDevWeaponRecommendItem.ItemGrid.BindOnExtendToggleClicked(roleDevWeaponRecommendItem.OnClickedGrid);
					roleDevWeaponRecommendItem.DetailVerticalLayout = new GenericLayout<RoleDevRecommendItem, RoleDevWeaponSubRecommendItemDataBase>((UUILayoutBase)(object)roleDevWeaponRecommendItem.GetVerticalLayout(9), roleDevWeaponRecommendItem.CreateDetailItem);
					roleDevWeaponRecommendItem.BtnJumpItem = new ButtonItem();
					list.Add(roleDevWeaponRecommendItem.BtnJumpItem.CreateThenShowByActorAsync(((UActorComponent)roleDevWeaponRecommendItem.GetItem(7)).GetOwner()));
					roleDevWeaponRecommendItem.BtnJumpItem.SetFunction(roleDevWeaponRecommendItem.OnClickJump);
					roleDevWeaponRecommendItem.BtnJumpItem.SetLocalTextNew("RoleProject_Button04");
					roleDevWeaponRecommendItem.BtnPerfectJumpItem = new ButtonItem();
					list.Add(roleDevWeaponRecommendItem.BtnPerfectJumpItem.CreateThenShowByActorAsync(((UActorComponent)roleDevWeaponRecommendItem.GetItem(8)).GetOwner()));
					roleDevWeaponRecommendItem.BtnPerfectJumpItem.SetFunction(roleDevWeaponRecommendItem.OnClickJump);
					roleDevWeaponRecommendItem.BtnPerfectJumpItem.SetLocalTextNew("RoleProject_Button04");
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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

	private GenericLayout<RoleDevRecommendItem, RoleDevWeaponSubRecommendItemDataBase>? DetailVerticalLayout;

	private ButtonItem? BtnJumpItem;

	private ButtonItem? BtnPerfectJumpItem;

	public Action? OnClickBtnSwitch;

	private RoleDevWeaponRecommendItemDataBase? Data;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIVerticalLayout)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnClickSwitch)),
			(12, new Action(OnClickCall))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickedGrid(MediumItemGridExtendCallback _)
	{
		if (Data != null)
		{
			int valueOrDefault = (WeaponModel.Instance.GetWeaponInstanceByRoleId(Data.RoleId)?.GetIncId()).GetValueOrDefault();
			int? num = Data?.WeaponConfigId;
			if (valueOrDefault > 0)
			{
				ItemController.Instance.OpenItemTipsByItemUid(valueOrDefault, num.Value);
			}
			else if (num > 0)
			{
				ItemController.Instance.OpenItemTipsByItemId(num.Value);
			}
		}
	}

	public override void Refresh(RoleDevWeaponRecommendItemDataBase data, bool isSelected, int gridIndex)
	{
		Refresh(data);
	}

	public void Refresh(RoleDevWeaponRecommendItemDataBase data)
	{
		Data = data;
		RefreshSwitchBtnState(data);
		RefreshWeaponViewItem(data);
		DetailVerticalLayout.RefreshByData(data.SubRecommendItems);
	}

	private void RefreshSwitchBtnState(RoleDevWeaponRecommendItemDataBase data)
	{
		bool uIActive = !data.IsRoleObtained || data.IsWeaponHighQuality;
		GetItem(11).SetUIActive(uIActive);
	}

	public void RefreshWeaponViewItem(RoleDevWeaponRecommendItemDataBase data)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		if (!data.IsRoleObtained)
		{
			Nullable roleDevProjectConfig = RoleDevConfig.Instance.GetRoleDevProjectConfig(data.RoleId);
			if (!roleDevProjectConfig.HasValue)
			{
				return;
			}
			RoleDevConfig instance = RoleDevConfig.Instance;
			RoleDevProject value = roleDevProjectConfig.Value;
			Nullable roleDevWeaponItemConfig = instance.GetRoleDevWeaponItemConfig(value.WeaponType);
			if (!roleDevWeaponItemConfig.HasValue)
			{
				return;
			}
			SmallItemGrid? itemGrid = ItemGrid;
			RoleDevWeaponItem value2 = roleDevWeaponItemConfig.Value;
			itemGrid.SetIconByPath(value2.WeaponTypeIcon);
			ItemGrid.SetBottomTextVisible(bVisible: false);
			ItemGrid.SetQuality();
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text = GetText(4);
			value2 = roleDevWeaponItemConfig.Value;
			instance2.SetLocalTextNew(text, value2.WeaponTypeDescribe);
			UUIText? text2 = GetText(5);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(false);
			}
			GetItem(6).SetUIActive(false);
			((ULGUIBehaviour)GetButton(12)).RootUIComp.Get().SetUIActive(false);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(4), data.WeaponName);
			if (data.IsWeaponHighQuality)
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(5), "RoleProject_Tips01");
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(5), "RoleProject_Tips08");
			}
			Nullable weaponConfigByItemId = WeaponConfig.Instance.GetWeaponConfigByItemId(data.WeaponConfigId);
			if (!weaponConfigByItemId.HasValue)
			{
				return;
			}
			PropSmallItemGrid propSmallItemGrid = new PropSmallItemGrid();
			WeaponConf value3 = weaponConfigByItemId.Value;
			propSmallItemGrid.ItemConfigId = value3.ItemId;
			propSmallItemGrid.BottomTextId = "Text_LevelShow_Text";
			propSmallItemGrid.BottomTextParameter = new object[1] { data.WeaponLevel };
			propSmallItemGrid.Data = data;
			PropSmallItemGrid parameters = propSmallItemGrid;
			ItemGrid.Apply(parameters);
			GetItem(6).SetUIActive(true);
			((ULGUIBehaviour)GetButton(12)).RootUIComp.Get().SetUIActive(data.IsCall);
		}
		BtnJumpItem.SetUiActive(visibility: true);
		BtnPerfectJumpItem.SetUiActive(visibility: false);
	}

	public void SetSwitchBtnVisible(bool visible)
	{
		UUIItem? item = GetItem(11);
		if (item != null)
		{
			item.SetUIActive(visible);
		}
	}

	private RoleDevRecommendItem CreateDetailItem()
	{
		return new RoleDevRecommendItem();
	}

	private void OnClickSwitch()
	{
		OnClickBtnSwitch?.Invoke();
	}

	private void OnClickJump(int _)
	{
		WeaponInstance weaponInstanceByRoleId = WeaponModel.Instance.GetWeaponInstanceByRoleId(Data.RoleId);
		if (weaponInstanceByRoleId != null)
		{
			int value = weaponInstanceByRoleId.GetIncId().Value;
			RoleDevUtils.OpenWeaponReplaceView(Data.RoleId, value);
			RoleDevController.Instance.LogRoleDevSubPageClick(Data.RoleId, ERoleDevMainPage.Weapon, ERoleDevSubPageButton.GoToReplace);
		}
	}

	private void OnClickCall()
	{
		UiManager.Instance.OpenView(EUiViewName.GachaMainView, Data.GachaId);
	}
}
