using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Data.UiRoleCamera.Struct;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Motorcycle.Model;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MotorcycleDiyRootView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EMotorDiyRootComponent
	{
		public const int NotHideUIItem = 0;

		public const int CaptainItem = 1;

		public const int ContentItem = 2;

		public const int TogMotorDiyChange = 3;

		public const int BtnMotorSave = 4;

		public const int TogEye = 5;

		public const int DragComponent = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleDiyRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleDiyRootView motorcycleDiyRootView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (motorcycleDiyRootView.OpenParam is IOpenMotorcycleDiyRootViewData openMotorcycleDiyRootViewData)
					{
						motorcycleDiyRootView.CurSelectTabView = openMotorcycleDiyRootViewData.OpenTabView;
						motorcycleDiyRootView.OriginPartTabIndex = openMotorcycleDiyRootViewData.PartTabIndex.GetValueOrDefault();
						motorcycleDiyRootView.IsNeedResetMotor = openMotorcycleDiyRootViewData.IsNeedResetMotor == true;
					}
					motorcycleDiyRootView.InitTabComponent();
					motorcycleDiyRootView.BtnSave = new ButtonItem();
					UniTask val = motorcycleDiyRootView.BtnSave.CreateThenShowByActorAsync(((UActorComponent)((ULGUIBehaviour)motorcycleDiyRootView.GetButton(4)).RootUIComp.Get()).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val2, ref this);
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
				motorcycleDiyRootView.BtnSave.SetFunction(motorcycleDiyRootView.OnBtnMotorDiySaveClick);
				motorcycleDiyRootView.BtnSave.SetUiActive(visibility: false);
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
	private struct _003CRefreshTabListAsync_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleDiyRootView _003C_003E4__this;

		private bool _003CisTabChanged_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleDiyRootView motorcycleDiyRootView = _003C_003E4__this;
			try
			{
				UiDynamicTab val;
				List<CommonTabItemData> list = default;
				if (num != 0)
				{
					UiLayer.Instance.SetShowMaskLayer("RefreshTabListAsync", show: true);
					List<UiDynamicTab> motorDiyTabList = MotorcycleDiyModel.Instance.GetMotorDiyTabList(EUiViewName.MotorcycleDiyRootView);
					_003CisTabChanged_003E5__2 = motorcycleDiyRootView.TabDataList.Count != motorDiyTabList.Count;
					if (!_003CisTabChanged_003E5__2)
					{
						for (int i = 0; i < motorcycleDiyRootView.TabDataList.Count; i++)
						{
							val = motorcycleDiyRootView.TabDataList[i];
							int id = val.Id;
							val = motorDiyTabList[i];
							if (id != val.Id)
							{
								_003CisTabChanged_003E5__2 = true;
								break;
							}
						}
					}
					motorcycleDiyRootView.TabDataList = motorDiyTabList;
					int count = motorcycleDiyRootView.TabDataList.Count;
					list = motorcycleDiyRootView.TabComponent.CreateTabItemDataByLength(count);
					for (int j = 0; j < count; j++)
					{
						val = motorcycleDiyRootView.TabDataList[j];
						EUiTabViewName tabViewName = (EUiTabViewName)val.ChildViewName;
						list[j].RedDotName = motorcycleDiyRootView.GetRedDotName(tabViewName);
					}
				}
				try
				{
					Awaiter val3;
					if (num != 0)
					{
						UniTask val2 = motorcycleDiyRootView.TabComponent.RefreshTabItemAsync(list, _003CisTabChanged_003E5__2);
						val3 = val2.GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTabListAsync_003Ed__29>(ref val3, ref this);
							return;
						}
					}
					else
					{
						val3 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					val3.GetResult();
				}
				finally
				{
					if (num < 0)
					{
						UiLayer.Instance.SetShowMaskLayer("RefreshTabListAsync", show: false);
					}
				}
				Dictionary<int, MotorcycleTabItem> tabItemMap = motorcycleDiyRootView.TabComponent.GetTabItemMap();
				for (int k = 0; k < motorcycleDiyRootView.TabDataList.Count; k++)
				{
					MotorcycleTabItem motorcycleTabItem = tabItemMap[k];
					val = motorcycleDiyRootView.TabDataList[k];
					EUiTabViewName tabViewName2 = (EUiTabViewName)val.ChildViewName;
					ERedDotName? previewRedDotName = motorcycleDiyRootView.GetPreviewRedDotName(tabViewName2);
					if (previewRedDotName.HasValue)
					{
						motorcycleTabItem.BindPreviewRedDot(previewRedDotName.Value);
					}
				}
				if (_003CisTabChanged_003E5__2)
				{
					int index = 0;
					for (int l = 0; l < motorcycleDiyRootView.TabDataList.Count; l++)
					{
						val = motorcycleDiyRootView.TabDataList[l];
						EUiTabViewName value = (EUiTabViewName)val.ChildViewName;
						EUiTabViewName? curSelectTabView = motorcycleDiyRootView.CurSelectTabView;
						if (value == curSelectTabView)
						{
							index = l;
							break;
						}
					}
					motorcycleDiyRootView.TabComponent.SelectToggleByIndex(index, bIgnored: true);
				}
				else
				{
					motorcycleDiyRootView.TabViewComponent?.SetCurrentTabViewState(bShow: true);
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

	private SkeletalObserverHandle? VehicleSkeletalHandle;

	private List<UiDynamicTab> TabDataList = new List<UiDynamicTab>();

	private TabComponentWithCaptionItem<MotorcycleTabItem>? TabComponent;

	private TabViewComponent<UiDynamicTab>? TabViewComponent;

	private double? LastClickTime;

	private TimerHandle? TimerHandle;

	private ButtonItem? BtnSave;

	public UiCameraInputBinding CameraInputBinding = new UiCameraInputBinding();

	private bool IsNotHidingUi = true;

	private bool IsPartDefaultCam = true;

	private EUiTabViewName? CurSelectTabView;

	private int CurSelectPart;

	private int OriginPartTabIndex;

	private bool IsNeedResetMotor;

	private bool IsInitCameraInput;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIExtendToggle)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIExtendToggle)),
			(6, typeof(UUIDraggableComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(3, new Action<EToggleState>(OnTogChangeCameraPosClick)),
			(5, new Action<EToggleState>(OnTogEyeClick))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__18))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnHandlePostLoadScene(bool isSceneLoad)
	{
		if (MotorcycleUiModelUtil.Instance.CreateMotor(ref VehicleSkeletalHandle))
		{
			MotorcycleUiModelUtil.Instance.AlignMotorToSceneCase(VehicleSkeletalHandle);
			int selectedFrameId = MotorcycleDiyModel.Instance.GetSelectedFrameId();
			List<int> selectedStickerIdList = MotorcycleDiyModel.Instance.GetSelectedStickerIdList();
			List<int> selectedDecorationIdList = MotorcycleDiyModel.Instance.GetSelectedDecorationIdList();
			MotorcycleUiModelParam param = new MotorcycleUiModelParam
			{
				FrameId = selectedFrameId,
				StickerIds = selectedStickerIdList.ToArray(),
				DecorationIds = selectedDecorationIdList.ToArray()
			};
			MotorcycleUiModelUtil.Instance.LoadMotorByParam(VehicleSkeletalHandle, param);
		}
	}

	protected override void OnBeforeShow()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RefreshTabListAsync();
		InitCameraInputData();
		MotorcycleUiModelUtil.Instance.ShowMotor(VehicleSkeletalHandle, isShow: true);
		if (TabViewComponent != null && TabViewComponent.GetCurrentTabView() is IMotorcycleDiyTabViewRegister motorcycleDiyTabViewRegister)
		{
			motorcycleDiyTabViewRegister.RefreshItemScrollView();
			motorcycleDiyTabViewRegister.OnTabCameraClick?.Invoke(CurSelectPart);
		}
		if (MotorcycleUiModelUtil.Instance.IsMotorCreated(VehicleSkeletalHandle))
		{
			int selectedFrameId = MotorcycleDiyModel.Instance.GetSelectedFrameId();
			List<int> selectedStickerIdList = MotorcycleDiyModel.Instance.GetSelectedStickerIdList();
			List<int> selectedDecorationIdList = MotorcycleDiyModel.Instance.GetSelectedDecorationIdList();
			MotorcycleUiModelParam param = new MotorcycleUiModelParam
			{
				FrameId = selectedFrameId,
				StickerIds = selectedStickerIdList.ToArray(),
				DecorationIds = selectedDecorationIdList.ToArray()
			};
			MotorcycleUiModelUtil.Instance.LoadMotorByParam(VehicleSkeletalHandle, param);
		}
	}

	protected override void OnBeforeHide()
	{
		if (UiModel.Instance.GetTopView(ELayerType.Normal)?.ViewInfo?.Name != EUiViewName.MotorcycleRootView)
		{
			MotorcycleUiModelUtil.Instance.ClearMotorBuff(VehicleSkeletalHandle);
		}
		MotorcycleUiModelUtil.Instance.ShowMotor(VehicleSkeletalHandle, isShow: false);
	}

	protected override void OnBeforeDestroy()
	{
		if (TabComponent != null)
		{
			TabComponent.Destroy();
			TabComponent = null;
		}
		if (TabViewComponent != null)
		{
			TabViewComponent.DestroyTabViewComponent();
			TabViewComponent = null;
		}
		MotorcycleUiModelUtil.Instance.DestroyMotor(VehicleSkeletalHandle);
		VehicleSkeletalHandle = null;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.MotorDiyInfoUpdate, (Action)OnRootUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.MotorDiyInfoUpdate, (Action)OnRootUpdate);
	}

	protected void InitTabComponent()
	{
		CommonTabComponentData<MotorcycleTabItem> data = new CommonTabComponentData<MotorcycleTabItem>(ProxyCreate, ToggleCallBack, GetCommonData);
		TabComponent = new TabComponentWithCaptionItem<MotorcycleTabItem>(GetItem(1), data, CloseClick);
		LastClickTime = null;
		TabComponent.SetCanChange(CanToggleChange);
		TabViewComponent = new TabViewComponent<UiDynamicTab>(GetItem(2));
	}

	private void InitCameraInputData()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		if (IsInitCameraInput)
		{
			return;
		}
		SUiRoleCameraSetting? roleCameraConfig = UiRoleCameraConfig.Instance.GetRoleCameraConfig("摩托车贴纸界面");
		if (roleCameraConfig.HasValue)
		{
			AActor actorWithTag = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("RoleCase").Value, (ECollectActorType)1);
			if (actorWithTag != null)
			{
				FVectorDouble val = actorWithTag.D_K2_GetActorLocation();
				UiCameraInputBindingData data = new UiCameraInputBindingData
				{
					DragComponent = GetDraggable(6),
					CameraSettingConfig = roleCameraConfig.Value,
					SourceLocation = FVectorDouble.op_Implicit(ref val)
				};
				CameraInputBinding.Configure(data);
				IsInitCameraInput = true;
			}
		}
	}

	private MotorcycleTabItem ProxyCreate(UUIItem? uiItem, int? index)
	{
		return new MotorcycleTabItem
		{
			OnRegisterViewCallback = (UiTabViewBase view) =>
			{
				if (view is IMotorcycleDiyTabViewRegister motorcycleDiyTabViewRegister)
				{
					motorcycleDiyTabViewRegister.OnTabCameraClick = OnTabCameraClick;
					motorcycleDiyTabViewRegister.GetModelHandle = () => (!IsShowOrShowing) ? null : VehicleSkeletalHandle;
					motorcycleDiyTabViewRegister.OnSelectItemClick = OnSelectItemClick;
				}
			}
		};
	}

	private void OnTabCameraClick(int partIndex)
	{
		CurSelectPart = partIndex;
		PushPartCameraHandle(partIndex);
		StartMaskTimer();
	}

	[AsyncStateMachine(typeof(_003CRefreshTabListAsync_003Ed__29))]
	protected UniTask RefreshTabListAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTabListAsync_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTabListAsync_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool CanToggleChange(int index, bool? _)
	{
		if (Info.Instance.IsInGamepad())
		{
			return true;
		}
		int value = ConfigCommonParamById.GetIntConfig("panel_interval_time").Value;
		if (!LastClickTime.HasValue || Time.Instance.Now - LastClickTime.Value >= (double)value)
		{
			return true;
		}
		return false;
	}

	private void ToggleCallBack(int index)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		LastClickTime = Time.Instance.Now;
		UiDynamicTab data = TabDataList[index];
		EUiTabViewName eUiTabViewName = (EUiTabViewName)data.ChildViewName;
		MotorcycleTabItem tabItemByIndex = TabComponent.GetTabItemByIndex(index);
		CurSelectTabView = eUiTabViewName;
		if (OriginPartTabIndex > 0)
		{
			TabViewComponent.ToggleCallBack(data, eUiTabViewName, tabItemByIndex, OriginPartTabIndex);
			OriginPartTabIndex = 0;
		}
		else
		{
			TabViewComponent.ToggleCallBack(data, eUiTabViewName, tabItemByIndex);
		}
	}

	private CommonTabData GetCommonData(int index)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UiDynamicTab val = TabDataList[index];
		return new CommonTabData(val.Icon, new CommonTabTitleData(val.TabName));
	}

	protected ERedDotName? GetRedDotName(EUiTabViewName tabViewName)
	{
		if (tabViewName == EUiTabViewName.MotorcycleDiyFrameTabView)
		{
			return ERedDotName.MotorcycleDiyFrameTab;
		}
		if (tabViewName == EUiTabViewName.MotorcycleDiyStickerTabView)
		{
			return ERedDotName.MotorcycleDiyStickerTab;
		}
		if (tabViewName == EUiTabViewName.MotorcycleDiyDecorationTabView)
		{
			return ERedDotName.MotorcycleDiyDecorationTab;
		}
		return null;
	}

	protected ERedDotName? GetPreviewRedDotName(EUiTabViewName tabViewName)
	{
		if (tabViewName == EUiTabViewName.MotorcycleDiyFrameTabView)
		{
			return ERedDotName.MotorcycleDiyFramePreTab;
		}
		if (tabViewName == EUiTabViewName.MotorcycleDiyStickerTabView)
		{
			return ERedDotName.MotorcycleDiyStickerPreTab;
		}
		if (tabViewName == EUiTabViewName.MotorcycleDiyDecorationTabView)
		{
			return ERedDotName.MotorcycleDiyDecorationPreTab;
		}
		return null;
	}

	private void CheckBtnEnable(EOutlookType itemType, int itemPart, int itemId)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (itemType == EOutlookType.Decoration || itemType == EOutlookType.Frame)
		{
			((ULGUIBehaviour)GetExtendToggle(3)).RootUIComp.Get().SetUIActive(false);
		}
		else
		{
			((ULGUIBehaviour)GetExtendToggle(3)).RootUIComp.Get().SetUIActive(itemPart == 3);
		}
	}

	private void RemoveMaskTimer()
	{
		if (TimerHandle != null)
		{
			TimerSystem.RealTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	private void StartMaskTimer()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		RemoveMaskTimer();
		float? floatConfig = ConfigCommonParamById.GetFloatConfig("MotorDiyChangeBPartDelay");
		if (floatConfig.HasValue)
		{
			UiLayer.Instance.SetShowMaskLayer("DiyChangeBPartPos", show: true);
			TimerHandle = TimerSystem.RealTimeInstance.Delay((TTimerAction)((float _) =>
			{
				RemoveMaskTimer();
				UiLayer.Instance.SetShowMaskLayer("DiyChangeBPartPos", show: false);
			}), (float)(int)(floatConfig.Value * 1000f), (Stat)null, (string)null, true, 1f);
		}
	}

	private void PushPartCameraHandle(int partTabIndex)
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = null;
		Nullable val2 = null;
		Nullable val3 = null;
		if (CurSelectTabView == EUiTabViewName.MotorcycleDiyFrameTabView)
		{
			val = MotorDiyConfig.Instance.GetMotorFramePartConfig();
		}
		else if (CurSelectTabView == EUiTabViewName.MotorcycleDiyStickerTabView)
		{
			if (partTabIndex > 0)
			{
				val2 = MotorDiyConfig.Instance.GetMotorStickerPartConfig(partTabIndex);
			}
		}
		else
		{
			EUiTabViewName? curSelectTabView = CurSelectTabView;
			EUiTabViewName motorcycleDiyDecorationTabView = EUiTabViewName.MotorcycleDiyDecorationTabView;
			if (curSelectTabView.HasValue && curSelectTabView.GetValueOrDefault() == motorcycleDiyDecorationTabView && partTabIndex > 0)
			{
				val3 = MotorDiyConfig.Instance.GetMotorDecorationPartConfig(partTabIndex);
			}
		}
		string[] array = null;
		string[] array2 = null;
		if (val.HasValue)
		{
			MotorFramePart value = val.Value;
			array = value.CameraIds();
			value = val.Value;
			array2 = value.DetailCameraIds();
		}
		else if (val2.HasValue)
		{
			MotorStickerPart value2 = val2.Value;
			array = value2.CameraIds();
			value2 = val2.Value;
			array2 = value2.DetailCameraIds();
		}
		else if (val3.HasValue)
		{
			MotorDecorationsPart value3 = val3.Value;
			array = value3.CameraIds();
			value3 = val3.Value;
			array2 = value3.DetailCameraIds();
		}
		if (array != null && array.Length != 0)
		{
			List<string> list = new List<string>();
			string[] array3 = (IsNotHidingUi ? array : (array2 ?? array));
			foreach (string item in array3)
			{
				list.Add(item);
			}
			string handleName = list[0];
			if (partTabIndex == 3 && list.Count > 1)
			{
				handleName = (IsPartDefaultCam ? list[0] : list[1]);
			}
			if (IsNotHidingUi)
			{
				CameraInputBinding.Unbind();
			}
			else
			{
				CameraInputBinding.Bind();
			}
			UiCameraModel.Instance.PushCameraHandleByHandleName(handleName);
		}
	}

	private void OnRootUpdate()
	{
		BtnSave?.SetEnableClick(state: false);
	}

	private void OnSelectItemClick(EOutlookType itemType, int itemPart, int itemId)
	{
		CheckBtnEnable(itemType, itemPart, itemId);
	}

	private void OnTogChangeCameraPosClick(EToggleState toggleState)
	{
		IsPartDefaultCam = !IsPartDefaultCam;
		PushPartCameraHandle(3);
		StartMaskTimer();
	}

	private void OnBtnMotorDiySaveClick(int _)
	{
		List<int> selectedStickerIdList = MotorcycleDiyModel.Instance.GetSelectedStickerIdList();
		MotorcycleDiyController.Instance.EquipMotorStickerRequest(selectedStickerIdList);
	}

	private void OnTogEyeClick(EToggleState toggleState)
	{
		IsNotHidingUi = !IsNotHidingUi;
		bool state = IsNotHidingUi;
		if (state)
		{
			GetItem(0).SetUIActive(state);
			PlaySequence("UiIn", () =>
			{
			}, blockClick: true);
			CameraInputBinding.Unbind();
		}
		else
		{
			PlaySequence("UiOut", () =>
			{
				GetItem(0).SetUIActive(state);
			}, blockClick: true);
			CameraInputBinding.Bind();
		}
		PushPartCameraHandle(CurSelectPart);
	}

	protected void CloseClick()
	{
		if (!IsNeedResetMotor)
		{
			CloseMe();
			return;
		}
		MotorcycleDiyModel.Instance.ResetSelectedItemInfo();
		MotorcycleUiModelUtil.Instance.LoadEquippedMotor(VehicleSkeletalHandle, (UiModelBase _) =>
		{
			CloseMe();
		});
	}
}
