using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.RoleUi.RoleDevelop.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public class RoleDevelopProjectOverviewWeaponInfoPanel : RoleDevelopProjectOverviewBaseInfoPanel
{
	private enum EComponentType
	{
		JumpButton,
		EquipWeaponItem,
		RecommendWeaponItem1,
		RecommendWeaponItem2,
		RecommendWeaponItem3
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevelopProjectOverviewWeaponInfoPanel _003C_003E4__this;

		private void MoveNext()
		{
			RoleDevelopProjectOverviewWeaponInfoPanel roleDevelopProjectOverviewWeaponInfoPanel = _003C_003E4__this;
			try
			{
				roleDevelopProjectOverviewWeaponInfoPanel.EquipWeaponGrid = new SmallItemGrid();
				roleDevelopProjectOverviewWeaponInfoPanel.EquipWeaponGrid.Initialize(((UActorComponent)roleDevelopProjectOverviewWeaponInfoPanel.GetItem(1)).GetOwner());
				roleDevelopProjectOverviewWeaponInfoPanel.EquipWeaponGrid.BindOnCanExecuteChange(roleDevelopProjectOverviewWeaponInfoPanel.OnWeaponGridCanExecuteChange);
				roleDevelopProjectOverviewWeaponInfoPanel.EquipWeaponGrid.BindOnExtendToggleClicked(roleDevelopProjectOverviewWeaponInfoPanel.OnClickEquipWeaponGrid);
				int[] array = new int[3] { 2, 3, 4 };
				for (int i = 0; i < array.Length; i++)
				{
					RoleDevelopProjectOverviewWeaponInfoPanel roleDevelopProjectOverviewWeaponInfoPanel2 = roleDevelopProjectOverviewWeaponInfoPanel;
					int slotIndex = i;
					SmallItemGrid smallItemGrid = new SmallItemGrid();
					smallItemGrid.Initialize(((UActorComponent)roleDevelopProjectOverviewWeaponInfoPanel.GetItem(array[i])).GetOwner());
					smallItemGrid.BindOnCanExecuteChange(roleDevelopProjectOverviewWeaponInfoPanel.OnWeaponGridCanExecuteChange);
					smallItemGrid.BindOnExtendToggleClicked((MediumItemGridExtendCallback _) =>
					{
						roleDevelopProjectOverviewWeaponInfoPanel2.OnClickRecommendWeaponGrid(slotIndex);
					});
					roleDevelopProjectOverviewWeaponInfoPanel.RecommendWeaponGrids.Add(smallItemGrid);
				}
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

	private SmallItemGrid EquipWeaponGrid;

	private readonly List<SmallItemGrid> RecommendWeaponGrids = new List<SmallItemGrid>();

	private readonly List<int> RecommendWeaponIds = new List<int>();

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickJumpButton));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRefreshPanel(bool forceRefresh)
	{
		RefreshEquipWeapon();
		RefreshRecommendWeapon();
	}

	private void RefreshEquipWeapon()
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		RoleDevelopRoleBaseData developRoleData = Data.GetDevelopRoleData();
		WeaponInstance weaponInstance = developRoleData.GetWeaponInstance();
		EquipWeaponGrid.SetToggleInteractive(weaponInstance != null);
		if (weaponInstance != null)
		{
			EquipWeaponGrid.Apply(new WeaponSmallItemGrid
			{
				ItemConfigId = weaponInstance.GetItemId(),
				Level = developRoleData.GetWeaponLevel(),
				ResonanceLevel = weaponInstance.GetResonanceLevel(),
				Data = Data
			});
		}
		else
		{
			int weaponType = Data.GetProjectData().GetWeaponType();
			Nullable roleDevWeaponItemConfig = RoleDevConfig.Instance.GetRoleDevWeaponItemConfig(weaponType);
			SmallItemGrid equipWeaponGrid = EquipWeaponGrid;
			RoleDevWeaponItem value = roleDevWeaponItemConfig.Value;
			equipWeaponGrid.SetIconByPath(value.WeaponTypeIcon);
			EquipWeaponGrid.SetBottomTextVisible(bVisible: false);
			EquipWeaponGrid.SetQuality();
		}
	}

	private void RefreshRecommendWeapon()
	{
		RecommendWeaponIds.Clear();
		RecommendWeaponIds.AddRange(RoleDevConfig.Instance.GetWeaponRecommendListConfig(Data.GetId()));
		int? num = Data.GetDevelopRoleData().GetWeaponInstance()?.GetItemId();
		for (int i = 0; i < RecommendWeaponGrids.Count; i++)
		{
			SmallItemGrid smallItemGrid = RecommendWeaponGrids[i];
			if (i >= RecommendWeaponIds.Count)
			{
				smallItemGrid.SetUiActive(visibility: false);
				continue;
			}
			smallItemGrid.SetUiActive(visibility: true);
			int num2 = RecommendWeaponIds[i];
			smallItemGrid.Apply(new WeaponSmallItemGrid
			{
				ItemConfigId = num2,
				IsWeaponFlagVisible = (num2 == num),
				Data = Data
			});
		}
	}

	private bool OnWeaponGridCanExecuteChange(object? data, bool isForceSelected, EToggleState state)
	{
		return false;
	}

	private void OnClickEquipWeaponGrid(MediumItemGridExtendCallback callbackParameter)
	{
		WeaponInstance weaponInstance = Data?.GetDevelopRoleData().GetWeaponInstance();
		if (weaponInstance != null)
		{
			int valueOrDefault = weaponInstance.GetIncId().GetValueOrDefault();
			if (valueOrDefault > 0)
			{
				ItemController.Instance.OpenItemTipsByItemUid(valueOrDefault, weaponInstance.GetItemId());
			}
			else
			{
				ItemController.Instance.OpenItemTipsByItemId(weaponInstance.GetItemId());
			}
		}
	}

	private void OnClickRecommendWeaponGrid(int index)
	{
		if (index < RecommendWeaponIds.Count)
		{
			ItemController.Instance.OpenItemTipsByItemId(RecommendWeaponIds[index]);
		}
	}

	private void OnClickJumpButton()
	{
		SwitchCategory(ERoleDevelopCategoryType.Weapon);
		RoleController.Instance.LogRoleDevelopClick(Data.GetId(), ERoleDevelopCategoryType.Overview, ERoleDevelopLogSubPage.OverviewWeaponPageJump);
	}
}
