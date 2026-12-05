using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MotorcycleTogetherView : UiViewBase
{
	private class EComponents
	{
		public const int CaptionItem = 0;

		public const int SwitchGroupItem = 1;

		public const int RoleLoopScrollView = 2;

		public const int RoleItem = 3;

		public const int BtnConfirm = 4;

		public const int BtnExit = 5;

		public const int EmptyItem = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExitRideShareMode_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleTogetherView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Expected Obj, but got Unknown
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleTogetherView motorcycleTogetherView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					val2 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.Common, ELoadingPerform.CameraFade, "ExitRideShareMode", ShipTogetherModel.Instance.MotorSharingRideBlackScreenLoad);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExitRideShareMode_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_009a;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009a;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0129;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0199;
					}
					IL_0199:
					val.GetResult();
					break;
					IL_009a:
					val.GetResult();
					if (!ShipTogetherModel.Instance.RiderSharingState)
					{
						break;
					}
					motorcycleTogetherView.ExitRideSharePromise = new CustomPromise();
					EventSystem.Instance.Emit(EEventName.OnMovieMotorRideSharingModeChangeRequest, p1: false, p2: false);
					val2 = motorcycleTogetherView.ExitRideSharePromise.Promise;
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExitRideShareMode_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_0129;
					IL_0129:
					val.GetResult();
					val2 = TimerSystem.GameplayTimeInstance.Wait(ShipTogetherModel.Instance.MotorSharingRideBlackScreenQuit * 1000f, (Stat)null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExitRideShareMode_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_0199;
				}
				LevelLoadingController.Instance.CloseLoading(ELoadingReason.Common, "ExitRideShareMode");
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleTogetherView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleTogetherView CS_0024_003C_003E8__locals20 = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUILoopScrollViewComponent? loopScrollViewComponent;
				AActor owner;
				switch (num)
				{
				default:
					CS_0024_003C_003E8__locals20.CaptionItem = new PopupCaptionItem();
					val2 = CS_0024_003C_003E8__locals20.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals20.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_0096;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0096;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0170;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0170:
					val.GetResult();
					CS_0024_003C_003E8__locals20.ButtonConfirm = new ButtonItem();
					val2 = CS_0024_003C_003E8__locals20.ButtonConfirm.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals20.GetButton(4)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					break;
					IL_0096:
					val.GetResult();
					CS_0024_003C_003E8__locals20.CaptionItem.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals20.CloseMe();
					});
					loopScrollViewComponent = CS_0024_003C_003E8__locals20.GetLoopScrollViewComponent(2);
					owner = ((UActorComponent)CS_0024_003C_003E8__locals20.GetItem(3)).GetOwner();
					CS_0024_003C_003E8__locals20.RoleScrollView = new LoopScrollView<MotorcycleTogetherRoleItem, RoleInstance>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CS_0024_003C_003E8__locals20.CreateLoopItem, isAsync: true);
					CS_0024_003C_003E8__locals20.AreaSwitchGroupItem = new AreaSwitchGroupItem();
					CS_0024_003C_003E8__locals20.AreaSwitchGroupItem.OnSwitchCallBack = CS_0024_003C_003E8__locals20.OnSwitchArea;
					val2 = CS_0024_003C_003E8__locals20.AreaSwitchGroupItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals20.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_0170;
				}
				val.GetResult();
				CS_0024_003C_003E8__locals20.ButtonConfirm.SetFunction(CS_0024_003C_003E8__locals20.OnClickConfirmBtn);
				CS_0024_003C_003E8__locals20.InitAreaList();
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

	private PopupCaptionItem? CaptionItem;

	private AreaSwitchGroupItem? AreaSwitchGroupItem;

	private LoopScrollView<MotorcycleTogetherRoleItem, RoleInstance>? RoleScrollView;

	private ButtonItem? ButtonConfirm;

	private int CurrentSelectRoleId;

	private CustomPromise? ExitRideSharePromise;

	public MotorcycleTogetherView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUILoopScrollViewComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (5, new Action(OnClickExitBtn)) };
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

	private void InitAreaList()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<MotorRoleCategory> readOnlyList = ConfigMotorRoleCategoryAll.GetConfigList(true);
		if (readOnlyList == null)
		{
			readOnlyList = new List<MotorRoleCategory>();
		}
		List<MotorRoleCategory> list = new List<MotorRoleCategory>(readOnlyList);
		list.Sort((MotorRoleCategory a, MotorRoleCategory b) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			MotorRoleCategory val = a;
			MotorRoleCategory val2 = b;
			return val.SortId - val2.SortId;
		});
		List<int> list2 = new List<int>();
		foreach (MotorRoleCategory item in list)
		{
			MotorRoleCategory current = item;
			list2.Add(current.Id);
		}
		CurrentSelectRoleId = ShipTogetherModel.Instance.RiderSharingRoleId;
		int selectAreaId = 0;
		if (CurrentSelectRoleId != 0)
		{
			Nullable config = ConfigVehicleRidingRolesById.GetConfig(CurrentSelectRoleId, true);
			if (config.HasValue)
			{
				VehicleRidingRoles value = config.Value;
				selectAreaId = value.RegionId;
			}
		}
		AreaSwitchGroupItem.RefreshAreaList(list2, selectAreaId);
	}

	protected override void OnBeforeShow()
	{
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnMovieMotorRideSharingModeChangeResponse, (Delegate)new Action<bool, bool>(OnMovieMotorRideSharingModeChangeResponse));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnMovieMotorRideSharingModeChangeResponse, (Delegate)new Action<bool, bool>(OnMovieMotorRideSharingModeChangeResponse));
	}

	private void OnSwitchArea(int areaId)
	{
		RefreshRoleList(areaId);
	}

	private void RefreshRoleList(int areaId)
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		RoleInstance[] roleList = RoleModel.Instance.GetRoleList();
		List<RoleInstance> roleListAvailable = new List<RoleInstance>();
		RoleInstance[] array = roleList;
		foreach (RoleInstance roleInstance in array)
		{
			if (RoleModel.Instance.IsMainRole(roleInstance.GetRoleId()))
			{
				continue;
			}
			Nullable config = ConfigVehicleRidingRolesById.GetConfig(roleInstance.GetRoleId(), true);
			if (config.HasValue)
			{
				VehicleRidingRoles value = config.Value;
				if (value.RegionId == areaId)
				{
					roleListAvailable.Add(roleInstance);
				}
			}
		}
		roleListAvailable.Sort((RoleInstance a, RoleInstance b) =>
		{
			int favorLevel = a.GetFavorData().GetFavorLevel();
			int favorLevel2 = b.GetFavorData().GetFavorLevel();
			return (favorLevel != favorLevel2) ? (favorLevel2 - favorLevel) : (a.GetRoleId() - b.GetRoleId());
		});
		bool flag = roleListAvailable.Count != 0;
		GetItem(6).SetUIActive(!flag);
		UUILoopScrollViewComponent loopScrollViewComponent = GetLoopScrollViewComponent(2);
		((ULGUIBehaviour)loopScrollViewComponent).RootUIComp.Get().SetUIActive(flag);
		if (flag)
		{
			((UUIScrollViewComponent)loopScrollViewComponent).StopMovement();
			RoleScrollView.RefreshByData(roleListAvailable, keepContentPosition: false, () =>
			{
				if (CurrentSelectRoleId <= 0)
				{
					RoleScrollView.ScrollToGridIndex(0);
				}
				else
				{
					int num = -1;
					for (int j = 0; j < roleListAvailable.Count; j++)
					{
						if (roleListAvailable[j].GetRoleId() == CurrentSelectRoleId)
						{
							num = j;
							break;
						}
					}
					if (num < 0)
					{
						RoleScrollView.ScrollToGridIndex(0);
					}
					else
					{
						RoleScrollView.ScrollToGridIndex(num);
						RoleScrollView.DeselectCurrentGridProxy();
						RoleScrollView.SelectGridProxy(num);
					}
				}
			}, playGridAnim: true);
		}
		RefreshViewState();
	}

	private void RefreshViewState()
	{
		bool flag = CurrentSelectRoleId != 0;
		ButtonConfirm.SetLocalTextNew(flag ? "MotorSharingRide_Button01" : "MotorSharingRide_Button02");
	}

	private MotorcycleTogetherRoleItem CreateLoopItem()
	{
		return new MotorcycleTogetherRoleItem
		{
			OnClickToggleCallBack = RoleItemToggleCallBack,
			IsToggleSelectOn = IsRoleSelectOn
		};
	}

	private void RoleItemToggleCallBack(bool state, int roleId, int index)
	{
		RoleScrollView.DeselectCurrentGridProxy();
		if (state)
		{
			CurrentSelectRoleId = roleId;
			RoleScrollView.SelectGridProxy(index);
		}
		else
		{
			CurrentSelectRoleId = 0;
		}
		RefreshViewState();
	}

	private bool IsRoleSelectOn(int roleId)
	{
		return CurrentSelectRoleId == roleId;
	}

	private void OnClickConfirmBtn(int _)
	{
		if (ShipTogetherModel.Instance.IsInMovieRideSharingMode)
		{
			int riderSharingRoleId = ShipTogetherModel.Instance.RiderSharingRoleId;
			if (CurrentSelectRoleId != 0 && CurrentSelectRoleId != riderSharingRoleId)
			{
				EventSystem.Instance.Emit(EEventName.OnChangeRideSharingPassenger, CurrentSelectRoleId, 1);
			}
			else if (CurrentSelectRoleId == 0 && riderSharingRoleId != 0)
			{
				EventSystem.Instance.Emit(EEventName.OnRemoveRideSharingPassenger, -1, -1);
			}
			CloseMe();
		}
	}

	private void OnClickExitBtn()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (ShipTogetherModel.Instance.RiderSharingState && ShipTogetherModel.Instance.IsInMovieRideSharingMode && ExitRideSharePromise == null)
		{
			UniTaskExtensions.Forget(ExitRideShareMode());
		}
	}

	[AsyncStateMachine(typeof(_003CExitRideShareMode_003Ed__22))]
	private UniTask ExitRideShareMode()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExitRideShareMode_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExitRideShareMode_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnMovieMotorRideSharingModeChangeResponse(bool enable, bool success)
	{
		CustomPromise? exitRideSharePromise = ExitRideSharePromise;
		if (exitRideSharePromise != null)
		{
			exitRideSharePromise.SetResult();
		}
		ExitRideSharePromise = null;
		if (!enable)
		{
			CloseMe();
		}
	}
}
