using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Data.Camera.PhotoCamera;
using CSharpScript.Core.Common;
using CSharpScript.Game;
using CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

public class PhotoRightPanel : UiPanelBase
{
	private enum EComponents
	{
		SliderFov,
		TextFovValue,
		BtnAdd,
		BtnReduce,
		ToggleChangeDroneMode,
		ToggleStopAnim,
		BtnReset,
		BtnVisible,
		BtnClose,
		BtnPhotograph,
		ToggleStand,
		ToggleSelfie,
		ToggleHandheld,
		ItemFovSliderPanel,
		ItemBottomTogglePanel
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCapturePhotoAsync_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoRightPanel _003C_003E4__this;

		private UTexture2D _003Ctexture_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<UTexture2D> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoRightPanel photoRightPanel = _003C_003E4__this;
			try
			{
				if ((uint)num > 1u)
				{
					_003Ctexture_003E5__2 = null;
				}
				try
				{
					Awaiter<UTexture2D> val;
					Awaiter val3;
					if (num != 0)
					{
						if (num == 1)
						{
							val = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0130;
						}
						if (GlobalData.World != null && Info.Instance.IsIosPlatform())
						{
							photoRightPanel.ApplyCommandSwitcher("r.MetalFxUpscale", 0);
						}
						EventSystem.Instance.Emit(EEventName.OnPhotographViewCaptureMode, p1: true, p2: false);
						EventSystem.Instance.Emit(EEventName.OnPreparePhotoScreenShot, p1: false);
						UniTask val2 = GameUtils.WaitFrame();
						val3 = val2.GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCapturePhotoAsync_003Ed__29>(ref val3, ref this);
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
					val = ScreenShotManager.TakeFullScreenShotToTextureAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UTexture2D>, _003CCapturePhotoAsync_003Ed__29>(ref val, ref this);
						return;
					}
					goto IL_0130;
					IL_0130:
					UTexture2D result = val.GetResult();
					_003Ctexture_003E5__2 = result;
				}
				catch (Exception ex)
				{
					Log.Instance.ErrorWithStack((ELogModule)227, (ELogAuthor)72, "拍照预览截图异常", ex, new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
				}
				finally
				{
					if (num < 0)
					{
						photoRightPanel.RestoreCommandSwitcher("r.MetalFxUpscale");
						EventSystem.Instance.Emit(EEventName.OnPhotographViewCaptureMode, p1: false, p2: false);
						EventSystem.Instance.Emit(EEventName.OnPreparePhotoScreenShot, p1: true);
						photoRightPanel.IsCapturing = false;
					}
				}
				Net.Instance.Send((EPushMessageId)27304, (IMessage)(object)PhotographPush.Create());
				photoRightPanel.ReportTakePhoto();
				UiManager.Instance.OpenView(EUiViewName.PhotoSaveView, new PhotoSaveViewParam
				{
					ScreenShot = false,
					PrepareFullScreenShot = true,
					IsHiddenBattleView = false,
					HandBookPhotoData = null,
					GachaData = null,
					FragmentMemory = null,
					RoleSkinData = null,
					CaptureFullScene = true,
					ExternalTexture = _003Ctexture_003E5__2,
					ShareId = 1
				}, (bool _1, int _2) =>
				{
					EventSystem.Instance.Emit(EEventName.OnScreenShotDone);
				});
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ctexture_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ctexture_003E5__2 = null;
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
	private struct _003CSwitchModeAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoRightPanel _003C_003E4__this;

		public PhotoCameraType target;

		private PhotoCamera _003CphotoCamera_003E5__2;

		private PhotoCameraType _003CprevMode_003E5__3;

		private UniTask _003CanimTask_003E5__4;

		private bool _003CenterSuccess_003E5__5;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0242: Unknown result type (might be due to invalid IL or missing references)
			//IL_0247: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0332: Unknown result type (might be due to invalid IL or missing references)
			//IL_0337: Unknown result type (might be due to invalid IL or missing references)
			//IL_033f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_035b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0302: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			//IL_0209: Unknown result type (might be due to invalid IL or missing references)
			//IL_020d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0212: Unknown result type (might be due to invalid IL or missing references)
			//IL_0317: Unknown result type (might be due to invalid IL or missing references)
			//IL_0319: Unknown result type (might be due to invalid IL or missing references)
			//IL_0278: Unknown result type (might be due to invalid IL or missing references)
			//IL_027d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0281: Unknown result type (might be due to invalid IL or missing references)
			//IL_0286: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0227: Unknown result type (might be due to invalid IL or missing references)
			//IL_0229: Unknown result type (might be due to invalid IL or missing references)
			//IL_029b: Unknown result type (might be due to invalid IL or missing references)
			//IL_029d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoRightPanel photoRightPanel = _003C_003E4__this;
			try
			{
				if ((uint)num <= 4u)
				{
					goto IL_009e;
				}
				if (!photoRightPanel.ViewModel.IsSwitchingMode)
				{
					_003CphotoCamera_003E5__2 = photoRightPanel.GetPhotoCamera();
					if (_003CphotoCamera_003E5__2 != null)
					{
						_003CprevMode_003E5__3 = photoRightPanel.ViewModel.CurrentMode;
						if (!PhotoModeCollisionHelper.IsModeCollisionBlocked(target, out string tips))
						{
							photoRightPanel.ViewModel.SetSwitchingMode(switching: true);
							photoRightPanel.SetSwitchingModeInteractive(interactive: false);
							goto IL_009e;
						}
						ScrollingTipsController.Instance.ShowTipsByTextId(tips ?? "");
						photoRightPanel.SyncModeToggles(_003CprevMode_003E5__3);
					}
				}
				goto end_IL_000e;
				IL_009e:
				try
				{
					Awaiter val;
					Awaiter<bool> val2;
					UniTask val3;
					bool result;
					switch (num)
					{
					default:
						UiLayer.Instance.SetShowMaskLayer("PhotoCameraModeSwitch", show: true);
						photoRightPanel.SyncModeToggles(target);
						_003CanimTask_003E5__4 = photoRightPanel.ViewModel.PlaySwitchModeAnimAsync(target);
						val2 = ((target == PhotoCameraType.Selfie) ? PhotoSelfieTeamHelper.EnterSelfPortrait() : UniTask.FromResult<bool>(true)).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSwitchModeAsync_003Ed__19>(ref val2, ref this);
							return;
						}
						goto IL_0155;
					case 0:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0155;
					case 1:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01bd;
					case 2:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_025e;
					case 3:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02d2;
					case 4:
						{
							val = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_01bd:
						val.GetResult();
						if (photoRightPanel.GetPhotoCamera() != null)
						{
							if (_003CenterSuccess_003E5__5)
							{
								string templateDaPath = photoRightPanel.ApplyModeSwitch(_003CphotoCamera_003E5__2, _003CprevMode_003E5__3, target);
								val2 = _003CphotoCamera_003E5__2.SwitchMode(target, templateDaPath).GetAwaiter();
								if (!val2.IsCompleted)
								{
									num = (_003C_003E1__state = 2);
									_003C_003Eu__1 = val2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSwitchModeAsync_003Ed__19>(ref val2, ref this);
									return;
								}
								goto IL_025e;
							}
							photoRightPanel.SyncModeToggles(_003CprevMode_003E5__3);
							goto IL_02e8;
						}
						goto end_IL_009e;
						IL_025e:
						val2.GetResult();
						if (_003CprevMode_003E5__3 == PhotoCameraType.Selfie && target != PhotoCameraType.Selfie)
						{
							val2 = PhotoSelfieTeamHelper.ExitSelfPortrait().GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 3);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSwitchModeAsync_003Ed__19>(ref val2, ref this);
								return;
							}
							goto IL_02d2;
						}
						goto IL_02e8;
						IL_02e8:
						val3 = photoRightPanel.ViewModel.WaitSwitchModeAnimEndAsync(target);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 4);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSwitchModeAsync_003Ed__19>(ref val, ref this);
							return;
						}
						break;
						IL_02d2:
						val2.GetResult();
						goto IL_02e8;
						IL_0155:
						result = val2.GetResult();
						_003CenterSuccess_003E5__5 = result;
						val = _003CanimTask_003E5__4.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSwitchModeAsync_003Ed__19>(ref val, ref this);
							return;
						}
						goto IL_01bd;
					}
					val.GetResult();
					_003CanimTask_003E5__4 = default;
					end_IL_009e:;
				}
				finally
				{
					if (num < 0)
					{
						UiLayer.Instance.SetShowMaskLayer("PhotoCameraModeSwitch", show: false);
						photoRightPanel.ViewModel.SetSwitchingMode(switching: false);
						photoRightPanel.SetSwitchingModeInteractive(interactive: true);
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CphotoCamera_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CphotoCamera_003E5__2 = null;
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

	private PhotoMainViewModel ViewModel;

	private bool IsCapturing;

	private const float FOV_AXIS_VALUE = 0.1f;

	private const float FOV_SYNC_TOLERANCE = 0.01f;

	private const string MODE_SWITCH_MASK_TAG = "PhotoCameraModeSwitch";

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISliderComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIExtendToggle)),
			(5, typeof(UUIExtendToggle)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIExtendToggle)),
			(11, typeof(UUIExtendToggle)),
			(12, typeof(UUIExtendToggle)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(4, new Action<EToggleState>(OnChangeDroneModeStateChanged)),
			(10, new Action<EToggleState>(OnStandStateChanged)),
			(11, new Action<EToggleState>(OnSelfieStateChanged)),
			(12, new Action<EToggleState>(OnHandheldStateChanged)),
			(8, new Action(OnCloseClick)),
			(9, new Action(OnPhotographClick)),
			(6, new Action(OnResetClick)),
			(7, new Action(OnVisibleClick))
		};
	}

	protected override void OnStart()
	{
		GetExtendToggle(10).bLockStateOnSelect = true;
		GetExtendToggle(11).bLockStateOnSelect = true;
		GetExtendToggle(12).bLockStateOnSelect = true;
		GetSlider(0).OnValueChangeCb.Bind((Action<float>)OnFovValueChanged);
		GetButton(2).OnPointDownCallBack.Bind((Action)(() =>
		{
			ViewModel.FovInputValue = 0.1f;
		}));
		GetButton(2).OnPointUpCallBack.Bind((Action)OnFovButtonReleased);
		GetButton(2).OnPointCancelCallBack.Bind((Action)OnFovButtonReleased);
		GetButton(3).OnPointDownCallBack.Bind((Action)(() =>
		{
			ViewModel.FovInputValue = -0.1f;
		}));
		GetButton(3).OnPointUpCallBack.Bind((Action)OnFovButtonReleased);
		GetButton(3).OnPointCancelCallBack.Bind((Action)OnFovButtonReleased);
		GetPhotoCamera()?.SetModeChangedCallback(OnModeChanged);
		SyncModeToggles(ViewModel.CurrentMode);
		InitFovSlider();
	}

	private void InitFovSlider()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		PhotoCamera photoCamera = GetPhotoCamera();
		BP_PhotoCameraConfig_C bP_PhotoCameraConfig_C = photoCamera?.CurrentConfig;
		if (bP_PhotoCameraConfig_C != null)
		{
			UUISliderComponent? slider = GetSlider(0);
			slider.SetMinValue(bP_PhotoCameraConfig_C.CommonConfig.FovRange.X, false, false);
			slider.SetMaxValue(bP_PhotoCameraConfig_C.CommonConfig.FovRange.Y, false, false);
			slider.SetValue(ReverseFov(photoCamera.VirtualCamera.Fov), false);
			RefreshFovText(photoCamera.VirtualCamera.Fov);
		}
	}

	private float ReverseFov(float value)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		BP_PhotoCameraConfig_C bP_PhotoCameraConfig_C = GetPhotoCamera()?.CurrentConfig;
		if (bP_PhotoCameraConfig_C == null)
		{
			return value;
		}
		return PhotoCameraUtil.ReverseFovByRange(value, bP_PhotoCameraConfig_C.CommonConfig.FovRange.X, bP_PhotoCameraConfig_C.CommonConfig.FovRange.Y);
	}

	private void RefreshFovText(float fov)
	{
		GetText(1).SetText(Math.Round(fov).ToString(), true);
	}

	protected override void OnBeforeDestroy()
	{
		UiLayer.Instance.SetShowMaskLayer("PhotoCameraModeSwitch", show: false);
		((FScriptDelegate)GetSlider(0).OnValueChangeCb).Unbind();
		((FScriptDelegate)GetButton(2).OnPointDownCallBack).Unbind();
		((FScriptDelegate)GetButton(2).OnPointUpCallBack).Unbind();
		((FScriptDelegate)GetButton(2).OnPointCancelCallBack).Unbind();
		((FScriptDelegate)GetButton(3).OnPointDownCallBack).Unbind();
		((FScriptDelegate)GetButton(3).OnPointUpCallBack).Unbind();
		((FScriptDelegate)GetButton(3).OnPointCancelCallBack).Unbind();
		GetPhotoCamera()?.SetModeChangedCallback(null);
		ViewModel.FovInputValue = 0f;
	}

	public void SetStickerEditing(bool editing)
	{
		UUIItem? item = GetItem(13);
		if (item != null)
		{
			item.SetUIActive(!editing);
		}
		UUIItem? item2 = GetItem(14);
		if (item2 != null)
		{
			item2.SetUIActive(!editing);
		}
	}

	public void ChangeFovByDelta(float delta)
	{
		UUISliderComponent? slider = GetSlider(0);
		slider.SetValue(slider.GetValue() + delta, true);
	}

	private void OnFovValueChanged(float value)
	{
		float fov = ReverseFov(value);
		PhotoCamera photoCamera = GetPhotoCamera();
		if (photoCamera != null)
		{
			photoCamera.VirtualCamera.Fov = fov;
		}
		RefreshFovText(fov);
	}

	private void OnFovButtonReleased()
	{
		ViewModel.FovInputValue = 0f;
		InputDistributeController.Instance.InputAxis("PhotoFov", 0f);
		RefreshFovText(GetPhotoCamera()?.VirtualCamera.Fov ?? 0f);
	}

	public void SyncFovFromCamera()
	{
		PhotoCamera photoCamera = GetPhotoCamera();
		if (photoCamera != null)
		{
			float fov = photoCamera.VirtualCamera.Fov;
			float num = ReverseFov(fov);
			UUISliderComponent slider = GetSlider(0);
			if (!(Math.Abs(slider.GetValue() - num) < 0.01f))
			{
				slider.SetValue(num, false);
				RefreshFovText(fov);
			}
		}
	}

	private void SwitchModeByToggle(EToggleState state, PhotoCameraType target)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state != 1)
		{
			if (!ViewModel.IsSwitchingMode)
			{
				SyncModeToggles(ViewModel.CurrentMode);
			}
		}
		else
		{
			SwitchMode(target);
		}
	}

	private void SwitchMode(PhotoCameraType target)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(SwitchModeAsync(target));
	}

	[AsyncStateMachine(typeof(_003CSwitchModeAsync_003Ed__19))]
	private UniTask SwitchModeAsync(PhotoCameraType target)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSwitchModeAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.target = target;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSwitchModeAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetSwitchingModeInteractive(bool interactive)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(10);
		if (extendToggle != null)
		{
			((UUISelectableComponent)extendToggle).SetSelfInteractive(interactive);
		}
		UUIExtendToggle? extendToggle2 = GetExtendToggle(11);
		if (extendToggle2 != null)
		{
			((UUISelectableComponent)extendToggle2).SetSelfInteractive(interactive);
		}
		UUIExtendToggle? extendToggle3 = GetExtendToggle(12);
		if (extendToggle3 != null)
		{
			((UUISelectableComponent)extendToggle3).SetSelfInteractive(interactive);
		}
		UUIExtendToggle? extendToggle4 = GetExtendToggle(4);
		if (extendToggle4 != null)
		{
			((UUISelectableComponent)extendToggle4).SetSelfInteractive(interactive);
		}
		UUIButtonComponent? button = GetButton(9);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(interactive);
		}
	}

	private string? ApplyModeSwitch(PhotoCamera photoCamera, PhotoCameraType prev, PhotoCameraType target)
	{
		SaveCurrentToSession(photoCamera);
		PhotoCameraSnapshot sessionSnapshot = PhotoSnapshotController.Instance.GetSessionSnapshot(PhotographConfig.Instance.GetPhotoModeIdByType(target));
		photoCamera.SetPendingLens(IsInheritModeByType(target) ? null : sessionSnapshot?.GetPendingLens());
		SyncModeToggles(target);
		PhotographController.Instance.ResetUnsupportedFunction(prev, target);
		PhotographController.Instance.ApplyModeSetupOptions(target, sessionSnapshot?.Options);
		sessionSnapshot?.Apply();
		ViewModel.SetMode(target);
		return sessionSnapshot?.Template?.TemplateDaPath;
	}

	private bool IsInheritModeByType(PhotoCameraType mode)
	{
		return mode == PhotoCameraType.Drone;
	}

	private void SaveCurrentToSession(PhotoCamera photoCamera)
	{
		PhotoCameraType? currentMode = photoCamera.CurrentMode;
		if (currentMode.HasValue && !photoCamera.IsInheritMode)
		{
			int photoModeIdByType = PhotographConfig.Instance.GetPhotoModeIdByType(currentMode.Value);
			PhotoSnapshotController.Instance.GetOrCreateSessionSnapshot(photoModeIdByType).Capture();
		}
	}

	private void OnModeChanged()
	{
		PhotoCameraType? photoCameraType = GetPhotoCamera()?.CurrentMode;
		if (photoCameraType.HasValue)
		{
			SyncModeToggles(photoCameraType.Value);
			ViewModel.SetMode(photoCameraType.Value);
			InitFovSlider();
		}
	}

	private void SyncModeToggles(PhotoCameraType mode)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		bool flag = mode == PhotoCameraType.Normal || mode == PhotoCameraType.Drone;
		UUIExtendToggle? extendToggle = GetExtendToggle(10);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(GetToggleState(flag), false, false, false);
		}
		UUIExtendToggle? extendToggle2 = GetExtendToggle(11);
		if (extendToggle2 != null)
		{
			extendToggle2.SetToggleState(GetToggleState(mode == PhotoCameraType.Selfie), false, false, false);
		}
		UUIExtendToggle? extendToggle3 = GetExtendToggle(12);
		if (extendToggle3 != null)
		{
			extendToggle3.SetToggleState(GetToggleState(mode == PhotoCameraType.FirstPerson), false, false, false);
		}
		UUIExtendToggle? extendToggle4 = GetExtendToggle(4);
		if (extendToggle4 != null)
		{
			extendToggle4.SetToggleState(GetToggleState(mode == PhotoCameraType.Drone), false, false, false);
		}
		if (extendToggle4 != null)
		{
			((ULGUIBehaviour)extendToggle4).RootUIComp.Get().SetUIActive(flag);
		}
		UUIExtendToggle? extendToggle5 = GetExtendToggle(5);
		if (extendToggle5 != null)
		{
			((ULGUIBehaviour)extendToggle5).RootUIComp.Get().SetUIActive(false);
		}
	}

	private EToggleState GetToggleState(bool isChecked)
	{
		if (isChecked)
		{
			return (EToggleState)1;
		}
		return (EToggleState)0;
	}

	private void OnCloseClick()
	{
		ViewModel.OnRequestClose?.Invoke();
	}

	private void OnPhotographClick()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (!IsCapturing && !ViewModel.IsSwitchingMode)
		{
			IsCapturing = true;
			UniTaskExtensions.Forget(CapturePhotoAsync());
		}
	}

	[AsyncStateMachine(typeof(_003CCapturePhotoAsync_003Ed__29))]
	private UniTask CapturePhotoAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCapturePhotoAsync_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCapturePhotoAsync_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ReportTakePhoto()
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		object obj;
		if (getCurrentEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CreatureDataComponent>() : null);
		}
		CreatureDataComponent creatureDataComponent = (CreatureDataComponent)obj;
		if (creatureDataComponent == null)
		{
			return;
		}
		Vector val = Global.BaseCharacter?.CharacterActorComponent?.ActorLocationProxy;
		if (val != null)
		{
			Nullable areaInfo = AreaModel.Instance.AreaInfo;
			PhotographTakePhotoLogData photographTakePhotoLogData = new PhotographTakePhotoLogData();
			int i_area_id;
			Area valueOrDefault;
			if (!areaInfo.HasValue)
			{
				i_area_id = 0;
			}
			else
			{
				valueOrDefault = areaInfo.GetValueOrDefault();
				i_area_id = valueOrDefault.AreaId;
			}
			photographTakePhotoLogData.i_area_id = i_area_id;
			int i_father_area_id;
			if (!areaInfo.HasValue)
			{
				i_father_area_id = 0;
			}
			else
			{
				valueOrDefault = areaInfo.GetValueOrDefault();
				i_father_area_id = valueOrDefault.Father;
			}
			photographTakePhotoLogData.i_father_area_id = i_father_area_id;
			photographTakePhotoLogData.f_pos_x = (float)val.X;
			photographTakePhotoLogData.f_pos_y = (float)val.Y;
			photographTakePhotoLogData.f_pos_z = (float)val.Z;
			photographTakePhotoLogData.i_role_id = creatureDataComponent.GetRoleId();
			photographTakePhotoLogData.i_mode = PhotographConfig.Instance.GetPhotoModeIdByType(ViewModel.CurrentMode);
			photographTakePhotoLogData.i_rotate = GetSetupOption(EPhotoSetupValueType.TiltAngle);
			photographTakePhotoLogData.i_zoom = GetSetupOption(EPhotoSetupValueType.DepthOfFieldEnable);
			photographTakePhotoLogData.f_radius = PhotographModel.Instance.GetPhotographOption(EPhotoSetupValueType.DepthOfFieldRadius).GetValueOrDefault();
			photographTakePhotoLogData.f_focus_distance = PhotographModel.Instance.GetPhotographOption(EPhotoSetupValueType.DepthOfFieldDistance).GetValueOrDefault();
			photographTakePhotoLogData.i_line = GetSetupOption(EPhotoSetupValueType.AuxiliaryLine);
			photographTakePhotoLogData.i_hide = ((GetSetupOption(EPhotoSetupValueType.MeshVisible) <= 0) ? 1 : 0);
			photographTakePhotoLogData.i_face = GetSetupOption(EPhotoSetupValueType.PlayerLookAtCamera);
			photographTakePhotoLogData.i_camera = ViewModel.CurrentTemplateId;
			photographTakePhotoLogData.i_action = GetActionId();
			photographTakePhotoLogData.i_expression = ViewModel.CurrentExpressionId;
			photographTakePhotoLogData.i_filter = MenuModel.Instance.FilterSettingIdCache;
			photographTakePhotoLogData.i_filter_intensity = GetFilterIntensity(photographTakePhotoLogData.i_filter);
			photographTakePhotoLogData.i_light = ViewModel.CurrentLightId;
			photographTakePhotoLogData.i_light_direction = ViewModel.CurrentLightDirection;
			photographTakePhotoLogData.s_time = GetGameHourText();
			photographTakePhotoLogData.i_weather = ViewModel.CurrentWeatherId;
			photographTakePhotoLogData.i_wind = ViewModel.CurrentWindId;
			photographTakePhotoLogData.i_wind_intensity = ViewModel.CurrentWindStrength;
			photographTakePhotoLogData.i_vibe = ViewModel.CurrentAtmosphereId;
			photographTakePhotoLogData.i_frame = ViewModel.CurrentFrameId;
			photographTakePhotoLogData.i_watermark = ViewModel.CurrentStickerId;
			LogReportController.Instance.LogReport(photographTakePhotoLogData);
		}
	}

	private int GetActionId()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Nullable photoModeConfigByType = PhotographConfig.Instance.GetPhotoModeConfigByType((int)ViewModel.CurrentMode);
		if (!photoModeConfigByType.HasValue)
		{
			return 0;
		}
		PhotoMode value = photoModeConfigByType.Value;
		if (value.MotionSelectMode != 2)
		{
			return PhotographModel.Instance.MontageId;
		}
		return ViewModel.CurrentSelfieMotionId;
	}

	private int GetSetupOption(EPhotoSetupValueType valueType)
	{
		return (int)PhotographModel.Instance.GetPhotographOption(valueType).GetValueOrDefault();
	}

	private int GetFilterIntensity(int filterId)
	{
		if (!MenuModel.Instance.FilterSettingValuesCache.TryGetValue(filterId, out float[] value) || value == null || value.Length <= 2)
		{
			return 0;
		}
		return (int)Math.Round(value[2] * 100f);
	}

	private string GetGameHourText()
	{
		int value = (int)Math.Floor(TodDayTime.ConvertToHour(TimeOfDayModel.Instance.GameTime.Second));
		return $"{value:D2}:00";
	}

	private void OnResetClick()
	{
		GetPhotoCamera()?.ResetToModeDefault();
		PhotographController.Instance.ResetDepthOfFieldToDefault();
		InitFovSlider();
		ViewModel.OnCameraReset?.Invoke();
	}

	private void OnVisibleClick()
	{
		ViewModel.OnRequestHideUi?.Invoke();
	}

	public void SetViewModel(PhotoMainViewModel viewModel)
	{
		ViewModel = viewModel;
	}

	private PhotoCamera? GetPhotoCamera()
	{
		return PhotographController.Instance.GetPhotoCamera();
	}

	private void OnStandStateChanged(EToggleState state)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		SwitchModeByToggle(state, PhotoCameraType.Normal);
	}

	private void OnSelfieStateChanged(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state == 1 && !FunctionModel.Instance.IsOpen(EFunctionType.PhotoSelfie))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("ConditionGroup_13000273_Description");
			SyncModeToggles(ViewModel.CurrentMode);
		}
		else
		{
			SwitchModeByToggle(state, PhotoCameraType.Selfie);
		}
	}

	private void OnHandheldStateChanged(EToggleState state)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		SwitchModeByToggle(state, PhotoCameraType.FirstPerson);
	}

	private void OnChangeDroneModeStateChanged(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		PhotoCameraType target = (((int)state == 1) ? PhotoCameraType.Drone : PhotoCameraType.Normal);
		SwitchMode(target);
	}
}
