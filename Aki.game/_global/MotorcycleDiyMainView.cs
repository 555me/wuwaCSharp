using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Data.UiRoleCamera.Struct;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MotorcycleDiyMainView : UiTabViewBase
{
	private class EComponent
	{
		public const int TogEye = 0;

		public const int PanelSkinTitle = 1;

		public const int BtnSkin = 2;

		public const int TexSkinIcon = 3;

		public const int TxtSkinTitle = 4;

		public const int PanelTitle = 5;

		public const int TxtTitle = 6;

		public const int TxtDesc = 7;

		public const int PanelMotorFrame = 8;

		public const int PanelMotorSticker = 9;

		public const int PanelMotorDecoration = 10;

		public const int BtnImportPreset = 11;

		public const int PanelHideUI = 12;

		public const int DragComponent = 13;

		public const int RedDotItem = 14;

		public const int ToggleScene = 15;

		public const int ToggleSceneRedDot = 16;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleDiyMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleDiyMainView motorcycleDiyMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					motorcycleDiyMainView.FramePanel = new MotorcycleDiyFramePanel();
					motorcycleDiyMainView.StickerPanel = new MotorcycleDiyStickerPanel();
					motorcycleDiyMainView.DecoratePanel = new MotorcycleDiyDecoratePanel();
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						motorcycleDiyMainView.FramePanel.CreateThenShowByActorAsync(((UActorComponent)motorcycleDiyMainView.GetItem(8)).GetOwner()),
						motorcycleDiyMainView.StickerPanel.CreateThenShowByActorAsync(((UActorComponent)motorcycleDiyMainView.GetItem(9)).GetOwner()),
						motorcycleDiyMainView.DecoratePanel.CreateThenShowByActorAsync(((UActorComponent)motorcycleDiyMainView.GetItem(10)).GetOwner())
					});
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
				motorcycleDiyMainView.InitCameraInputData();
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

	private MotorcycleDiyFramePanel? FramePanel;

	private MotorcycleDiyStickerPanel? StickerPanel;

	private MotorcycleDiyDecoratePanel? DecoratePanel;

	public UiCameraInputBinding CameraInputBinding = new UiCameraInputBinding();

	private bool IsObserving;

	private bool IsDiyEditable;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIText)),
			(6, typeof(UUIText)),
			(7, typeof(UUIText)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIButtonComponent)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIDraggableComponent)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIExtendToggle)),
			(16, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action<EToggleState>(OnTogEyeClick)),
			(2, new Action(OnBtnSkinClick)),
			(11, new Action(OnBtnImportPresetClick)),
			(15, new Action<EToggleState>(OnToggleSceneClick))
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

	protected override void OnBeforeShow()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		int equippedSkinId = MotorcycleDiyModel.Instance.GetEquippedSkinId();
		Nullable motorSkinConfig = MotorDiyConfig.Instance.GetMotorSkinConfig(equippedSkinId);
		if (motorSkinConfig.HasValue)
		{
			MotorSkin value = motorSkinConfig.Value;
			IsDiyEditable = value.Editable;
			value = motorSkinConfig.Value;
			SetTextureByPath(value.MainIcon, GetTexture(3));
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(4);
			value = motorSkinConfig.Value;
			instance.SetLocalTextNew(text, value.Name);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(7);
			value = motorSkinConfig.Value;
			instance2.SetLocalTextNew(text2, value.BgDescription);
			FramePanel.Refresh(MotorcycleDiyModel.Instance.GetEquippedFrameId());
			FramePanel.SetEditable(IsDiyEditable);
			StickerPanel.Refresh(MotorcycleDiyModel.Instance.GetEquippedStickerIdList());
			StickerPanel.SetEditable(IsDiyEditable);
			((ULGUIBehaviour)GetButton(11)).RootUIComp.Get().SetUIActive(IsDiyEditable);
			((ULGUIBehaviour)GetDraggable(13)).RootUIComp.Get().SetUIActive(IsObserving);
			if (IsObserving)
			{
				CameraInputBinding.Bind();
			}
			else
			{
				CameraInputBinding.Unbind();
			}
			DecoratePanel.Refresh(MotorcycleDiyModel.Instance.GetEquippedDecorationIdList());
			DecoratePanel.SetEditable(IsDiyEditable);
			MotorcycleDevelopModel.Instance.UpdateSelectedTreeType(0);
			GetItem(14).SetUIActive(MotorcycleDiyModel.Instance.RedDotHasNewSkin());
			RedDotController.Instance.BindRedDot(ERedDotName.MotorcycleSceneButtonRedDot, GetItem(16));
		}
	}

	protected override void OnAfterShow()
	{
		if (IsObserving)
		{
			CameraInputBinding.Bind();
		}
		EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "MotorDiyViewShow");
	}

	protected override void OnBeforeHide()
	{
		CameraInputBinding.Unbind();
		RedDotController.Instance.UnBindRedDot(ERedDotName.MotorcycleSceneButtonRedDot);
	}

	public void InitCameraInputData()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		SUiRoleCameraSetting? roleCameraConfig = UiRoleCameraConfig.Instance.GetRoleCameraConfig("摩托车自定义界面");
		if (roleCameraConfig.HasValue)
		{
			AActor actorWithTag = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("RoleCase").Value, (ECollectActorType)1);
			if (actorWithTag != null)
			{
				FVectorDouble val = actorWithTag.D_K2_GetActorLocation();
				UiCameraInputBindingData data = new UiCameraInputBindingData
				{
					DragComponent = GetDraggable(13),
					CameraSettingConfig = roleCameraConfig.Value,
					SourceLocation = FVectorDouble.op_Implicit(ref val)
				};
				CameraInputBinding.Configure(data);
			}
		}
	}

	private void OnTogEyeClick(EToggleState toggleState)
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		IsObserving = !IsObserving;
		bool state = IsObserving;
		if (!state)
		{
			GetItem(12).SetUIActive(!state);
			UiViewSequence.StopSequenceByKey("UiIn");
			UiViewSequence.PlaySequencePurely("UiIn");
		}
		else
		{
			UiViewSequence.AddSequenceFinishEvent("UiOut", (string _) =>
			{
				GetItem(12).SetUIActive(!state);
			});
			UiViewSequence.StopSequenceByKey("UiOut");
			UiViewSequence.PlaySequencePurely("UiOut");
		}
		((ULGUIBehaviour)GetExtendToggle(15)).RootUIComp.Get().SetUIActive(!state);
		MotorDevelopRootData p = new MotorDevelopRootData
		{
			IsObserving = IsObserving
		};
		EventSystem.Instance.Emit(EEventName.MotorDevelopRootUpdate, p);
		((ULGUIBehaviour)GetDraggable(13)).RootUIComp.Get().SetUIActive(IsObserving);
		if (IsObserving)
		{
			CameraInputBinding.Bind();
		}
		else
		{
			CameraInputBinding.Unbind();
		}
		string handleName = ConfigCommonParamById.GetStringConfig(IsObserving ? "MotorDiyMainCameraIdIn" : "MotorDiyMainCameraIdOut") ?? "";
		UiCameraModel.Instance.PushCameraHandleByHandleName(handleName, blend: true, playSequence: true, "1001");
	}

	private void OnBtnSkinClick()
	{
		UiManager.Instance.OpenView(EUiViewName.MotorcycleDiySkinView);
	}

	private void OnBtnImportPresetClick()
	{
		UiManager.Instance.OpenView(EUiViewName.MotorcycleDiyImportPresetView);
	}

	private void OnToggleSceneClick(EToggleState toggleState)
	{
		UiManager.Instance.OpenView(EUiViewName.MotorcycleScenePopupView);
	}
}
