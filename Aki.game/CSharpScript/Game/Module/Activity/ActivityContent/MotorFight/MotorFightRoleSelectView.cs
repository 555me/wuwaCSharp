using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Motorcycle.Model;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;

public class MotorFightRoleSelectView : UiViewBase
{
	private class EComponents
	{
		public const int TextureBg = 0;

		public const int ItemCaption = 1;

		public const int LayoutRole = 2;

		public const int ItemRole = 3;

		public const int TextRoleName = 4;

		public const int TextBuffDesc = 5;

		public const int BtnConfirm = 6;

		public const int ItemLockPanel = 7;

		public const int TextBuffName = 8;

		public const int TextConfirmBtn = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorFightRoleSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorFightRoleSelectView motorFightRoleSelectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					motorFightRoleSelectView.ViewModel = (MotorFightLevelDetailViewModel)motorFightRoleSelectView.OpenParam;
					int selectedRoleId = motorFightRoleSelectView.ViewModel.SelectedRoleId;
					motorFightRoleSelectView.RoleData = motorFightRoleSelectView.ViewModel.ActivityData.GetMotorFightRoleData(selectedRoleId);
					motorFightRoleSelectView.CaptionItem = new PopupCaptionItem(motorFightRoleSelectView.GetItem(1));
					motorFightRoleSelectView.CaptionItem.SetCloseCallBack(motorFightRoleSelectView.OnCloseBtnClick);
					List<UniTask> list = new List<UniTask>();
					motorFightRoleSelectView.RoleLayout = new GenericLayout<MotorFightRoleItem, MotorFightRoleData>((UUILayoutBase)(object)motorFightRoleSelectView.GetVerticalLayout(2), motorFightRoleSelectView.CreateRoleItem);
					List<MotorFightRoleData> motorFightRoleList = motorFightRoleSelectView.ViewModel.ActivityData.GetMotorFightRoleList();
					list.Add(motorFightRoleSelectView.RoleLayout.RefreshByDataAsync(motorFightRoleList, playGridAnim: true));
					motorFightRoleSelectView.LockPanel = new FunctionalPanelConditionLock();
					list.Add(motorFightRoleSelectView.LockPanel.CreateByActorAsync(((UActorComponent)motorFightRoleSelectView.GetItem(7)).GetOwner()));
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

	private MotorFightLevelDetailViewModel ViewModel;

	private SkeletalObserverHandle? VehicleSkeletalHandle;

	private MotorFightRoleData RoleData;

	private PopupCaptionItem? CaptionItem;

	private GenericLayout<MotorFightRoleItem, MotorFightRoleData>? RoleLayout;

	private FunctionalPanelConditionLock? LockPanel;

	public MotorFightRoleSelectView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnConfirmBtnClick));
		BtnBindInfo = list2;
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

	protected override void OnHandlePostLoadScene(bool isSceneLoad)
	{
		if (MotorcycleUiModelUtil.Instance.CreateMotor(ref VehicleSkeletalHandle, EUiModelUseWay.MotorTakeRole))
		{
			MotorcycleUiModelUtil.Instance.AlignMotorToSceneCase(VehicleSkeletalHandle);
			RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(RoleData.TrialRoleId);
			MotorcycleUiModelUtil.Instance.LoadEquippedMotorAndRole(VehicleSkeletalHandle, roleDataById.GetRoleId(), roleDataById.GetRoleSkinId(), RoleData.AnimPath);
			MotorcycleUiModelUtil.Instance.ShowMotor(VehicleSkeletalHandle, isShow: true);
		}
	}

	protected override void OnBeforeShow()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		MotorFightLevelData levelData = ViewModel.LevelData;
		Nullable motorFightLevelType = MotorFightConfig.Instance.GetMotorFightLevelType((int)levelData.Type);
		MotorFightLevelType value = motorFightLevelType.Value;
		SetTextureByPath(value.SelectLevelStateBg, GetTexture(0));
		RoleLayout?.SelectGridProxyByKey(RoleData.Id);
		RefreshView(RoleData);
	}

	protected override void OnBeforeDestroy()
	{
		MotorcycleUiModelUtil.Instance.DestroyMotor(VehicleSkeletalHandle);
		VehicleSkeletalHandle = null;
	}

	private void RefreshView(MotorFightRoleData roleData)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		LguiUtil.Instance.SetLocalTextNew(GetText(4), roleData.RoleName);
		LguiUtil.Instance.SetLocalTextNew(GetText(8), roleData.BuffName);
		LguiUtil.Instance.SetLocalTextNew(GetText(5), roleData.BuffDesc, roleData.BuffDescParams);
		LockPanel?.SetUiActive(!roleData.IsUnLock);
		if (!roleData.IsUnLock)
		{
			string conditionGroupHintText = LevelGeneralCommons.GetConditionGroupHintText(roleData.ConditionId);
			LockPanel?.SetTextByTextId(conditionGroupHintText);
		}
		UUIButtonComponent? button = GetButton(6);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(roleData.IsUnLock);
		}
		bool flag = IsSelected(roleData.Id);
		UUIButtonComponent? button2 = GetButton(6);
		if (button2 != null)
		{
			((UUISelectableComponent)button2).SetSelfInteractive(!flag);
		}
		string textStringId = (flag ? "MotorFightGame_CharacterCondition_04" : "MotorFightGame_CharacterCondition_03");
		LguiUtil.Instance.SetLocalTextNew(GetText(9), textStringId);
	}

	private bool IsSelected(int roleId)
	{
		return ViewModel.SelectedRoleId == roleId;
	}

	private void OnToggleClickCallback(MotorFightRoleData data)
	{
		RoleData = data;
		RefreshView(data);
		PlayOrReplaySequence("Switch");
		RoleLayout?.SelectGridProxyByKey(data.Id);
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(data.TrialRoleId);
		MotorcycleUiModelUtil.Instance.RefreshRoleInMotor(VehicleSkeletalHandle, roleDataById.GetRoleId(), roleDataById.GetRoleSkinId(), data.AnimPath);
	}

	private MotorFightRoleItem CreateRoleItem()
	{
		return new MotorFightRoleItem
		{
			RecommendRoleIds = ViewModel.LevelData.RecommendRoleIds,
			OnToggleClickCallback = OnToggleClickCallback,
			IsSelected = IsSelected
		};
	}

	private void OnConfirmBtnClick()
	{
		ViewModel.SelectedRoleId = RoleData.Id;
		CloseMe();
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams[0] == "sword_role")
		{
			int index = int.Parse(configParams[1]);
			UUIItem val = (RoleLayout?.GetLayoutItemByIndex(index))?.GetRootItem();
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		return null;
	}
}
