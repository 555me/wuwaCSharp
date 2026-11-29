using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MoonTogetherInviteView : UiViewBase
{
	private class EComponents
	{
		public const int CaptionItem = 0;

		public const int AreaItem = 1;

		public const int EmptyItem = 2;

		public const int RoleLoopScrollView = 3;

		public const int RoleItem = 4;

		public const int ExitBtn = 5;

		public const int InviteBtn = 6;

		public const int InviteRoleItem = 7;

		public const int ConfirmText = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoonTogetherInviteView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoonTogetherInviteView moonTogetherInviteView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
				{
					UUIItem item = moonTogetherInviteView.GetItem(0);
					moonTogetherInviteView.CaptionItem = new PopupCaptionItem();
					val2 = moonTogetherInviteView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_0099;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0099;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0144;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0144:
					val.GetResult();
					moonTogetherInviteView.RoleItem = new MoonTogetherRoleItem();
					val2 = moonTogetherInviteView.RoleItem.CreateThenShowByActorAsync(((UActorComponent)moonTogetherInviteView.GetItem(7)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					break;
					IL_0099:
					val.GetResult();
					moonTogetherInviteView.CaptionItem.SetCloseCallBack(moonTogetherInviteView.OnClickExitBtn);
					moonTogetherInviteView.AreaSwitchGroupItem = new AreaSwitchGroupItem();
					moonTogetherInviteView.AreaSwitchGroupItem.OnSwitchCallBack = moonTogetherInviteView.OnSwitchArea;
					val2 = moonTogetherInviteView.AreaSwitchGroupItem.CreateThenShowByActorAsync(((UActorComponent)moonTogetherInviteView.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_0144;
				}
				val.GetResult();
				UUILoopScrollViewComponent? loopScrollViewComponent = moonTogetherInviteView.GetLoopScrollViewComponent(3);
				AActor owner = ((UActorComponent)moonTogetherInviteView.GetItem(4)).GetOwner();
				moonTogetherInviteView.RoleScrollView = new LoopScrollView<MotorcycleTogetherRoleItem, RoleInstance>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), moonTogetherInviteView.CreateLoopItem, isAsync: true);
				moonTogetherInviteView.InitAreaList();
				moonTogetherInviteView.RoleItem.SetUiActive(visibility: false);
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

	private MoonTogetherRoleItem? RoleItem;

	private int CurrentSelectRoleId;

	public MoonTogetherInviteView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUILoopScrollViewComponent)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(5, new Action(OnClickExitBtn)),
			(6, new Action(OnClickInviteBtn))
		};
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnUiBlendInTimeCameraFinished, (Delegate)new Action<UiCameraHandleData>(OnCameraFinish));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnUiBlendInTimeCameraFinished, (Delegate)new Action<UiCameraHandleData>(OnCameraFinish));
	}

	private void OnCameraFinish(UiCameraHandleData handleData)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		if (handleData.GetViewName() == EUiViewName.MoonTogetherInviteView)
		{
			TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				RefreshRoleItemLocation();
			}), (Stat)null, (string)null);
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshRoleItemLocation()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected Obj, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		if (OpenParam != null)
		{
			num = ((int[])OpenParam)[0];
			MoonTogetherModel.Instance.HandleEntityId = num;
		}
		else
		{
			num = MoonTogetherModel.Instance.HandleEntityId;
		}
		List<EntityHandle> outEntities = new List<EntityHandle>();
		CreatureModel.Instance.GetEntitiesWithPbDataId(num, ref outEntities);
		WorldEntity worldEntity = ((outEntities.Count <= 0) ? null : outEntities[0]?.Entity);
		if (worldEntity != null)
		{
			FVectorDouble actorLocation = ((Entity)worldEntity).GetComponent<BaseActorComponent>().ActorLocation;
			Vector2D val = new Vector2D();
			if (HudUnitUtils.PositionUtil.ProjectWorldToScreen(actorLocation, val))
			{
				RoleItem.SetUiActive(visibility: true);
				RoleItem.GetRootItem().SetAnchorOffset(val.ToUeVector2D(false));
			}
		}
	}

	private void InitAreaList()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		List<MotorRoleCategory> list = new List<MotorRoleCategory>(MoonTogetherConfig.Instance.GetRoleAreaList() ?? Array.Empty<MotorRoleCategory>());
		list.Sort((MotorRoleCategory a, MotorRoleCategory b) =>
		{
			int num = ((!MoonTogetherModel.Instance.IsLinkageRegion(a.Id)) ? 1 : 0);
			int num2 = ((!MoonTogetherModel.Instance.IsLinkageRegion(b.Id)) ? 1 : 0);
			return (num != num2) ? (num - num2) : (a.SortId - b.SortId);
		});
		List<int> list2 = new List<int>();
		foreach (MotorRoleCategory item in list)
		{
			MotorRoleCategory current = item;
			list2.Add(current.Id);
		}
		CurrentSelectRoleId = ShipTogetherModel.Instance.RiderSharingRoleId;
		RoleItem?.RefreshRoleInfo(CurrentSelectRoleId);
		int selectAreaId = 0;
		if (CurrentSelectRoleId != 0)
		{
			Nullable vehicleRidingRolesById = MoonTogetherConfig.Instance.GetVehicleRidingRolesById(CurrentSelectRoleId);
			if (vehicleRidingRolesById.HasValue)
			{
				VehicleRidingRoles value = vehicleRidingRolesById.Value;
				selectAreaId = value.RegionId;
			}
		}
		AreaSwitchGroupItem.RefreshAreaList(list2, selectAreaId);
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
			MoonTogetherModel.Instance.InviteRole(roleId);
		}
		else
		{
			CurrentSelectRoleId = 0;
			MoonTogetherModel.Instance.InviteRole(0);
		}
		RoleScrollView.RefreshAllGridProxies();
		RefreshViewState();
	}

	private bool IsRoleSelectOn(int roleId)
	{
		return CurrentSelectRoleId == roleId;
	}

	private void OnSwitchArea(int areaId)
	{
		RefreshRoleList(areaId);
	}

	private void RefreshRoleList(int areaId)
	{
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		RoleInstance[] roleList = RoleModel.Instance.GetRoleList();
		List<RoleInstance> roleListAvailable = new List<RoleInstance>();
		RoleInstance[] array = roleList;
		foreach (RoleInstance roleInstance in array)
		{
			if (RoleModel.Instance.IsMainRole(roleInstance.GetRoleId()))
			{
				continue;
			}
			Nullable vehicleRidingRolesById = MoonTogetherConfig.Instance.GetVehicleRidingRolesById(roleInstance.GetRoleId());
			if (vehicleRidingRolesById.HasValue)
			{
				VehicleRidingRoles value = vehicleRidingRolesById.Value;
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
		GetItem(2).SetUIActive(!flag);
		UUILoopScrollViewComponent loopScrollViewComponent = GetLoopScrollViewComponent(3);
		((ULGUIBehaviour)loopScrollViewComponent).RootUIComp.Get().SetUIActive(flag);
		if (flag)
		{
			((UUIScrollViewComponent)loopScrollViewComponent).StopMovement();
			RoleScrollView.RefreshByData(roleListAvailable, keepContentPosition: false, () =>
			{
				if (CurrentSelectRoleId <= 0)
				{
					RoleScrollView.ScrollToGridIndex(0);
					RoleItemToggleCallBack(state: false, 0, 0);
				}
				else
				{
					int num = roleListAvailable.FindIndex((RoleInstance role) => role.GetRoleId() == CurrentSelectRoleId);
					if (num < 0)
					{
						RoleScrollView.ScrollToGridIndex(0);
						RoleItemToggleCallBack(state: false, 0, 0);
					}
					else
					{
						RoleScrollView.ScrollToGridIndexLate(num);
						RoleScrollView.DeselectCurrentGridProxy();
						RoleScrollView.SelectGridProxy(num);
						RoleItemToggleCallBack(state: true, CurrentSelectRoleId, num);
						if (Info.Instance.IsInGamepad())
						{
							UUIItem val = RoleScrollView.UnsafeGetGridProxy(num)?.GetToggleRootItem();
							if (val != null)
							{
								UiNavigationNewController.Instance.SetNavigationFocusForView(val, checkDirty: true);
							}
						}
					}
				}
			}, playGridAnim: true);
		}
		RefreshViewState();
	}

	private void RefreshViewState()
	{
		bool flag = CurrentSelectRoleId != 0;
		LguiUtil.Instance.SetLocalTextNew(GetText(8), flag ? "MoonTogether_Invite" : "MoonTogether_Solo");
		RoleItem?.RefreshRoleInfo(CurrentSelectRoleId);
	}

	private void OnClickExitBtn()
	{
		if (MoonTogetherModel.Instance.IsInMoonTogether || MoonTogetherModel.Instance.CurInviteRoleId > 0)
		{
			UiManager.Instance.CloseAndOpenView(EUiViewName.MoonTogetherInviteView, EUiViewName.MoonTogetherMainView);
		}
		else
		{
			CloseMe();
		}
	}

	private void OnClickInviteBtn()
	{
		MoonTogetherModel.Instance.SendAndSave();
		UiManager.Instance.CloseAndOpenView(EUiViewName.MoonTogetherInviteView, EUiViewName.MoonTogetherMainView);
	}
}
