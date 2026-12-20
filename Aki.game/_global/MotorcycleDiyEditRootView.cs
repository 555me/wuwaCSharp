using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Data.UiRoleCamera.Struct;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.Motorcycle.Model;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MotorcycleDiyEditRootView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EMotorDiyRootComponent
	{
		public const int NotHideUIItem = 0;

		public const int CaptainItem = 1;

		public const int ContentItem = 2;

		public const int TogMotorDiyChange = 3;

		public const int BtnMotorSaveOld = 4;

		public const int TogEye = 5;

		public const int DragComponent = 6;

		public const int BtnMotorSave = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003CAddHomeBtnExtraCallback_003Eb__49_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleDiyEditRootView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleDiyEditRootView motorcycleDiyEditRootView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0091;
				}
				if (num != 1)
				{
					if (motorcycleDiyEditRootView.CustomMode == EMotorcycleDiyCustomMode.NewCreate)
					{
						val = motorcycleDiyEditRootView.CreateDiyOutlookRequestAsync(isHome: true).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CAddHomeBtnExtraCallback_003Eb__49_0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_0091;
					}
					val = motorcycleDiyEditRootView.SaveDiyOutlookRequestAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CAddHomeBtnExtraCallback_003Eb__49_0_003Ed>(ref val, ref this);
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
				goto end_IL_000e;
				IL_0091:
				val.GetResult();
				end_IL_000e:;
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
	private struct _003CCreateDiyOutlookRequestAsync_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public MotorcycleDiyEditRootView _003C_003E4__this;

		public bool isHome;

		private MotorcycleDiyModel _003Cmodel_003E5__2;

		private Awaiter<ErrorCode> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleDiyEditRootView motorcycleDiyEditRootView = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<ErrorCode> val;
				if (num != 0)
				{
					_003Cmodel_003E5__2 = MotorcycleDiyModel.Instance;
					List<int> selectedStickerIdList = _003Cmodel_003E5__2.GetSelectedStickerIdList();
					List<int> selectedDecorationIdList = _003Cmodel_003E5__2.GetSelectedDecorationIdList();
					int selectedFrameId = _003Cmodel_003E5__2.GetSelectedFrameId();
					string name = motorcycleDiyEditRootView.LocalPresetData.Name;
					val = MotorcycleDiyController.Instance.CreateMotorOutlookPresetRequestAsync(selectedStickerIdList, selectedDecorationIdList, selectedFrameId, name).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ErrorCode>, _003CCreateDiyOutlookRequestAsync_003Ed__36>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if ((int)val.GetResult() == 0)
				{
					int num2 = _003Cmodel_003E5__2.GetAllPresetDataList(isCustom: true).Count - 1;
					if (num2 >= 0 && !isHome)
					{
						(motorcycleDiyEditRootView.OpenParam as IOpenMotorcycleDiyRootViewData)?.OnNewCustomPresetCreated?.Invoke(num2);
					}
					result = true;
				}
				else
				{
					result = false;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cmodel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cmodel_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CRefreshTabListAsync_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleDiyEditRootView _003C_003E4__this;

		private bool _003CisTabChanged_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleDiyEditRootView motorcycleDiyEditRootView = _003C_003E4__this;
			try
			{
				UiDynamicTab val;
				List<CommonTabItemData> array = default;
				if (num != 0)
				{
					UiLayer.Instance.SetShowMaskLayer("RefreshTabListAsync", show: true);
					List<UiDynamicTab> motorDiyTabList = MotorcycleDiyModel.Instance.GetMotorDiyTabList(EUiViewName.MotorcycleDiyEditRootView);
					_003CisTabChanged_003E5__2 = motorcycleDiyEditRootView.TabDataList.Count != motorDiyTabList.Count;
					if (!_003CisTabChanged_003E5__2)
					{
						for (int i = 0; i < motorcycleDiyEditRootView.TabDataList.Count; i++)
						{
							val = motorcycleDiyEditRootView.TabDataList[i];
							int id = val.Id;
							val = motorDiyTabList[i];
							if (id != val.Id)
							{
								_003CisTabChanged_003E5__2 = true;
								break;
							}
						}
					}
					motorcycleDiyEditRootView.TabDataList = motorDiyTabList;
					int count = motorcycleDiyEditRootView.TabDataList.Count;
					array = motorcycleDiyEditRootView.TabComponent.CreateTabItemDataByLength(count);
				}
				try
				{
					Awaiter val3;
					if (num != 0)
					{
						UniTask val2 = motorcycleDiyEditRootView.TabComponent.RefreshTabItemAsync(array, _003CisTabChanged_003E5__2);
						val3 = val2.GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTabListAsync_003Ed__27>(ref val3, ref this);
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
				if (_003CisTabChanged_003E5__2)
				{
					int index = 0;
					for (int j = 0; j < motorcycleDiyEditRootView.TabDataList.Count; j++)
					{
						val = motorcycleDiyEditRootView.TabDataList[j];
						EUiTabViewName value = (EUiTabViewName)val.ChildViewName;
						EUiTabViewName? curSelectTabView = motorcycleDiyEditRootView.CurSelectTabView;
						if (value == curSelectTabView)
						{
							index = j;
							break;
						}
					}
					motorcycleDiyEditRootView.TabComponent.SelectToggleByIndex(index, bIgnored: true);
				}
				else
				{
					motorcycleDiyEditRootView.TabViewComponent?.SetCurrentTabViewState(bShow: true);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSaveDiyOutlookRequestAsync_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public MotorcycleDiyEditRootView _003C_003E4__this;

		private List<int> _003CstickerIds_003E5__2;

		private List<int> _003CdecorateIds_003E5__3;

		private int _003CframeId_003E5__4;

		private Awaiter<ErrorCode> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleDiyEditRootView motorcycleDiyEditRootView = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<ErrorCode> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ea;
				}
				if (motorcycleDiyEditRootView.IsModifyPreset && motorcycleDiyEditRootView.LocalPresetData != null)
				{
					_003CstickerIds_003E5__2 = MotorcycleDiyModel.Instance.GetSelectedStickerIdList();
					_003CdecorateIds_003E5__3 = MotorcycleDiyModel.Instance.GetSelectedDecorationIdList();
					_003CframeId_003E5__4 = MotorcycleDiyModel.Instance.GetSelectedFrameId();
					int customId = motorcycleDiyEditRootView.LocalPresetData.CustomId;
					string name = motorcycleDiyEditRootView.LocalPresetData.Name;
					val = MotorcycleDiyController.Instance.EditMotorOutlookPresetRequestAsync(customId, _003CstickerIds_003E5__2, _003CdecorateIds_003E5__3, _003CframeId_003E5__4, name).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ErrorCode>, _003CSaveDiyOutlookRequestAsync_003Ed__37>(ref val, ref this);
						return;
					}
					goto IL_00ea;
				}
				result = false;
				goto end_IL_000e;
				IL_00ea:
				if ((int)val.GetResult() == 0)
				{
					motorcycleDiyEditRootView.LocalPresetData.StickerIds = _003CstickerIds_003E5__2.ToArray();
					motorcycleDiyEditRootView.LocalPresetData.DecorateIds = _003CdecorateIds_003E5__3.ToArray();
					motorcycleDiyEditRootView.LocalPresetData.FrameId = _003CframeId_003E5__4;
					result = true;
				}
				else
				{
					result = false;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CstickerIds_003E5__2 = null;
				_003CdecorateIds_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CstickerIds_003E5__2 = null;
			_003CdecorateIds_003E5__3 = null;
			_003C_003Et__builder.SetResult(result);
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

	private TabComponentWithCaptionItem<MotorcycleEditTabItem>? TabComponent;

	private TabViewComponent<UiDynamicTab>? TabViewComponent;

	private double? LastClickTime;

	private TimerHandle? TimerHandle;

	public UiCameraInputBinding CameraInputBinding = new UiCameraInputBinding();

	private bool IsNotHidingUi = true;

	private bool IsPartDefaultCam = true;

	private EUiTabViewName? CurSelectTabView;

	private int CurSelectPart;

	private int OriginPartTabIndex;

	private bool IsInitCameraInput;

	private bool IsModifyPreset;

	private MotorcycleDiyPresetData? LocalPresetData;

	private EMotorcycleDiyCustomMode? CustomMode;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (6, typeof(UUIDraggableComponent));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action<EToggleState>(OnTogChangeCameraPosClick));
		num++;
		span2[num] = (5, new Action<EToggleState>(OnTogEyeClick));
		num++;
		span2[num] = (7, new Action(OnBtnMotorDiySaveClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (OpenParam is IOpenMotorcycleDiyRootViewData openMotorcycleDiyRootViewData)
		{
			CurSelectTabView = openMotorcycleDiyRootViewData.OpenTabView;
			LocalPresetData = openMotorcycleDiyRootViewData.PresetData;
			CustomMode = openMotorcycleDiyRootViewData.CustomMode;
		}
		InitTabComponent();
		((ULGUIBehaviour)GetButton(7)).RootUIComp.Get().SetUIActive(true);
		AddHomeBtnExtraCallback();
	}

	protected override void OnHandlePostLoadScene(bool isSceneLoad)
	{
		if (MotorcycleUiModelUtil.Instance.CreateMotor(ref VehicleSkeletalHandle))
		{
			MotorcycleUiModelUtil.Instance.AlignMotorToSceneCase(VehicleSkeletalHandle);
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
		MotorcycleUiModelUtil.Instance.ShowMotor(VehicleSkeletalHandle, isShow: false);
	}

	protected override void OnBeforeDestroy()
	{
		TabComponent?.Destroy();
		TabComponent = null;
		TabViewComponent?.DestroyTabViewComponent();
		TabViewComponent = null;
		MotorcycleUiModelUtil.Instance.DestroyMotor(VehicleSkeletalHandle);
		VehicleSkeletalHandle = null;
	}

	private void InitTabComponent()
	{
		CommonTabComponentData<MotorcycleEditTabItem> data = new CommonTabComponentData<MotorcycleEditTabItem>(ProxyCreate, ToggleCallBack, GetCommonData);
		TabComponent = new TabComponentWithCaptionItem<MotorcycleEditTabItem>(GetItem(1), data, CloseClick);
		LastClickTime = null;
		TabComponent.SetCanChange(CanToggleChange);
		TabViewComponent = new TabViewComponent<UiDynamicTab>(GetItem(2));
	}

	private void InitCameraInputData()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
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
				UiCameraInputBindingData uiCameraInputBindingData = new UiCameraInputBindingData
				{
					DragComponent = GetDraggable(6),
					CameraSettingConfig = roleCameraConfig.Value
				};
				FVectorDouble val = actorWithTag.D_K2_GetActorLocation();
				uiCameraInputBindingData.SourceLocation = FVectorDouble.op_Implicit(ref val);
				UiCameraInputBindingData data = uiCameraInputBindingData;
				CameraInputBinding.Configure(data);
				IsInitCameraInput = true;
			}
		}
	}

	private MotorcycleEditTabItem ProxyCreate(UUIItem? uiItem, int? index)
	{
		return new MotorcycleEditTabItem
		{
			OnRegisterViewCallback = (UiTabViewBase view) =>
			{
				if (view is IMotorcycleDiyEditTabViewRegister motorcycleDiyEditTabViewRegister)
				{
					motorcycleDiyEditTabViewRegister.OnTabCameraClick = OnTabCameraClick;
					motorcycleDiyEditTabViewRegister.GetModelHandle = () => (!IsShowOrShowing) ? null : VehicleSkeletalHandle;
					motorcycleDiyEditTabViewRegister.OnSelectItemClick = OnSelectItemClick;
					motorcycleDiyEditTabViewRegister.GetLocalPresetData = GetLocalPresetData;
					motorcycleDiyEditTabViewRegister.OnEditPresetChanged = OnEditPresetChanged;
				}
			}
		};
	}

	[AsyncStateMachine(typeof(_003CRefreshTabListAsync_003Ed__27))]
	private UniTask RefreshTabListAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTabListAsync_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTabListAsync_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SwitchToTabPart(EUiTabViewName tabViewName, int? partTabIndex = null)
	{
		int num = TabDataList.FindIndex((UiDynamicTab data) => (EUiTabViewName)data.ChildViewName == tabViewName);
		if (num != -1)
		{
			CurSelectPart = partTabIndex.GetValueOrDefault();
			TabComponent.SelectToggleByIndex(num);
		}
	}

	private bool CanToggleChange(int index, bool? _)
	{
		if (Info.Instance.IsInGamepad())
		{
			return true;
		}
		int value = ConfigCommonParamById.GetIntConfig("panel_interval_time").Value;
		if (LastClickTime.HasValue)
		{
			return Time.Instance.Now - LastClickTime.Value >= (double)value;
		}
		return true;
	}

	private void ToggleCallBack(int index)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		LastClickTime = Time.Instance.Now;
		UiDynamicTab data = TabDataList[index];
		EUiTabViewName eUiTabViewName = (EUiTabViewName)data.ChildViewName;
		MotorcycleEditTabItem tabItemByIndex = TabComponent.GetTabItemByIndex(index);
		if (OriginPartTabIndex > 0)
		{
			TabViewComponent.ToggleCallBack(data, eUiTabViewName, tabItemByIndex, OriginPartTabIndex);
			OriginPartTabIndex = 0;
		}
		else
		{
			TabViewComponent.ToggleCallBack(data, eUiTabViewName, tabItemByIndex);
		}
		CurSelectTabView = eUiTabViewName;
	}

	private CommonTabData GetCommonData(int index)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UiDynamicTab val = TabDataList[index];
		return new CommonTabData(val.Icon, new CommonTabTitleData(val.TabName));
	}

	private void CheckBtnEnable(EOutlookType itemType, int itemPart, int itemId)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		bool flag = itemType == EOutlookType.Sticker;
		((ULGUIBehaviour)GetExtendToggle(3)).RootUIComp.Get().SetUIActive(flag && itemPart == 3);
		bool flag2 = IsPresetModified();
		bool flag3 = CustomMode == EMotorcycleDiyCustomMode.NewCreate;
		((UUISelectableComponent)GetButton(7)).SetSelfInteractive(flag2 | flag3);
		IsModifyPreset = flag2;
	}

	private bool IsPresetModified()
	{
		if (LocalPresetData == null)
		{
			return false;
		}
		MotorcycleDiyModel instance = MotorcycleDiyModel.Instance;
		List<int> selectedStickerIdList = instance.GetSelectedStickerIdList();
		List<int> selectedDecorationIdList = instance.GetSelectedDecorationIdList();
		int selectedFrameId = instance.GetSelectedFrameId();
		int[] listB = LocalPresetData.StickerIds ?? new int[0];
		int[] listB2 = LocalPresetData.DecorateIds ?? new int[0];
		int frameId = LocalPresetData.FrameId;
		if (!IsSameIdList(selectedStickerIdList, listB))
		{
			return true;
		}
		if (!IsSameIdList(selectedDecorationIdList, listB2))
		{
			return true;
		}
		return selectedFrameId != frameId;
	}

	private bool IsSameIdList(List<int> listA, int[] listB)
	{
		if (listA.Count != listB.Length)
		{
			return false;
		}
		for (int i = 0; i < listA.Count; i++)
		{
			if (listA[i] != listB[i])
			{
				return false;
			}
		}
		return true;
	}

	private void CreateOrSaveDiyOutlookRequest()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (CustomMode == EMotorcycleDiyCustomMode.NewCreate)
		{
			UniTaskExtensions.ContinueWith<bool>(CreateDiyOutlookRequestAsync(), (Action<bool>)((bool isSuccess) =>
			{
				if (isSuccess)
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("DIYProjectTips02");
					CloseMe();
				}
			}));
			return;
		}
		UniTaskExtensions.ContinueWith<bool>(SaveDiyOutlookRequestAsync(), (Action<bool>)((bool isSuccess) =>
		{
			if (isSuccess)
			{
				((UUISelectableComponent)GetButton(7)).SetSelfInteractive(false);
				IsModifyPreset = false;
				ScrollingTipsController.Instance.ShowTipsByTextId("DIYProjectTips04");
				CloseMe();
			}
		}));
	}

	[AsyncStateMachine(typeof(_003CCreateDiyOutlookRequestAsync_003Ed__36))]
	private UniTask<bool> CreateDiyOutlookRequestAsync(bool isHome = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateDiyOutlookRequestAsync_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.isHome = isHome;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateDiyOutlookRequestAsync_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSaveDiyOutlookRequestAsync_003Ed__37))]
	private UniTask<bool> SaveDiyOutlookRequestAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSaveDiyOutlookRequestAsync_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSaveDiyOutlookRequestAsync_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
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
		if (CurSelectTabView == EUiTabViewName.MotorcycleDiyEditFrameTabView)
		{
			val = MotorDiyConfig.Instance.GetMotorFramePartConfig();
		}
		else
		{
			EUiTabViewName? curSelectTabView = CurSelectTabView;
			EUiTabViewName motorcycleDiyEditStickerTabView = EUiTabViewName.MotorcycleDiyEditStickerTabView;
			if (curSelectTabView.HasValue && curSelectTabView.GetValueOrDefault() == motorcycleDiyEditStickerTabView && partTabIndex > 0)
			{
				val2 = MotorDiyConfig.Instance.GetMotorStickerPartConfig(partTabIndex);
			}
			else
			{
				curSelectTabView = CurSelectTabView;
				motorcycleDiyEditStickerTabView = EUiTabViewName.MotorcycleDiyEditDecorationTabView;
				if (curSelectTabView.HasValue && curSelectTabView.GetValueOrDefault() == motorcycleDiyEditStickerTabView && partTabIndex > 0)
				{
					val3 = MotorDiyConfig.Instance.GetMotorDecorationPartConfig(partTabIndex);
				}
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
			string[] array3 = (IsNotHidingUi ? array : (array2 ?? array));
			string handleName = array3[0];
			if (partTabIndex == 3 && array3.Length > 1)
			{
				handleName = (IsPartDefaultCam ? array3[0] : array3[1]);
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

	private void OnTabCameraClick(int partIndex)
	{
		CurSelectPart = partIndex;
		PushPartCameraHandle(partIndex);
		StartMaskTimer();
	}

	private void OnSelectItemClick(EOutlookType itemType, int itemPart, int itemId)
	{
		CheckBtnEnable(itemType, itemPart, itemId);
	}

	private void OnEditPresetChanged(EOutlookType outlookType, bool isModified)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (TabComponent == null || TabDataList.Count == 0)
		{
			return;
		}
		EUiTabViewName? eUiTabViewName = outlookType switch
		{
			EOutlookType.Frame => (EUiTabViewName?)EUiTabViewName.MotorcycleDiyEditFrameTabView, 
			EOutlookType.Sticker => EUiTabViewName.MotorcycleDiyEditStickerTabView, 
			EOutlookType.Decoration => EUiTabViewName.MotorcycleDiyEditDecorationTabView, 
			_ => null, 
		};
		if (!eUiTabViewName.HasValue)
		{
			return;
		}
		for (int i = 0; i < TabDataList.Count; i++)
		{
			UiDynamicTab val = TabDataList[i];
			EUiTabViewName value = (EUiTabViewName)val.ChildViewName;
			EUiTabViewName? eUiTabViewName2 = eUiTabViewName;
			if (value == eUiTabViewName2)
			{
				TabComponent.GetTabItemByIndex(i)?.SetSubRedDotVisible(isModified);
				break;
			}
		}
	}

	private MotorcycleDiyPresetData? GetLocalPresetData()
	{
		if (CustomMode == EMotorcycleDiyCustomMode.NewCreate)
		{
			return null;
		}
		return LocalPresetData;
	}

	private void OnTogChangeCameraPosClick(EToggleState toggleState)
	{
		IsPartDefaultCam = !IsPartDefaultCam;
		PushPartCameraHandle(3);
		StartMaskTimer();
	}

	private void OnBtnMotorDiySaveClick()
	{
		CreateOrSaveDiyOutlookRequest();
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
		GetItem(0).SetUIActive(state);
		PushPartCameraHandle(CurSelectPart);
	}

	protected void CloseClick()
	{
		bool flag = CustomMode == EMotorcycleDiyCustomMode.NewCreate;
		if (IsModifyPreset | flag)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(flag ? EConfirmBoxConfigId.MotorDiyNewPresetConfirm : EConfirmBoxConfigId.MotorDiyChangePresetConfirm);
			confirmBoxDataNew.FunctionMap[1] = () =>
			{
				MotorcycleUiModelParam param = new MotorcycleUiModelParam
				{
					FrameId = LocalPresetData.FrameId,
					StickerIds = (LocalPresetData.StickerIds ?? new int[0]),
					DecorationIds = (LocalPresetData.DecorateIds ?? new int[0])
				};
				MotorcycleUiModelUtil.Instance.LoadMotorByParam(VehicleSkeletalHandle, param, (UiModelBase _) =>
				{
					CloseMe();
				});
			};
			confirmBoxDataNew.FunctionMap[2] = CreateOrSaveDiyOutlookRequest;
			confirmBoxDataNew.IsEscViewTriggerCallBack = false;
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			CloseMe();
		}
	}

	private void AddHomeBtnExtraCallback()
	{
		UiBehaviourHomeBtn?.AddExtraAsyncCallback([AsyncStateMachine(typeof(_003C_003CAddHomeBtnExtraCallback_003Eb__49_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CAddHomeBtnExtraCallback_003Eb__49_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CAddHomeBtnExtraCallback_003Eb__49_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
	}
}
