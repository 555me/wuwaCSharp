using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Data.UiRoleCamera.Struct;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.InputView.Controller;
using CSharpScript.Game.Module.Motorcycle.Model;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MotorcycleDiyImportPresetView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EMotorDiyPresetComponent
	{
		public const int CurPresetItem = 0;

		public const int PresetScroll = 1;

		public const int PresetContent = 2;

		public const int PresetToggle = 3;

		public const int PresetTipsItem = 4;

		public const int TexFramePartIcon = 5;

		public const int TexFrameIcon = 6;

		public const int StickerScroll = 7;

		public const int StickerContent = 8;

		public const int StickerItem = 9;

		public const int DecorateScroll = 10;

		public const int DecorateContent = 11;

		public const int DecorateItem = 12;

		public const int BtnImportPreset = 13;

		public const int CaptionItem = 14;

		public const int PnlFrame = 15;

		public const int PnlSticker = 16;

		public const int PnlDecorate = 17;

		public const int DragComponent = 18;

		public const int TogCustomPreset = 19;

		public const int TogOfficialPreset = 20;

		public const int TxtPresetCount = 21;

		public const int PnlEmpty = 22;

		public const int BtnCreatePreset = 23;

		public const int TogEye = 24;

		public const int BtnEditName = 25;

		public const int RightBottomBtnLayout = 26;

		public const int BtnDeletePreset = 27;

		public const int BtnEditPreset = 28;

		public const int BtnSaveNewPreset = 29;

		public const int PnlMaxTips = 30;

		public const int NotHideUIItem = 31;

		public const int CurUsePresetName = 32;

		public const int PnlCurPreset = 33;

		public const int PnlPresetCount = 34;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleDiyImportPresetView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_029c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_02af: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleDiyImportPresetView CS_0024_003C_003E8__locals44 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals44.CaptionItem = new PopupCaptionItem();
					CS_0024_003C_003E8__locals44.PresetScrollView = new GenericScrollViewNew<MotorcycleDiyPresetItem, MotorcycleDiyPresetData>(CS_0024_003C_003E8__locals44.GetScrollViewWithScrollbar(1), CS_0024_003C_003E8__locals44.InitPresetScrollItem);
					CS_0024_003C_003E8__locals44.StickerScrollView = new GenericScrollViewNew<MotorcycleDiyPresetStickerItem, MotorcycleDiyEditStickerDecoItemData>(CS_0024_003C_003E8__locals44.GetScrollViewWithScrollbar(7), CS_0024_003C_003E8__locals44.InitStickerScrollItem);
					CS_0024_003C_003E8__locals44.DecorateScrollView = new GenericScrollViewNew<MotorcycleDiyPresetDecorationItem, MotorcycleDiyEditStickerDecoItemData>(CS_0024_003C_003E8__locals44.GetScrollViewWithScrollbar(10), CS_0024_003C_003E8__locals44.InitDecorateScrollItem);
					CS_0024_003C_003E8__locals44.CurPresetItem = new MotorcycleDiyPresetItem();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						CS_0024_003C_003E8__locals44.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals44.GetItem(14)).GetOwner()),
						CS_0024_003C_003E8__locals44.CurPresetItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals44.GetItem(0)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__26>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals44.CaptionItem.SetCloseCallBack(CS_0024_003C_003E8__locals44.OnCloseClick);
				CS_0024_003C_003E8__locals44.CaptionItem.SetHelpBtnActive(state: false);
				CS_0024_003C_003E8__locals44.MaxCustomPresetNum = ConfigCommonParamById.GetIntConfig("MotorOutlookPresetSaveMax").GetValueOrDefault();
				CS_0024_003C_003E8__locals44.DefaultCustomPresetName = ConfigMultiTextLang.GetLocalTextNew("DIYProjectDefaultName", (string)null) ?? string.Empty;
				MotorcycleDiyModel instance = MotorcycleDiyModel.Instance;
				CS_0024_003C_003E8__locals44.TempCreatePresetData = new MotorcycleDiyPresetData
				{
					FrameId = instance.GetDefaultFrameId(),
					StickerIds = instance.GetDefaultStickerIdList().ToArray(),
					DecorateIds = instance.GetDefaultDecorationIdList().ToArray(),
					Name = CS_0024_003C_003E8__locals44.DefaultCustomPresetName
				};
				CS_0024_003C_003E8__locals44.CurCustomPresetData = CS_0024_003C_003E8__locals44.BuildCurrentPresetData();
				CS_0024_003C_003E8__locals44.CurPresetItem.OnClickToggleBack = CS_0024_003C_003E8__locals44.OnClickPresetItem;
				CS_0024_003C_003E8__locals44.CurPresetItem.RefreshPresetInfo(CS_0024_003C_003E8__locals44.CurCustomPresetData);
				CS_0024_003C_003E8__locals44.CurPresetItem.OnSelected(fireEvent: true);
				CS_0024_003C_003E8__locals44.CustomToggle = CS_0024_003C_003E8__locals44.GetExtendToggle(19);
				UUIExtendToggle? customToggle = CS_0024_003C_003E8__locals44.CustomToggle;
				if (customToggle != null)
				{
					customToggle.SetToggleStateForce((EToggleState)1, false, false, false);
				}
				CS_0024_003C_003E8__locals44.OfficialToggle = CS_0024_003C_003E8__locals44.GetExtendToggle(20);
				if (CS_0024_003C_003E8__locals44.CustomToggle != null)
				{
					CS_0024_003C_003E8__locals44.CustomToggle.CanExecuteChange.Bind((Func<bool>)(() =>
					{
						//IL_0006: Unknown result type (might be due to invalid IL or missing references)
						//IL_000c: Invalid comparison between Unknown and I4
						return (int)CS_0024_003C_003E8__locals44.CustomToggle.GetToggleState() != 1;
					}));
				}
				if (CS_0024_003C_003E8__locals44.OfficialToggle != null)
				{
					CS_0024_003C_003E8__locals44.OfficialToggle.CanExecuteChange.Bind((Func<bool>)(() =>
					{
						//IL_0006: Unknown result type (might be due to invalid IL or missing references)
						//IL_000c: Invalid comparison between Unknown and I4
						return (int)CS_0024_003C_003E8__locals44.OfficialToggle.GetToggleState() != 1;
					}));
				}
				CS_0024_003C_003E8__locals44.InitCameraInputData();
				UActorComponent componentByClass = ((AActor)((UUIScrollViewComponent)CS_0024_003C_003E8__locals44.GetScrollViewWithScrollbar(1)).Content.Get()).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
				UUIInturnAnimController animController = (UUIInturnAnimController)(object)((componentByClass is UUIInturnAnimController) ? componentByClass : null);
				CS_0024_003C_003E8__locals44.AnimController = animController;
				UUIInturnAnimController? animController2 = CS_0024_003C_003E8__locals44.AnimController;
				if (animController2 != null)
				{
					animController2.Play("", -1, false);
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
	private struct _003COnConfirmRenameForCreate_003Ed__55 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ErrorCode> _003C_003Et__builder;

		public string input;

		public MotorcycleDiyImportPresetView _003C_003E4__this;

		private MotorcycleDiyModel _003Cmodel_003E5__2;

		private Awaiter<ErrorCode> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleDiyImportPresetView motorcycleDiyImportPresetView = _003C_003E4__this;
			ErrorCode result2;
			try
			{
				Awaiter<ErrorCode> val;
				if (num != 0)
				{
					_003Cmodel_003E5__2 = MotorcycleDiyModel.Instance;
					val = MotorcycleDiyController.Instance.CreateMotorOutlookPresetRequestAsync(_003Cmodel_003E5__2.GetEquippedStickerIdList(), _003Cmodel_003E5__2.GetEquippedDecorationIdList(), _003Cmodel_003E5__2.GetEquippedFrameId(), input).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ErrorCode>, _003COnConfirmRenameForCreate_003Ed__55>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ErrorCode result = val.GetResult();
				if ((int)result == 0)
				{
					_003Cmodel_003E5__2.ResetSelectedItemInfo();
					motorcycleDiyImportPresetView.RefreshLeftPresetInfo(isCustom: true, _003Cmodel_003E5__2.GetAllPresetDataList(isCustom: true).Count - 1);
					ScrollingTipsController.Instance.ShowTipsByTextId("DIYProjectTips02");
				}
				result2 = result;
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
			_003C_003Et__builder.SetResult(result2);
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
	private struct _003COnConfirmRenameForEdit_003Ed__56 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ErrorCode> _003C_003Et__builder;

		public MotorcycleDiyImportPresetView _003C_003E4__this;

		public string input;

		private Awaiter<ErrorCode> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleDiyImportPresetView motorcycleDiyImportPresetView = _003C_003E4__this;
			ErrorCode result;
			try
			{
				Awaiter<ErrorCode> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ab;
				}
				if (motorcycleDiyImportPresetView.CurCustomPresetData != null)
				{
					val = MotorcycleDiyController.Instance.EditMotorOutlookPresetRequestAsync(motorcycleDiyImportPresetView.CurCustomPresetData.CustomId, motorcycleDiyImportPresetView.CurCustomPresetData.StickerIds, motorcycleDiyImportPresetView.CurCustomPresetData.DecorateIds, motorcycleDiyImportPresetView.CurCustomPresetData.FrameId, input).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ErrorCode>, _003COnConfirmRenameForEdit_003Ed__56>(ref val, ref this);
						return;
					}
					goto IL_00ab;
				}
				result = (ErrorCode)3;
				goto end_IL_000e;
				IL_00ab:
				ErrorCode result2 = val.GetResult();
				if ((int)result2 == 0)
				{
					motorcycleDiyImportPresetView.RefreshLeftPresetInfo(isCustom: true, motorcycleDiyImportPresetView.CustomPresetDataIndex);
					ScrollingTipsController.Instance.ShowTipsByTextId("DIYProjectTips05");
				}
				result = result2;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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

	private PopupCaptionItem? CaptionItem;

	private MotorcycleDiyPresetItem? CurPresetItem;

	private GenericScrollViewNew<MotorcycleDiyPresetItem, MotorcycleDiyPresetData>? PresetScrollView;

	private GenericScrollViewNew<MotorcycleDiyPresetStickerItem, MotorcycleDiyEditStickerDecoItemData>? StickerScrollView;

	private GenericScrollViewNew<MotorcycleDiyPresetDecorationItem, MotorcycleDiyEditStickerDecoItemData>? DecorateScrollView;

	private UUIExtendToggle? CustomToggle;

	private UUIExtendToggle? OfficialToggle;

	private UUIExtendToggle? CurrentSelectToggle;

	private UUIInturnAnimController? AnimController;

	public UiCameraInputBinding CameraInputBinding = new UiCameraInputBinding();

	private List<int> PresetStickerIds = new List<int>();

	private List<int> PresetDecorationIds = new List<int>();

	private int PresetFrameId;

	private MotorcycleDiyPresetData? CurCustomPresetData;

	private MotorcycleDiyPresetData? TempCreatePresetData;

	private int CustomPresetDataIndex = -1;

	private string DefaultCustomPresetName = string.Empty;

	private int MaxCustomPresetNum;

	private bool IsNotHidingUi = true;

	private bool IsEyeActiveFromGamepad;

	private readonly int[] TwoBtnWidthAndOffsetX = new int[2] { 830, -490 };

	private readonly int[] OneBtnWidthAndOffsetX = new int[2] { 637, -390 };

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIScrollViewWithScrollbarComponent)),
			(2, typeof(UUIVerticalLayout)),
			(3, typeof(UUIExtendToggle)),
			(4, typeof(UUIItem)),
			(5, typeof(UUITexture)),
			(6, typeof(UUITexture)),
			(7, typeof(UUIScrollViewWithScrollbarComponent)),
			(8, typeof(UUIHorizontalLayout)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIScrollViewWithScrollbarComponent)),
			(11, typeof(UUIHorizontalLayout)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIButtonComponent)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIDraggableComponent)),
			(22, typeof(UUIItem)),
			(30, typeof(UUIItem)),
			(21, typeof(UUIText)),
			(19, typeof(UUIExtendToggle)),
			(20, typeof(UUIExtendToggle)),
			(24, typeof(UUIExtendToggle)),
			(26, typeof(UUIHorizontalLayout)),
			(23, typeof(UUIButtonComponent)),
			(27, typeof(UUIButtonComponent)),
			(28, typeof(UUIButtonComponent)),
			(29, typeof(UUIButtonComponent)),
			(25, typeof(UUIButtonComponent)),
			(31, typeof(UUIItem)),
			(32, typeof(UUIText)),
			(33, typeof(UUIItem)),
			(34, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(19, new Action<EToggleState>(OnTogCustomPresetClick)),
			(20, new Action<EToggleState>(OnTogOfficialPresetClick)),
			(24, new Action<EToggleState>(OnTogEyeClick)),
			(23, new Action(OnBtnCreatePresetClick)),
			(27, new Action(OnBtnDeletePresetClick)),
			(28, new Action(OnBtnEditPresetClick)),
			(29, new Action(OnBtnSaveToNewPresetClick)),
			(25, new Action(OnBtnEditNameClick)),
			(13, new Action(OnBtnImportPresetClick))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__26))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__26>(ref obj);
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
		MotorcycleUiModelUtil.Instance.DestroyMotor(VehicleSkeletalHandle);
		VehicleSkeletalHandle = null;
	}

	protected override void OnBeforeShow()
	{
		MotorcycleUiModelUtil.Instance.ShowMotor(VehicleSkeletalHandle, isShow: true);
		RefreshLeftPresetInfo(isCustom: true, CustomPresetDataIndex);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.MotorDiyFullOutlookUpdate, (Action)OnUpdateAllPresetInfo);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.MotorDiyFullOutlookUpdate, (Action)OnUpdateAllPresetInfo);
	}

	protected override void OnAfterShow()
	{
		CameraInputBinding.Bind();
	}

	protected override void OnBeforeHide()
	{
		MotorcycleUiModelUtil.Instance.ShowMotor(VehicleSkeletalHandle, isShow: false);
		CameraInputBinding.Unbind();
	}

	private void OnClickPresetItem(MotorcycleDiyPresetData data, int listIndex, UUIExtendToggle toggle)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentSelectToggle != null)
		{
			CurrentSelectToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		CurrentSelectToggle = toggle;
		CurrentSelectToggle.SetToggleState((EToggleState)1, false, false, false);
		CustomPresetDataIndex = listIndex;
		RefreshRightPresetInfo(data);
	}

	private MotorcycleDiyPresetItem InitPresetScrollItem()
	{
		return new MotorcycleDiyPresetItem
		{
			OnClickToggleBack = OnClickPresetItem
		};
	}

	private MotorcycleDiyPresetStickerItem InitStickerScrollItem()
	{
		return new MotorcycleDiyPresetStickerItem();
	}

	private MotorcycleDiyPresetDecorationItem InitDecorateScrollItem()
	{
		return new MotorcycleDiyPresetDecorationItem();
	}

	private void RefreshLeftPresetInfo(bool isCustom, int selectIndex = -1, bool needScroll = true, bool playGridAnim = false)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		List<MotorcycleDiyPresetData> allPresetDataList = MotorcycleDiyModel.Instance.GetAllPresetDataList(isCustom);
		int count = allPresetDataList.Count;
		bool flag = count >= MaxCustomPresetNum;
		((ULGUIBehaviour)GetButton(23)).RootUIComp.Get().SetUIActive(isCustom);
		((UUISelectableComponent)GetButton(23)).SetSelfInteractive(!flag);
		GetItem(4).SetUIActive(!isCustom);
		GetItem(33).SetUIActive(isCustom);
		GetItem(34).SetUIActive(isCustom);
		GetItem(22).SetUIActive(count <= 0);
		LguiUtil.Instance.SetLocalTextNew(GetText(21), "DIYProjectList", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { count, MaxCustomPresetNum }));
		PresetScrollView.SetActive(count > 0);
		PresetScrollView.RefreshByData(allPresetDataList, () =>
		{
			GetItem(4).SetAsLastHierarchy();
			if (selectIndex < 0)
			{
				CurPresetItem?.OnSelected(fireEvent: true);
			}
			else
			{
				UUIItem selectItem = PresetScrollView.GetItemByIndex(selectIndex);
				if (needScroll && selectItem != null)
				{
					PresetScrollView.LateScrollTo(selectItem, () =>
					{
						PresetScrollView.SelectGridProxy(selectIndex);
						UiNavigationNewController.Instance.SetNavigationFocusForView(selectItem);
					});
				}
				else
				{
					PresetScrollView.SelectGridProxy(selectIndex);
					if (selectItem != null)
					{
						UiNavigationNewController.Instance.SetNavigationFocusForView(selectItem);
					}
				}
			}
		}, playGridAnim);
	}

	private MotorcycleDiyPresetData BuildCurrentPresetData()
	{
		return new MotorcycleDiyPresetData
		{
			IsCurEquipped = true,
			Name = (ConfigMultiTextLang.GetLocalTextNew("DIYProjectPresent", (string)null) ?? string.Empty),
			FrameId = MotorcycleDiyModel.Instance.GetEquippedFrameId(),
			StickerIds = MotorcycleDiyModel.Instance.GetEquippedStickerIdList().ToArray(),
			DecorateIds = MotorcycleDiyModel.Instance.GetEquippedDecorationIdList().ToArray()
		};
	}

	private void RefreshRightPresetInfo(MotorcycleDiyPresetData data)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		RefreshFramePresetInfo(data);
		RefreshStickerPresetInfo(data);
		RefreshDecorationPresetInfo(data);
		bool uIActive = data.CustomId > 0;
		int count = MotorcycleDiyModel.Instance.GetAllPresetDataList(isCustom: true).Count;
		bool isCurEquipped = data.IsCurEquipped;
		bool flag = count >= MaxCustomPresetNum;
		GetItem(30).SetUIActive(isCurEquipped & flag);
		((ULGUIBehaviour)GetButton(29)).RootUIComp.Get().SetUIActive(isCurEquipped && !flag);
		((ULGUIBehaviour)GetButton(27)).RootUIComp.Get().SetUIActive(uIActive);
		((ULGUIBehaviour)GetButton(25)).RootUIComp.Get().SetUIActive(uIActive);
		((ULGUIBehaviour)GetButton(28)).RootUIComp.Get().SetUIActive(uIActive);
		((ULGUIBehaviour)GetButton(13)).RootUIComp.Get().SetUIActive(!isCurEquipped);
		GetText(32).SetText(data.Name, true);
		if (data.CustomId > 0)
		{
			CurCustomPresetData = data;
		}
		bool flag2 = ((ULGUIBehaviour)GetButton(25)).RootUIComp.Get().IsUIActiveSelf();
		UUIItem val = ((ULGUIBehaviour)GetHorizontalLayout(26)).RootUIComp.Get();
		val.SetWidth((float)(flag2 ? TwoBtnWidthAndOffsetX[0] : OneBtnWidthAndOffsetX[0]));
		val.SetAnchorOffsetX((float)(flag2 ? TwoBtnWidthAndOffsetX[1] : OneBtnWidthAndOffsetX[1]));
		if (IsEyeActiveFromGamepad)
		{
			IsEyeActiveFromGamepad = false;
			return;
		}
		MotorcycleUiModelParam param = new MotorcycleUiModelParam
		{
			FrameId = PresetFrameId,
			StickerIds = PresetStickerIds.ToArray(),
			DecorationIds = PresetDecorationIds.ToArray()
		};
		MotorcycleUiModelUtil.Instance.LoadMotorByParam(VehicleSkeletalHandle, param);
	}

	private void RefreshStickerPresetInfo(MotorcycleDiyPresetData data)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>(data.StickerIds);
		List<MotorcycleDiyEditStickerDecoItemData> list2 = new List<MotorcycleDiyEditStickerDecoItemData>();
		Nullable val = null;
		for (int i = 0; i < list.Count; i++)
		{
			int num = list[i];
			if (num > 0)
			{
				val = MotorDiyConfig.Instance.GetMotorStickerConfig(num);
			}
			MotorcycleDiyEditStickerDecoItemData motorcycleDiyEditStickerDecoItemData = new MotorcycleDiyEditStickerDecoItemData();
			motorcycleDiyEditStickerDecoItemData.Part = i + 1;
			motorcycleDiyEditStickerDecoItemData.ItemId = num;
			int qualityId;
			MotorSticker value;
			if (!val.HasValue)
			{
				qualityId = 0;
			}
			else
			{
				value = val.Value;
				qualityId = value.QualityId;
			}
			motorcycleDiyEditStickerDecoItemData.QualityId = qualityId;
			int sortIndex;
			if (!val.HasValue)
			{
				sortIndex = 0;
			}
			else
			{
				value = val.Value;
				sortIndex = value.SortIndex;
			}
			motorcycleDiyEditStickerDecoItemData.SortIndex = sortIndex;
			motorcycleDiyEditStickerDecoItemData.IsSticker = true;
			list2.Add(motorcycleDiyEditStickerDecoItemData);
		}
		StickerScrollView.RefreshByData(list2);
		PresetStickerIds = list;
	}

	private void RefreshDecorationPresetInfo(MotorcycleDiyPresetData data)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>(data.DecorateIds);
		List<MotorcycleDiyEditStickerDecoItemData> list2 = new List<MotorcycleDiyEditStickerDecoItemData>();
		Nullable val = null;
		for (int i = 0; i < list.Count; i++)
		{
			int num = list[i];
			if (num > 0)
			{
				val = MotorDiyConfig.Instance.GetMotorDecorationConfig(num);
			}
			MotorcycleDiyEditStickerDecoItemData motorcycleDiyEditStickerDecoItemData = new MotorcycleDiyEditStickerDecoItemData();
			motorcycleDiyEditStickerDecoItemData.Part = i + 1;
			motorcycleDiyEditStickerDecoItemData.ItemId = num;
			int qualityId;
			MotorDecorations value;
			if (!val.HasValue)
			{
				qualityId = 0;
			}
			else
			{
				value = val.Value;
				qualityId = value.QualityId;
			}
			motorcycleDiyEditStickerDecoItemData.QualityId = qualityId;
			int sortIndex;
			if (!val.HasValue)
			{
				sortIndex = 0;
			}
			else
			{
				value = val.Value;
				sortIndex = value.SortIndex;
			}
			motorcycleDiyEditStickerDecoItemData.SortIndex = sortIndex;
			motorcycleDiyEditStickerDecoItemData.IsSticker = false;
			list2.Add(motorcycleDiyEditStickerDecoItemData);
		}
		DecorateScrollView.RefreshByData(list2);
		PresetDecorationIds = list;
	}

	private void RefreshFramePresetInfo(MotorcycleDiyPresetData data)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (data.FrameId > 0)
		{
			Nullable motorFrameConfig = MotorDiyConfig.Instance.GetMotorFrameConfig(data.FrameId);
			Nullable motorFramePartConfig = MotorDiyConfig.Instance.GetMotorFramePartConfig();
			if (motorFramePartConfig.HasValue && motorFrameConfig.HasValue)
			{
				MotorFramePart value = motorFramePartConfig.Value;
				SetTextureByPath(value.Icon, GetTexture(5));
				MotorFrame value2 = motorFrameConfig.Value;
				SetTextureByPath(value2.ModelIconPath, GetTexture(6));
			}
		}
		PresetFrameId = data.FrameId;
	}

	public void InitCameraInputData()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		SUiRoleCameraSetting? roleCameraConfig = UiRoleCameraConfig.Instance.GetRoleCameraConfig("摩托车预设界面");
		if (roleCameraConfig.HasValue)
		{
			AActor actorWithTag = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("RoleCase").Value, (ECollectActorType)1);
			if (actorWithTag != null)
			{
				FVectorDouble val = actorWithTag.D_K2_GetActorLocation();
				UiCameraInputBindingData data = new UiCameraInputBindingData
				{
					DragComponent = GetDraggable(18),
					CameraSettingConfig = roleCameraConfig.Value,
					SourceLocation = FVectorDouble.op_Implicit(ref val)
				};
				CameraInputBinding.Configure(data);
			}
		}
	}

	private void OnUpdateAllPresetInfo()
	{
		MotorcycleDiyPresetData curCustomPresetData = CurCustomPresetData;
		if (curCustomPresetData != null)
		{
			if (curCustomPresetData.OfficialId == 0)
			{
				CustomPresetDataIndex = -1;
				_ = MotorcycleDiyModel.Instance;
				RefreshLeftPresetInfo(isCustom: true, CustomPresetDataIndex, needScroll: false, playGridAnim: true);
				MotorcycleDiyPresetData data = BuildCurrentPresetData();
				CurPresetItem?.RefreshPresetInfo(data);
				CurPresetItem?.SetToggleState((EToggleState)1);
			}
			else
			{
				RefreshLeftPresetInfo(isCustom: false, 0, needScroll: false, playGridAnim: true);
			}
		}
	}

	private void OnTogCustomPresetClick(EToggleState toggleState)
	{
		UUIExtendToggle? officialToggle = OfficialToggle;
		if (officialToggle != null)
		{
			officialToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
		CurPresetItem?.SetToggleState((EToggleState)1);
		RefreshLeftPresetInfo(isCustom: true, -1, needScroll: true, playGridAnim: true);
		UiViewSequence?.PlaySequencePurely("Switch");
	}

	private void OnTogOfficialPresetClick(EToggleState toggleState)
	{
		UUIExtendToggle? customToggle = CustomToggle;
		if (customToggle != null)
		{
			customToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
		RefreshLeftPresetInfo(isCustom: false, 0, needScroll: false, playGridAnim: true);
		UiViewSequence?.PlaySequencePurely("Switch");
	}

	private void OnTogEyeClick(EToggleState toggleState)
	{
		IsNotHidingUi = !IsNotHidingUi;
		GetItem(31).SetUIActive(IsNotHidingUi);
		if (IsNotHidingUi && Info.Instance.IsInGamepad())
		{
			UUIItem itemByIndex = PresetScrollView.GetItemByIndex(CustomPresetDataIndex);
			if (itemByIndex != null)
			{
				IsEyeActiveFromGamepad = true;
				UiNavigationNewController.Instance.SetNavigationFocusForView(itemByIndex, checkDirty: true, waitListenerActive: true, suppressDefaultFind: true);
			}
		}
	}

	private void AutoSetSelectedFromPreset(MotorcycleDiyPresetData presetData)
	{
		MotorcycleDiyModel instance = MotorcycleDiyModel.Instance;
		for (int i = 0; i < presetData.StickerIds.Length; i++)
		{
			instance.SetSelectStickerInfo(i + 1, presetData.StickerIds[i]);
		}
		for (int j = 0; j < presetData.DecorateIds.Length; j++)
		{
			instance.SetSelectDecorationInfo(j + 1, presetData.DecorateIds[j]);
		}
		instance.SetSelectFrame(presetData.FrameId);
	}

	private void OnBtnCreatePresetClick()
	{
		if (TempCreatePresetData != null)
		{
			AutoSetSelectedFromPreset(TempCreatePresetData);
			OpenMotorcycleDiyRootViewData param = new OpenMotorcycleDiyRootViewData
			{
				PartTabIndex = 1,
				IsNeedResetMotor = true,
				PresetData = TempCreatePresetData,
				CustomMode = EMotorcycleDiyCustomMode.NewCreate,
				OnNewCustomPresetCreated = (int customPresetListIndex) =>
				{
					CustomPresetDataIndex = customPresetListIndex;
				}
			};
			UiManager.Instance.OpenView(EUiViewName.MotorcycleDiyEditRootView, param);
		}
	}

	private void OnBtnDeletePresetClick()
	{
		if (CurCustomPresetData == null)
		{
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.MotorDiyDeletePresetConfirm);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			MotorcycleDiyController.Instance.DeleteMotorOutlookPresetRequest(CurCustomPresetData.CustomId, () =>
			{
				CustomPresetDataIndex--;
				if (MotorcycleDiyModel.Instance.GetAllPresetDataList(isCustom: true).Count > 0)
				{
					CustomPresetDataIndex = Math.Max(CustomPresetDataIndex, 0);
				}
				if (CustomPresetDataIndex < 0)
				{
					CurPresetItem?.SetToggleState((EToggleState)1);
				}
				RefreshLeftPresetInfo(isCustom: true, CustomPresetDataIndex);
			});
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnBtnEditPresetClick()
	{
		if (CurCustomPresetData != null)
		{
			AutoSetSelectedFromPreset(CurCustomPresetData);
		}
		OpenMotorcycleDiyRootViewData param = new OpenMotorcycleDiyRootViewData
		{
			PartTabIndex = 1,
			IsNeedResetMotor = true,
			PresetData = CurCustomPresetData,
			CustomMode = EMotorcycleDiyCustomMode.Edit
		};
		UiManager.Instance.OpenView(EUiViewName.MotorcycleDiyEditRootView, param);
	}

	private void OnBtnSaveToNewPresetClick()
	{
		CommonInputViewController.Instance.OpenMotorcycleDiyNameInputView(OnConfirmRenameForCreate, DefaultCustomPresetName);
	}

	private void OnBtnEditNameClick()
	{
		CommonInputViewController.Instance.OpenMotorcycleDiyNameInputView(OnConfirmRenameForEdit, CurCustomPresetData?.Name ?? string.Empty);
	}

	[AsyncStateMachine(typeof(_003COnConfirmRenameForCreate_003Ed__55))]
	private UniTask<ErrorCode> OnConfirmRenameForCreate(string input)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnConfirmRenameForCreate_003Ed__55 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ErrorCode>.Create();
		obj._003C_003E4__this = this;
		obj.input = input;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnConfirmRenameForCreate_003Ed__55>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnConfirmRenameForEdit_003Ed__56))]
	private UniTask<ErrorCode> OnConfirmRenameForEdit(string input)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnConfirmRenameForEdit_003Ed__56 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ErrorCode>.Create();
		obj._003C_003E4__this = this;
		obj.input = input;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnConfirmRenameForEdit_003Ed__56>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnBtnImportPresetClick()
	{
		bool flag = PresetFrameId == MotorcycleDiyModel.Instance.GetEquippedFrameId();
		if (MotorcycleDiyModel.Instance.IsEquipFrameLockedByPlayer() && !flag)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("MotorDIYWarning02");
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.MotorcycleDiyImportConfirm);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			MotorcycleDiyController.Instance.EquipMotorOutLookRequest(PresetStickerIds, PresetDecorationIds, PresetFrameId, () =>
			{
				AutoSetSelectedFromPreset(new MotorcycleDiyPresetData
				{
					FrameId = PresetFrameId,
					StickerIds = PresetStickerIds.ToArray(),
					DecorateIds = PresetDecorationIds.ToArray()
				});
				if (CurCustomPresetData != null)
				{
					CurPresetItem?.RefreshPresetInfo(CurCustomPresetData);
				}
				ScrollingTipsController.Instance.ShowTipsByTextId("MotorDIYTips02");
				CloseMe();
			});
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnCloseClick()
	{
		MotorcycleUiModelUtil.Instance.LoadEquippedMotor(VehicleSkeletalHandle, (UiModelBase _) =>
		{
			CloseMe();
		});
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams[0] == "Preset")
		{
			int num = (int.TryParse(configParams[1], out var result) ? result : int.MinValue);
			IReadOnlyList<MotorcycleDiyPresetData> readOnlyList = PresetScrollView.GetGenericLayout()?.GetDatas();
			if (readOnlyList == null)
			{
				return null;
			}
			int displayIndex = -1;
			for (int i = 0; i < readOnlyList.Count; i++)
			{
				if (readOnlyList[i].OfficialId == num)
				{
					displayIndex = i;
					break;
				}
			}
			UUIItem val = PresetScrollView.GetGenericLayout()?.GetGridByDisplayIndex(displayIndex);
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		return null;
	}
}
