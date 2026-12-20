using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Data.UiModel.Struct;
using CSharpScript.Game.Module.Motorcycle.Model;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MotorcycleDiySkinView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EMotorDiySkinComponent
	{
		public const int CaptionItem = 0;

		public const int DefaultSkinToggle = 1;

		public const int BuySkinToggle = 2;

		public const int TxtSkinName = 3;

		public const int TxtSkinDesc = 4;

		public const int CustomizeLayout = 5;

		public const int CustomizeItem = 6;

		public const int Deprecated = 7;

		public const int ObtainItem = 8;

		public const int BtnConfirm = 9;

		public const int DragComponent = 10;

		public const int ObtainParentItem = 11;

		public const int TxtSkinTypeDescription = 12;

		public const int BtnBack = 13;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleDiySkinView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleDiySkinView CS_0024_003C_003E8__locals47 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals47.NormalSkinTogItem = new MotorcycleDiySkinTogItem();
					CS_0024_003C_003E8__locals47.BuySkinTogItem = new MotorcycleDiySkinTogItem();
					CS_0024_003C_003E8__locals47.ObtainItem = new MotorcycleDiySkinObtainItem();
					CS_0024_003C_003E8__locals47.ConfirmBtnItem = new ButtonItem();
					CS_0024_003C_003E8__locals47.CaptionItem = new PopupCaptionItem();
					CS_0024_003C_003E8__locals47.CustomizeLayout = new GenericLayout<MotorcycleDiySkinListItem, MotorcycleDiySkinListItemData>((UUILayoutBase)(object)CS_0024_003C_003E8__locals47.GetVerticalLayout(5), CS_0024_003C_003E8__locals47.InitListItem);
					UniTask val = UniTask.WhenAll(new UniTask[5]
					{
						CS_0024_003C_003E8__locals47.NormalSkinTogItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals47.GetExtendToggle(1)).GetOwner()),
						CS_0024_003C_003E8__locals47.BuySkinTogItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals47.GetExtendToggle(2)).GetOwner()),
						CS_0024_003C_003E8__locals47.ObtainItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals47.GetItem(8)).GetOwner()),
						CS_0024_003C_003E8__locals47.ConfirmBtnItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals47.GetButton(9)).GetOwner()),
						CS_0024_003C_003E8__locals47.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals47.GetItem(0)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__33>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals47.NormalSkinTogItem.CanExecuteChange = CS_0024_003C_003E8__locals47.OnExecuteChangeSkinToggle;
				CS_0024_003C_003E8__locals47.BuySkinTogItem.CanExecuteChange = CS_0024_003C_003E8__locals47.OnExecuteChangeSkinToggle;
				CS_0024_003C_003E8__locals47.NormalSkinTogItem.OnClickToggleBack = CS_0024_003C_003E8__locals47.OnTogNormalSkinClick;
				CS_0024_003C_003E8__locals47.BuySkinTogItem.OnClickToggleBack = CS_0024_003C_003E8__locals47.OnTogBuySkinClick;
				CS_0024_003C_003E8__locals47.ObtainItem.OnClickObtainBack = CS_0024_003C_003E8__locals47.OnClickObtain;
				CS_0024_003C_003E8__locals47.NormalCustomizeDataList.AddRange(CS_0024_003C_003E8__locals47.GetCustomizeDataList(isBuy: false));
				CS_0024_003C_003E8__locals47.BuyCustomizeDataList.AddRange(CS_0024_003C_003E8__locals47.GetCustomizeDataList(isBuy: true));
				CS_0024_003C_003E8__locals47.NormalSkinTogItem.SetToggleStateForce((EToggleState)1, isFireEvent: false);
				CS_0024_003C_003E8__locals47.BuySkinTogItem.SetToggleStateForce((EToggleState)0, isFireEvent: false);
				CS_0024_003C_003E8__locals47.ConfirmBtnItem.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals47.OnClickConfirm();
				});
				CS_0024_003C_003E8__locals47.RefreshSkinTogItems(isInit: true);
				CS_0024_003C_003E8__locals47.RefreshCurSkinInfo();
				List<MotorcycleDiySkinListItemData> data = (MotorcycleDiyModel.Instance.IsEquipDefaultSkin() ? CS_0024_003C_003E8__locals47.NormalCustomizeDataList : CS_0024_003C_003E8__locals47.BuyCustomizeDataList);
				CS_0024_003C_003E8__locals47.CustomizeLayout.RefreshByData(data);
				CS_0024_003C_003E8__locals47.CloseRotationRollbackDuration = ConfigCommonParamById.GetFloatConfig("MotorDiySkinCloseResetTime") ?? CS_0024_003C_003E8__locals47.CloseRotationRollbackDuration;
				CS_0024_003C_003E8__locals47.AutoRotateDuration = ConfigCommonParamById.GetFloatConfig("MotorDiySkinRotateTime") ?? CS_0024_003C_003E8__locals47.AutoRotateDuration;
				CS_0024_003C_003E8__locals47.AutoRotateCenterCase = ConfigCommonParamById.GetStringConfig("MotorDiySkinRotateCase") ?? CS_0024_003C_003E8__locals47.AutoRotateCenterCase;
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

	private bool IsModelActive;

	private MotorcycleDiySkinTogItem? NormalSkinTogItem;

	private MotorcycleDiySkinTogItem? BuySkinTogItem;

	private MotorcycleDiySkinObtainItem? ObtainItem;

	private ButtonItem? ConfirmBtnItem;

	private GenericLayout<MotorcycleDiySkinListItem, MotorcycleDiySkinListItemData>? CustomizeLayout;

	private PopupCaptionItem? CaptionItem;

	private UiBehaviorModelInput? ModelInputBehavior;

	protected UiModelControlRotateComponent? ControlRotateComponent;

	private int CurSkinId;

	private int AcquireJumpSkinId;

	private readonly List<MotorcycleDiySkinListItemData> NormalCustomizeDataList = new List<MotorcycleDiySkinListItemData>();

	private readonly List<MotorcycleDiySkinListItemData> BuyCustomizeDataList = new List<MotorcycleDiySkinListItemData>();

	private float CloseRotationRollbackDuration = 0.6f;

	private float AutoRotateDuration = 10f;

	private string AutoRotateCenterCase = "FreeCase";

	private bool IsClosingWithRotate;

	private readonly Rotator InitialMotorRotator = Rotator.Create();

	private readonly Rotator RollbackStartRotator = Rotator.Create();

	private readonly Rotator RollbackTempRotator = Rotator.Create();

	private float RollbackElapsed;

	private TimerHandle? RollbackTimerHandle;

	private readonly Vector AutoRotateActorLocation = Vector.Create();

	private readonly Vector AutoRotateMeshRelativeLocation = Vector.Create();

	private readonly Vector AutoRotateCenterLocation = Vector.Create();

	private readonly Vector AutoRotateMeshOffset = Vector.Create();

	private readonly Vector MeshDefaultRelativeLocation = Vector.Create();

	private bool HasAutoRotateLocationCache;

	protected override void OnBeforeCreate()
	{
		ModelInputBehavior = new UiBehaviorModelInput();
		AddUiBehavior(ModelInputBehavior);
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIExtendToggle)),
			(2, typeof(UUIExtendToggle)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(12, typeof(UUIText)),
			(5, typeof(UUIVerticalLayout)),
			(6, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIDraggableComponent)),
			(11, typeof(UUIItem)),
			(13, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (13, new Action(OnBtnBackClick)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__33))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnHandlePostLoadScene(bool isSceneLoad)
	{
		if (MotorcycleUiModelUtil.Instance.CreateMotor(ref VehicleSkeletalHandle))
		{
			MotorcycleUiModelUtil.Instance.AlignMotorToSceneCase(VehicleSkeletalHandle);
		}
	}

	protected override void OnBeforeDestroy()
	{
		ClearCloseRotationRollbackTimer();
		IsModelActive = false;
		HasAutoRotateLocationCache = false;
		MotorcycleUiModelUtil.Instance.DestroyMotor(VehicleSkeletalHandle);
		VehicleSkeletalHandle = null;
		ControlRotateComponent = null;
	}

	protected override void OnBeforeShow()
	{
		IsModelActive = true;
		MotorcycleUiModelUtil.Instance.SetSoarWingEnabled(VehicleSkeletalHandle, isEnabled: true);
		MotorcycleUiModelUtil.Instance.ShowMotor(VehicleSkeletalHandle, isShow: true);
		InitModelInputData();
		MotorcycleUiModelUtil.Instance.LoadMotorBySkinId(VehicleSkeletalHandle, CurSkinId, (UiModelBase _) =>
		{
			RefreshAutoRotateParam();
		});
		RefreshSkinTogItemsFromShop();
	}

	protected override void OnAfterShow()
	{
		ClearCloseRotationRollbackTimer();
		IsClosingWithRotate = false;
		ControlRotateComponent?.Activate();
		CaptureInitialMotorRotation();
		ControlRotateComponent?.Deactivate();
		RefreshAutoRotateParam();
		MotorcycleUiModelUtil.Instance.SetAutoRotate(VehicleSkeletalHandle, isAutoRotate: true);
	}

	protected override void OnBeforeHide()
	{
		ResetAutoRotateLocation();
		ClearCloseRotationRollbackTimer();
		IsClosingWithRotate = false;
		MotorcycleUiModelUtil.Instance.SetAutoRotate(VehicleSkeletalHandle, isAutoRotate: false);
		MotorcycleUiModelUtil.Instance.ShowMotor(VehicleSkeletalHandle, isShow: false);
		MotorcycleUiModelUtil.Instance.SetSoarWingEnabled(VehicleSkeletalHandle, isEnabled: false);
		ControlRotateComponent?.Deactivate();
		IsModelActive = false;
	}

	protected override void OnHandleReleaseScene()
	{
		ClearCloseRotationRollbackTimer();
		IsClosingWithRotate = false;
		HasAutoRotateLocationCache = false;
	}

	private void CaptureInitialMotorRotation()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		AActor motorActor = GetMotorActor();
		if (motorActor != null)
		{
			Rotator initialMotorRotator = InitialMotorRotator;
			FRotator val = motorActor.K2_GetActorRotation();
			initialMotorRotator.FromUeRotator(ref val);
		}
	}

	private AActor? GetMotorActor()
	{
		if (!IsModelActive)
		{
			return null;
		}
		return (MotorcycleUiModelUtil.Instance.GetMotorModel(VehicleSkeletalHandle)?.CheckGetComponent<UiModelActorComponent>())?.Actor;
	}

	private void InitModelInputData()
	{
		UiModelBase motorModel = MotorcycleUiModelUtil.Instance.GetMotorModel(VehicleSkeletalHandle);
		UiModelControlRotateComponent uiModelControlRotateComponent = motorModel?.CheckGetComponent<UiModelControlRotateComponent>();
		if (uiModelControlRotateComponent == null)
		{
			return;
		}
		SUiModelRotateSetting uiModelRotateSettings = ModelUtil.GetUiModelRotateSettings("摩托车皮肤旋转");
		if (!((UnrealScriptStructProxy)(object)uiModelRotateSettings == (UnrealScriptStructProxy)null))
		{
			uiModelControlRotateComponent.InitDataByConfig(uiModelRotateSettings);
			UiModelInputData data = new UiModelInputData
			{
				DragComponent = GetDraggable(10),
				ModelBase = motorModel
			};
			ModelInputBehavior?.InitData(data);
			if (ModelInputBehavior != null)
			{
				ModelInputBehavior.OnDragBegin = OnMotorModelDragBegin;
				ModelInputBehavior.OnDragEnd = OnMotorModelDragEnd;
				ModelInputBehavior.OnGamepadInputBegin = OnMotorModelDragBegin;
				ModelInputBehavior.OnGamepadInputEnd = OnMotorModelDragEnd;
			}
			ControlRotateComponent = uiModelControlRotateComponent;
		}
	}

	private void RefreshAutoRotateParam()
	{
		if (!IsDestroyOrDestroying && IsModelActive && !IsClosingWithRotate)
		{
			SetAutoRotateCenterCase(AutoRotateCenterCase);
			MotorcycleUiModelUtil.Instance.InitAutoRotateParam(VehicleSkeletalHandle, AutoRotateDuration);
		}
	}

	private void SetAutoRotateCenterCase(string centerCase)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		ResetAutoRotateLocation();
		UiModelActorComponent? uiModelActorComponent = MotorcycleUiModelUtil.Instance.GetMotorModel(VehicleSkeletalHandle)?.CheckGetComponent<UiModelActorComponent>();
		AActor val = uiModelActorComponent?.Actor;
		USkeletalMeshComponent val2 = uiModelActorComponent?.MainMeshComponent;
		Nullable dynamicFName = FNameUtil.GetDynamicFName(centerCase);
		AActor val3 = ((!dynamicFName.HasValue) ? null : UKuroCollectActorComponent.GetActorWithTag(dynamicFName.Value, (ECollectActorType)1));
		if (val != null && val2 != null && val3 != null)
		{
			Vector autoRotateActorLocation = AutoRotateActorLocation;
			FVectorDouble val4 = val.D_K2_GetActorLocation();
			autoRotateActorLocation.FromUeVector(ref val4);
			Vector autoRotateMeshRelativeLocation = AutoRotateMeshRelativeLocation;
			FVector relativeLocation = ((USceneComponent)val2).RelativeLocation;
			autoRotateMeshRelativeLocation.FromUeVector(ref relativeLocation);
			Vector autoRotateCenterLocation = AutoRotateCenterLocation;
			val4 = val3.D_K2_GetActorLocation();
			autoRotateCenterLocation.FromUeVector(ref val4);
			AutoRotateMeshRelativeLocation.Addition(AutoRotateActorLocation, AutoRotateMeshOffset);
			AutoRotateMeshOffset.Subtraction(AutoRotateCenterLocation, AutoRotateMeshOffset);
			val.D_K2_SetActorLocation(AutoRotateCenterLocation.ToUeVector(false), false, ref WorldGlobal.SweepHitResult, false);
			((USceneComponent)val2).K2_SetRelativeLocation(AutoRotateMeshOffset.ToUeVectorOld(), false, ref WorldGlobal.SweepHitResult, false);
			HasAutoRotateLocationCache = true;
		}
	}

	private void ResetAutoRotateLocation()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		if (!IsModelActive || !HasAutoRotateLocationCache)
		{
			return;
		}
		UiModelActorComponent? uiModelActorComponent = MotorcycleUiModelUtil.Instance.GetMotorModel(VehicleSkeletalHandle)?.CheckGetComponent<UiModelActorComponent>();
		if (uiModelActorComponent != null)
		{
			AActor? actor = uiModelActorComponent.Actor;
			if (actor != null)
			{
				actor.D_K2_SetActorLocation(AutoRotateActorLocation.ToUeVector(false), false, ref WorldGlobal.SweepHitResult, false);
			}
		}
		if (uiModelActorComponent != null)
		{
			USkeletalMeshComponent? mainMeshComponent = uiModelActorComponent.MainMeshComponent;
			if (mainMeshComponent != null)
			{
				((USceneComponent)mainMeshComponent).K2_SetRelativeLocation(MeshDefaultRelativeLocation.ToUeVectorOld(), false, ref WorldGlobal.SweepHitResult, false);
			}
		}
		HasAutoRotateLocationCache = false;
	}

	private MotorcycleDiySkinListItem InitListItem()
	{
		return new MotorcycleDiySkinListItem();
	}

	private List<MotorcycleDiySkinListItemData> GetCustomizeDataList(bool isBuy)
	{
		List<MotorcycleDiySkinListItemData> list = new List<MotorcycleDiySkinListItemData>();
		int canCustomizeNum = 0;
		int canCustomizeNum2 = 0;
		int canCustomizeNum3 = 0;
		if (!isBuy)
		{
			canCustomizeNum = 1;
			canCustomizeNum2 = MotorcycleDiyDefine.MOTORCYCLE_DIY_STICKER_PART.Length;
			canCustomizeNum3 = MotorcycleDiyDefine.MOTORCYCLE_DIY_DECORATION_PART.Length;
		}
		list.Add(new MotorcycleDiySkinListItemData(EOutlookType.Frame, canCustomizeNum));
		list.Add(new MotorcycleDiySkinListItemData(EOutlookType.Sticker, canCustomizeNum2));
		list.Add(new MotorcycleDiySkinListItemData(EOutlookType.Decoration, canCustomizeNum3));
		return list;
	}

	private void RefreshCurSkinInfo()
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		bool flag = MotorcycleDiyModel.Instance.HasSkin(CurSkinId);
		bool flag2 = MotorcycleDiyModel.Instance.GetEquippedSkinId() == CurSkinId;
		Nullable motorSkinConfig = MotorDiyConfig.Instance.GetMotorSkinConfig(CurSkinId);
		GetItem(11).SetUIActive(!flag);
		ConfirmBtnItem?.SetUiActive(flag);
		if (motorSkinConfig.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(3);
			MotorSkin value = motorSkinConfig.Value;
			instance.SetLocalTextNew(text, value.Name);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(4);
			value = motorSkinConfig.Value;
			instance2.SetLocalTextNew(text2, value.BgDescription);
			LguiUtil instance3 = LguiUtil.Instance;
			UUIText? text3 = GetText(12);
			value = motorSkinConfig.Value;
			instance3.SetLocalTextNew(text3, value.TypeDescription);
			if (!flag)
			{
				MotorcycleDiySkinObtainItem? obtainItem = ObtainItem;
				if (obtainItem != null)
				{
					value = motorSkinConfig.Value;
					obtainItem.Refresh(value.GetItemAccessArray());
				}
			}
		}
		ConfirmBtnItem?.SetEnableClick(!flag2);
		ConfirmBtnItem?.SetLocalTextNew(flag2 ? "MotorSkin_OnUse" : "MotorSkin_UseButton");
	}

	private void RefreshSkinTogItems(bool isInit = false)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		MotorcycleDiyModel instance = MotorcycleDiyModel.Instance;
		int equippedSkinId = instance.GetEquippedSkinId();
		IReadOnlyList<MotorSkin> allMotorSkinList = MotorDiyConfig.Instance.GetAllMotorSkinList();
		MotorcycleDiySkinTogItem[] array = new MotorcycleDiySkinTogItem[2] { NormalSkinTogItem, BuySkinTogItem };
		for (int i = 0; i < allMotorSkinList.Count && i < array.Length; i++)
		{
			MotorcycleDiySkinTogItem motorcycleDiySkinTogItem = array[i];
			if (motorcycleDiySkinTogItem != null)
			{
				MotorSkin val = allMotorSkinList[i];
				bool flag = instance.HasSkin(val.Id);
				bool flag2 = equippedSkinId == val.Id;
				bool redDotVisible = instance.RedDotHasNewItem(val.Id);
				motorcycleDiySkinTogItem.Refresh(val.Id);
				motorcycleDiySkinTogItem.SetEquippedStatus(flag2);
				motorcycleDiySkinTogItem.SetLockedStatus(!flag);
				motorcycleDiySkinTogItem.SetRedDotVisible(redDotVisible);
				if (isInit)
				{
					CurSkinId = equippedSkinId;
					EToggleState state = (EToggleState)(flag2 ? 1 : 0);
					motorcycleDiySkinTogItem.SetToggleStateForce(state, isFireEvent: false);
				}
			}
		}
	}

	private void RefreshSkinTogItemsFromShop()
	{
		MotorcycleDiyModel instance = MotorcycleDiyModel.Instance;
		if (AcquireJumpSkinId == CurSkinId && instance.HasSkin(CurSkinId))
		{
			instance.CheckRedDotForAnyItem(CurSkinId);
			AcquireJumpSkinId = 0;
		}
		RefreshSkinTogItems();
	}

	private void TryCloseWithRotationRollback()
	{
		if (IsClosingWithRotate)
		{
			return;
		}
		IsClosingWithRotate = true;
		MotorcycleUiModelUtil.Instance.SetAutoRotate(VehicleSkeletalHandle, isAutoRotate: false);
		MotorcycleUiModelUtil.Instance.SetSoarWingEnabled(VehicleSkeletalHandle, isEnabled: false);
		ControlRotateComponent?.Deactivate();
		ResetAutoRotateLocation();
		if (!StartCloseRotationRollback())
		{
			IsClosingWithRotate = false;
		}
		int equippedSkinId = MotorcycleDiyModel.Instance.GetEquippedSkinId();
		MotorcycleUiModelUtil.Instance.LoadMotorBySkinId(VehicleSkeletalHandle, equippedSkinId, (UiModelBase _) =>
		{
			if (IsModelActive && !IsDestroyOrDestroying)
			{
				CloseMe();
			}
		});
	}

	private void OnCloseRotationRollbackDone()
	{
		ClearCloseRotationRollbackTimer();
		IsClosingWithRotate = false;
	}

	private bool StartCloseRotationRollback()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected Obj, but got Unknown
		AActor motorActor = GetMotorActor();
		if (motorActor == null || CloseRotationRollbackDuration <= 0f)
		{
			return false;
		}
		Rotator rollbackStartRotator = RollbackStartRotator;
		FRotator val = motorActor.K2_GetActorRotation();
		rollbackStartRotator.FromUeRotator(ref val);
		RollbackElapsed = 0f;
		ClearCloseRotationRollbackTimer();
		RollbackTimerHandle = TimerSystem.Instance.Forever((TTimerAction)UpdateCloseRotationRollback, 20f, 1f, (Stat)null, "MotorcycleDiySkinView.CloseRotationRollback", true);
		return RollbackTimerHandle != null;
	}

	private void UpdateCloseRotationRollback(float delta)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		AActor motorActor = GetMotorActor();
		if (motorActor == null)
		{
			OnCloseRotationRollbackDone();
			return;
		}
		RollbackElapsed += delta / 1000f;
		float num = MathUtils.Instance.Clamp(RollbackElapsed / CloseRotationRollbackDuration, 0f, 1f);
		Rotator.Lerp(RollbackStartRotator, InitialMotorRotator, EaseOutCubic(num), RollbackTempRotator);
		motorActor.K2_SetActorRotation(RollbackTempRotator.ToUeRotator(), false);
		if (num >= 1f)
		{
			OnCloseRotationRollbackDone();
		}
	}

	private void ClearCloseRotationRollbackTimer()
	{
		TimerHandle rollbackTimerHandle = RollbackTimerHandle;
		if (rollbackTimerHandle != null && TimerSystem.Instance.Has(rollbackTimerHandle))
		{
			TimerSystem.Instance.Remove(rollbackTimerHandle);
		}
		RollbackTimerHandle = null;
	}

	private float EaseOutCubic(float ratio)
	{
		float num = 1f - ratio;
		return 1f - num * num * num;
	}

	private void OnMotorModelDragBegin()
	{
		if (!IsClosingWithRotate)
		{
			MotorcycleUiModelUtil.Instance.SetAutoRotate(VehicleSkeletalHandle, isAutoRotate: false);
			ControlRotateComponent?.ResumeFromCurrentActorRotation();
		}
	}

	private void OnMotorModelDragEnd()
	{
		if (!IsClosingWithRotate)
		{
			ControlRotateComponent?.Deactivate();
			MotorcycleUiModelUtil.Instance.SetAutoRotate(VehicleSkeletalHandle, isAutoRotate: true);
		}
	}

	private void OnClickConfirm()
	{
		if (MotorcycleDiyModel.Instance.IsEquipFrameLockedByPlayer())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("MotorSkin_Tips03");
			return;
		}
		MotorcycleDiyController.Instance.EquipMotorSkinRequest(CurSkinId, () =>
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			RefreshSkinTogItems();
			RefreshCurSkinInfo();
			Nullable motorSkinConfig = MotorDiyConfig.Instance.GetMotorSkinConfig(CurSkinId);
			if (motorSkinConfig.HasValue)
			{
				MotorSkin value = motorSkinConfig.Value;
				string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null);
				ScrollingTipsController.Instance.ShowTipsByTextId("MotorSkin_Tips01", localTextNew);
			}
			MotorcycleDiyController.Instance.CloseDiyRootViewIfSkinNotEditable();
		});
	}

	private bool OnExecuteChangeSkinToggle(int skinId)
	{
		return skinId != CurSkinId;
	}

	private void OnClickObtain()
	{
		AcquireJumpSkinId = CurSkinId;
	}

	private void OnTogNormalSkinClick(int skinId)
	{
		BuySkinTogItem?.SetToggleStateForce((EToggleState)0, isFireEvent: false);
		CustomizeLayout?.RefreshByData(NormalCustomizeDataList);
		CurSkinId = skinId;
		ResetAutoRotateLocation();
		MotorcycleUiModelUtil.Instance.LoadMotorBySkinId(VehicleSkeletalHandle, skinId, (UiModelBase _) =>
		{
			RefreshAutoRotateParam();
		});
		RefreshCurSkinInfo();
	}

	private void OnTogBuySkinClick(int skinId)
	{
		NormalSkinTogItem?.SetToggleStateForce((EToggleState)0, isFireEvent: false);
		CustomizeLayout?.RefreshByData(BuyCustomizeDataList);
		CurSkinId = skinId;
		ResetAutoRotateLocation();
		MotorcycleUiModelUtil.Instance.LoadMotorBySkinId(VehicleSkeletalHandle, skinId, (UiModelBase _) =>
		{
			RefreshAutoRotateParam();
		});
		RefreshCurSkinInfo();
		BuySkinTogItem?.SetRedDotVisible(isVisible: false);
		MotorcycleDiyModel.Instance.CheckRedDotForAnyItem(skinId);
	}

	private void OnBtnBackClick()
	{
		TryCloseWithRotationRollback();
	}
}
