using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Data.Camera.PhotoCamera;
using AkiClient.Game.Aki.Data.Camera.PhotoCamera.Struct;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

public class PhotoCamera : ISpecialGameplayCamera, IPhotoCameraHost
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CApplyTemplate_003Ed__88 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PhotoCamera _003C_003E4__this;

		public string daPath;

		private Awaiter<BP_PhotoCameraConfig_C?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoCamera photoCamera = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<BP_PhotoCameraConfig_C> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c4;
				}
				if (!photoCamera.IsDestroyed && !photoCamera.IsModeLoading && !photoCamera.IsBlending && !string.IsNullOrEmpty(daPath) && photoCamera.CurrentConfigInternal != null)
				{
					int value = ++photoCamera.ConfigLoadRequestId;
					val = photoCamera.OverrideSpecifiedConfigFromTemplate(daPath, value).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BP_PhotoCameraConfig_C>, _003CApplyTemplate_003Ed__88>(ref val, ref this);
						return;
					}
					goto IL_00c4;
				}
				result = false;
				goto end_IL_000e;
				IL_00c4:
				BP_PhotoCameraConfig_C result2 = val.GetResult();
				if (result2 == null)
				{
					result = false;
				}
				else
				{
					photoCamera.GetComponent<PhotoCameraLogicComponent>(EPhotoCameraComponent.Logic)?.RefreshFromTemplate();
					SPhotoCameraCommonConfig commonConfig = result2.CommonConfig;
					photoCamera.OnTemplateDepthOfFieldChanged?.Invoke(commonConfig.InitFocusDistance, commonConfig.InitAperture);
					photoCamera.ModeChangedCallback?.Invoke();
					result = true;
				}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadConfig_003Ed__75 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<BP_PhotoCameraConfig_C> _003C_003Et__builder;

		public PhotoCameraType mode;

		public PhotoCamera _003C_003E4__this;

		private Awaiter<BP_PhotoCameraConfig_C?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoCamera photoCamera = _003C_003E4__this;
			BP_PhotoCameraConfig_C result;
			try
			{
				Awaiter<BP_PhotoCameraConfig_C> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cd;
				}
				string text = (PhotoCameraDefine.PhotoModeConfigPathMap.TryGetValue(mode, out string value) ? value : null);
				if (!string.IsNullOrEmpty(text))
				{
					val = photoCamera.LoadConfigByPath(text).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BP_PhotoCameraConfig_C>, _003CLoadConfig_003Ed__75>(ref val, ref this);
						return;
					}
					goto IL_00cd;
				}
				Log.Instance.Error((ELogModule)228, (ELogAuthor)59, "Invalid PhotoCamera mode", new ReadOnlySpan<(string, object)>(("mode", (object)mode.ToString())));
				result = null;
				goto end_IL_000e;
				IL_00cd:
				result = val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadConfigByPath_003Ed__76 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<BP_PhotoCameraConfig_C> _003C_003Et__builder;

		public string path;

		private Awaiter<BP_PhotoCameraConfig_C?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BP_PhotoCameraConfig_C result;
			try
			{
				Awaiter<BP_PhotoCameraConfig_C> val;
				if (num != 0)
				{
					string path = this.path;
					CustomPromise<BP_PhotoCameraConfig_C?> promise = new CustomPromise<BP_PhotoCameraConfig_C>();
					ResourceSystem.Instance.LoadTypeAsync(EBpTypeNameExtensions.ToEnumString((EBpTypeName)12), (Action)(() =>
					{
						ResourceSystem.Instance.LoadAsync<BP_PhotoCameraConfig_C>(path, (Action<BP_PhotoCameraConfig_C, string>)((BP_PhotoCameraConfig_C? asset, string _) =>
						{
							if (asset == null)
							{
								Log.Instance.Error((ELogModule)228, (ELogAuthor)59, "Load PhotoCamera DA failed", new ReadOnlySpan<(string, object)>(("path", (object)path)));
							}
							promise.SetResult(asset);
						}), 100, "js_undefined");
					}), "js_undefined");
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BP_PhotoCameraConfig_C>, _003CLoadConfigByPath_003Ed__76>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COverrideSpecifiedConfigFromTemplate_003Ed__89 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<BP_PhotoCameraConfig_C> _003C_003Et__builder;

		public PhotoCamera _003C_003E4__this;

		public string daPath;

		public int? requestId;

		private Awaiter<BP_PhotoCameraConfig_C?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoCamera photoCamera = _003C_003E4__this;
			BP_PhotoCameraConfig_C result2;
			try
			{
				Awaiter<BP_PhotoCameraConfig_C> val;
				if (num != 0)
				{
					val = photoCamera.LoadConfigByPath(daPath).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BP_PhotoCameraConfig_C>, _003COverrideSpecifiedConfigFromTemplate_003Ed__89>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				BP_PhotoCameraConfig_C result = val.GetResult();
				if (requestId.HasValue && requestId != photoCamera.ConfigLoadRequestId)
				{
					result2 = null;
				}
				else if (photoCamera.IsDestroyed || result == null || photoCamera.CurrentConfigInternal == null)
				{
					result2 = null;
				}
				else
				{
					SPhotoCameraCommonConfig commonConfig = photoCamera.CurrentConfigInternal.CommonConfig;
					SPhotoCameraCommonConfig commonConfig2 = result.CommonConfig;
					commonConfig.CenterLocationSocketName = commonConfig2.CenterLocationSocketName;
					commonConfig.InitCenterOffset = commonConfig2.InitCenterOffset;
					commonConfig.InitPosition = commonConfig2.InitPosition;
					commonConfig.InitRotation = commonConfig2.InitRotation;
					commonConfig.InitFov = commonConfig2.InitFov;
					commonConfig.InitFocusDistance = commonConfig2.InitFocusDistance;
					commonConfig.InitAperture = commonConfig2.InitAperture;
					photoCamera.ApplyBodyTypeDelta(photoCamera.CurrentConfigInternal, result);
					result2 = result;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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
	private struct _003CSwitchMode_003Ed__96 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PhotoCamera _003C_003E4__this;

		public PhotoCameraType target;

		public string templateDaPath;

		private PhotoCameraType? _003Cprev_003E5__2;

		private Awaiter<BP_PhotoCameraConfig_C?> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_032c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0331: Unknown result type (might be due to invalid IL or missing references)
			//IL_0339: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_021b: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			//IL_0311: Unknown result type (might be due to invalid IL or missing references)
			//IL_0313: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_023b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoCamera photoCamera = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<BP_PhotoCameraConfig_C> val2;
				Awaiter val;
				BP_PhotoCameraConfig_C result2;
				UniTask val3;
				PhotoCameraBlendComponent photoCameraBlendComponent;
				switch (num)
				{
				default:
					if (photoCamera.IsDestroyed || photoCamera.IsModeLoading || photoCamera.IsBlending)
					{
						photoCamera.PendingLensInternal = null;
						result = false;
					}
					else
					{
						if (photoCamera.CurrentModeInternal != target || photoCamera.CurrentConfigInternal == null)
						{
							photoCamera.IsModeLoading = true;
							photoCamera.ConfigLoadRequestId++;
							val2 = photoCamera.LoadConfig(target).GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BP_PhotoCameraConfig_C>, _003CSwitchMode_003Ed__96>(ref val2, ref this);
								return;
							}
							goto IL_00fb;
						}
						photoCamera.PendingLensInternal = null;
						result = true;
					}
					goto end_IL_000e;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00fb;
				case 1:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01db;
				case 2:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0270;
				case 3:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0348;
					}
					IL_00fb:
					result2 = val2.GetResult();
					if (!photoCamera.IsDestroyed && result2 != null)
					{
						_003Cprev_003E5__2 = photoCamera.CurrentModeInternal;
						photoCamera.CurrentModeInternal = target;
						photoCamera.SourceConfigInternal = result2;
						photoCamera.CurrentConfigInternal = CloneConfig(result2);
						photoCamera.ApplyBodyTypeDelta(photoCamera.CurrentConfigInternal, result2);
						if (!string.IsNullOrEmpty(templateDaPath))
						{
							val2 = photoCamera.OverrideSpecifiedConfigFromTemplate(templateDaPath).GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BP_PhotoCameraConfig_C>, _003CSwitchMode_003Ed__96>(ref val2, ref this);
								return;
							}
							goto IL_01db;
						}
						goto IL_0208;
					}
					photoCamera.IsModeLoading = false;
					photoCamera.PendingLensInternal = null;
					result = false;
					goto end_IL_000e;
					IL_0208:
					if (photoCamera.CurrentConfigInternal.NeedLeaveSitDownBeforeEnter)
					{
						val3 = photoCamera.WaitLeaveSitDown();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSwitchMode_003Ed__96>(ref val, ref this);
							return;
						}
						goto IL_0270;
					}
					goto IL_028d;
					IL_028d:
					photoCamera.IsModeLoading = false;
					photoCamera.CaptureInheritWorldLocation(photoCamera.CurrentConfigInternal, _003Cprev_003E5__2);
					photoCamera.DispatchModeChangeStart(_003Cprev_003E5__2, target);
					photoCamera.PendingLensInternal = null;
					if (!photoCamera.NeedBlend(_003Cprev_003E5__2, target))
					{
						break;
					}
					photoCameraBlendComponent = (PhotoCameraBlendComponent)photoCamera.Components[EPhotoCameraComponent.Blend];
					photoCamera.IsBlending = true;
					val3 = photoCameraBlendComponent.Blend();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSwitchMode_003Ed__96>(ref val, ref this);
						return;
					}
					goto IL_0348;
					IL_0270:
					val.GetResult();
					if (!photoCamera.IsDestroyed)
					{
						goto IL_028d;
					}
					photoCamera.PendingLensInternal = null;
					result = false;
					goto end_IL_000e;
					IL_01db:
					val2.GetResult();
					if (!photoCamera.IsDestroyed && photoCamera.CurrentConfigInternal != null)
					{
						goto IL_0208;
					}
					photoCamera.IsModeLoading = false;
					photoCamera.PendingLensInternal = null;
					result = false;
					goto end_IL_000e;
					IL_0348:
					val.GetResult();
					photoCamera.IsBlending = false;
					if (!photoCamera.IsDestroyed)
					{
						break;
					}
					result = true;
					goto end_IL_000e;
				}
				photoCamera.DispatchModeChangeFinish(_003Cprev_003E5__2, target);
				photoCamera.ApplyInputDistribute(target);
				photoCamera.ModeChangedCallback?.Invoke();
				result = true;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CWaitLeaveSitDown_003Ed__97 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoCamera _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Expected Obj, but got Unknown
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoCamera photoCamera = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011b;
				}
				Entity val2 = photoCamera.CharacterInternal?.GetEntityNoBlueprint();
				CharacterActionComponent characterActionComponent = ((val2 != null) ? val2.GetComponent<CharacterActionComponent>() : null);
				if (characterActionComponent != null && characterActionComponent.IsSitDown)
				{
					characterActionComponent.PreLeaveSitDownAction("PhotoCamera.WaitLeaveSitDown");
					BaseTagComponent baseTagComponent = ((val2 != null) ? val2.GetComponent<BaseTagComponent>() : null);
					if (baseTagComponent != null)
					{
						int value = GameplayTagDefine.EGameplayTagId["角色.BaseRole.状态通用标识.动作.坐下.结束"];
						CustomPromise promise = new CustomPromise();
						ITagTask task = null;
						task = baseTagComponent.ListenForTagAddOrRemove(value, (int _, bool tagExist) =>
						{
							if (!tagExist)
							{
								task?.EndTask();
								promise.SetResult();
							}
						});
						if (task != null)
						{
							UniTask promise2 = promise.Promise;
							val = promise2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitLeaveSitDown_003Ed__97>(ref val, ref this);
								return;
							}
							goto IL_011b;
						}
					}
				}
				goto end_IL_000e;
				IL_011b:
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

	private ACameraActor? CameraActorInternal;

	private CameraModelInstance? CameraModelInternal;

	private TsBaseCharacter? CharacterInternal;

	private PhotoCameraType? DefaultModeInternal;

	private PhotoCameraLensState? PendingLensInternal;

	private PhotoCameraEntryPose? InheritedEntryPoseInternal;

	private PhotoCameraType? InheritedFromModeInternal;

	private readonly Vector PendingInheritWorldLocationInternal = Vector.Create();

	private bool HasPendingInheritWorldLocation;

	private readonly Vector InheritOffsetTmp = Vector.Create();

	private readonly Quat InheritQuatTmp = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private PhotoCameraType? CurrentModeInternal;

	private EPhotoCameraBodyType AppliedBodyType;

	private BP_PhotoCameraConfig_C? SourceConfigInternal;

	private BP_PhotoCameraConfig_C? CurrentConfigInternal;

	private bool IsModeLoading;

	private bool IsDestroyed;

	private bool IsBlending;

	private int ConfigLoadRequestId;

	private int NearClipId;

	private Action? ModeChangedCallback;

	private bool IsCameraDirectionApplied;

	private ECharDirectionState PrevDirectionState = ECharDirectionState.FaceDirection;

	public Action<float>? OnTiltRollChanged;

	public Action<float, float>? OnTemplateDepthOfFieldChanged;

	private readonly Dictionary<EPhotoCameraComponent, PhotoCameraComponentBase> Components = new Dictionary<EPhotoCameraComponent, PhotoCameraComponentBase>();

	private readonly EPhotoCameraComponent[] TickOrder = new EPhotoCameraComponent[7]
	{
		EPhotoCameraComponent.Input,
		EPhotoCameraComponent.Logic,
		EPhotoCameraComponent.Selfie,
		EPhotoCameraComponent.Collision,
		EPhotoCameraComponent.Character,
		EPhotoCameraComponent.Display,
		EPhotoCameraComponent.Debug
	};

	private readonly EPhotoCameraComponent[] BlendTickOrder = new EPhotoCameraComponent[4]
	{
		EPhotoCameraComponent.Blend,
		EPhotoCameraComponent.Collision,
		EPhotoCameraComponent.Display,
		EPhotoCameraComponent.Debug
	};

	public bool IsDebugEnable { get; private set; }

	public VirtualPhotoCamera VirtualCamera { get; } = new VirtualPhotoCamera();

	public ACameraActor? CameraActor => CameraActorInternal;

	public CameraModelInstance? CameraModel => CameraModelInternal;

	public TsBaseCharacter? Character => CharacterInternal;

	public PhotoCameraType? DefaultMode => DefaultModeInternal;

	public PhotoCameraType? CurrentMode => CurrentModeInternal;

	public BP_PhotoCameraConfig_C? CurrentConfig => CurrentConfigInternal;

	public PhotoCameraLensState? PendingLens => PendingLensInternal;

	public PhotoCameraEntryPose? InheritedEntryPose => InheritedEntryPoseInternal;

	public bool IsInheritMode => CurrentConfigInternal?.CommonConfig.IsInheritPrevModeCamera ?? false;

	public PhotoCameraType? InheritedFromMode => InheritedFromModeInternal;

	public Vector? PendingInheritWorldLocation
	{
		get
		{
			if (!HasPendingInheritWorldLocation)
			{
				return null;
			}
			return PendingInheritWorldLocationInternal;
		}
	}

	public void SetInheritedEntryPose(PhotoCameraEntryPose pose)
	{
		InheritedEntryPoseInternal = pose;
		HasPendingInheritWorldLocation = false;
	}

	public void SetCharacter(TsBaseCharacter? character)
	{
		CharacterInternal = character;
	}

	public void ChangeCharacter(TsBaseCharacter? character)
	{
		if (!IsDestroyed && CharacterInternal != character)
		{
			SetCharacterPhotoCameraInput(active: false);
			SetCharacterInvertMoveForward(invert: false);
			SetCharacterInvertMoveRight(invert: false);
			SetCharacterCameraDirection(active: false);
			CharacterInternal = character;
			SetCharacterPhotoCameraInput(active: true);
			if (CurrentModeInternal.HasValue)
			{
				ApplyInputDistribute(CurrentModeInternal.Value);
			}
			DispatchCharacterChanged(character);
			RebuildConfigForCurrentBodyType();
		}
	}

	private void DispatchCharacterChanged(TsBaseCharacter? character)
	{
		EPhotoCameraComponent[] tickOrder = TickOrder;
		foreach (EPhotoCameraComponent key in tickOrder)
		{
			if (Components.TryGetValue(key, out PhotoCameraComponentBase value))
			{
				value.CharacterChanged(character);
			}
		}
	}

	public void SetPendingLens(PhotoCameraLensState? lens)
	{
		PendingLensInternal = lens;
	}

	public void SetDefaultMode(PhotoCameraType mode)
	{
		DefaultModeInternal = mode;
	}

	public T? GetComponent<T>(EPhotoCameraComponent id) where T : PhotoCameraComponentBase
	{
		if (!Components.TryGetValue(id, out PhotoCameraComponentBase value))
		{
			return null;
		}
		return value as T;
	}

	public bool ToggleDebug()
	{
		IsDebugEnable = !IsDebugEnable;
		return IsDebugEnable;
	}

	public void OnInit(ACameraActor camera, CameraModelInstance cameraModel)
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		CameraActorInternal = camera;
		CameraModelInternal = cameraModel;
		RegisterComponent(new PhotoCameraLogicComponent());
		RegisterComponent(new PhotoCameraInputComponent());
		RegisterComponent(new PhotoCameraCollisionComponent());
		RegisterComponent(new PhotoCameraCharacterComponent());
		RegisterComponent(new PhotoCameraDisplayComponent());
		RegisterComponent(new PhotoCameraBlendComponent());
		RegisterComponent(new PhotoCameraDebugComponent());
		RegisterComponent(new PhotoCameraSelfieComponent());
		RegisterComponent(new PhotoCameraEffectComponent());
		foreach (PhotoCameraComponentBase value in Components.Values)
		{
			value.Activate();
		}
		SetCharacterPhotoCameraInput(active: true);
		EnableNearClip();
		if (DefaultModeInternal.HasValue)
		{
			UniTaskExtensions.Forget<bool>(SwitchMode(DefaultModeInternal.Value));
		}
	}

	public void Update(float deltaTime)
	{
		EPhotoCameraComponent[] array = (IsBlending ? BlendTickOrder : TickOrder);
		foreach (EPhotoCameraComponent key in array)
		{
			if (Components.TryGetValue(key, out PhotoCameraComponentBase value))
			{
				value.Tick(deltaTime);
			}
		}
		if (Components.TryGetValue(EPhotoCameraComponent.Effect, out PhotoCameraComponentBase value2))
		{
			value2.Tick(deltaTime);
		}
	}

	public void OnDestroy()
	{
		IsDestroyed = true;
		IsBlending = false;
		DisableNearClip();
		SetCharacterPhotoCameraInput(active: false);
		SetCharacterInvertMoveForward(invert: false);
		SetCharacterInvertMoveRight(invert: false);
		SetCharacterCameraDirection(active: false);
		for (int num = TickOrder.Length - 1; num >= 0; num--)
		{
			if (Components.TryGetValue(TickOrder[num], out PhotoCameraComponentBase value))
			{
				value.Destroy();
			}
		}
		if (Components.TryGetValue(EPhotoCameraComponent.Blend, out PhotoCameraComponentBase value2))
		{
			value2.Destroy();
		}
		if (Components.TryGetValue(EPhotoCameraComponent.Effect, out PhotoCameraComponentBase value3))
		{
			value3.Destroy();
		}
		Components.Clear();
		CameraActorInternal = null;
		CameraModelInternal = null;
		CharacterInternal = null;
		DefaultModeInternal = null;
		PendingLensInternal = null;
		InheritedEntryPoseInternal = null;
		HasPendingInheritWorldLocation = false;
		CurrentModeInternal = null;
		AppliedBodyType = EPhotoCameraBodyType.None;
		SourceConfigInternal = null;
		CurrentConfigInternal = null;
		IsModeLoading = false;
		ModeChangedCallback = null;
		ConfigLoadRequestId = 0;
		OnTiltRollChanged = null;
		OnTemplateDepthOfFieldChanged = null;
		IsDebugEnable = false;
	}

	private void RegisterComponent(PhotoCameraComponentBase component)
	{
		EPhotoCameraComponent id = PhotoCameraComponentBase.GetId(component.GetType());
		Components[id] = component;
		component.Init(this);
	}

	private void EnableNearClip()
	{
		DisableNearClip();
		NearClipId = CameraNearClipController.Instance.EnableAbsoluteNearClip(250, ConfigCommonParamById.GetFloatConfig("PhotoCameraNearClipPlane") ?? 2f);
	}

	private void DisableNearClip()
	{
		if (NearClipId > 0)
		{
			CameraNearClipController.Instance.DisableCameraNearClip(NearClipId);
			NearClipId = 0;
		}
	}

	private void SetCharacterPhotoCameraInput(bool active)
	{
		TsBaseCharacter? characterInternal = CharacterInternal;
		if (characterInternal != null)
		{
			Entity? entityNoBlueprint = characterInternal.GetEntityNoBlueprint();
			if (entityNoBlueprint != null)
			{
				entityNoBlueprint.GetComponent<CharacterInputComponent>()?.SetUseActorRelativeMoveInput(active);
			}
		}
	}

	private void SetCharacterInvertMoveForward(bool invert)
	{
		TsBaseCharacter? characterInternal = CharacterInternal;
		if (characterInternal != null)
		{
			Entity? entityNoBlueprint = characterInternal.GetEntityNoBlueprint();
			if (entityNoBlueprint != null)
			{
				entityNoBlueprint.GetComponent<CharacterInputComponent>()?.SetInvertMoveForward(invert);
			}
		}
	}

	private void SetCharacterInvertMoveRight(bool invert)
	{
		TsBaseCharacter? characterInternal = CharacterInternal;
		if (characterInternal != null)
		{
			Entity? entityNoBlueprint = characterInternal.GetEntityNoBlueprint();
			if (entityNoBlueprint != null)
			{
				entityNoBlueprint.GetComponent<CharacterInputComponent>()?.SetInvertMoveRight(invert);
			}
		}
	}

	private void SetCharacterCameraDirection(bool active)
	{
		TsBaseCharacter? characterInternal = CharacterInternal;
		object obj;
		if (characterInternal == null)
		{
			obj = null;
		}
		else
		{
			Entity? entityNoBlueprint = characterInternal.GetEntityNoBlueprint();
			obj = ((entityNoBlueprint != null) ? entityNoBlueprint.GetComponent<CharacterUnifiedStateComponent>() : null);
		}
		CharacterUnifiedStateComponent characterUnifiedStateComponent = (CharacterUnifiedStateComponent)obj;
		if (characterUnifiedStateComponent == null)
		{
			IsCameraDirectionApplied = false;
		}
		else if (active)
		{
			if (!IsCameraDirectionApplied && characterUnifiedStateComponent.DirectionState != ECharDirectionState.CameraDirection)
			{
				PrevDirectionState = characterUnifiedStateComponent.DirectionState;
				characterUnifiedStateComponent.SetDirectionState(ECharDirectionState.CameraDirection);
				IsCameraDirectionApplied = true;
			}
		}
		else if (IsCameraDirectionApplied)
		{
			IsCameraDirectionApplied = false;
			if (characterUnifiedStateComponent.DirectionState == ECharDirectionState.CameraDirection)
			{
				characterUnifiedStateComponent.SetDirectionState(PrevDirectionState);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CLoadConfig_003Ed__75))]
	private UniTask<BP_PhotoCameraConfig_C?> LoadConfig(PhotoCameraType mode)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadConfig_003Ed__75 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<BP_PhotoCameraConfig_C>.Create();
		obj._003C_003E4__this = this;
		obj.mode = mode;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadConfig_003Ed__75>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadConfigByPath_003Ed__76))]
	private UniTask<BP_PhotoCameraConfig_C?> LoadConfigByPath(string path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadConfigByPath_003Ed__76 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<BP_PhotoCameraConfig_C>.Create();
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadConfigByPath_003Ed__76>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static BP_PhotoCameraConfig_C CloneConfig(BP_PhotoCameraConfig_C source)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		BP_PhotoCameraConfig_C bP_PhotoCameraConfig_C = UE.NewObject<BP_PhotoCameraConfig_C>((UnrealUObject)(object)GlobalData.World, (string)null, (EObjectFlags)0);
		bP_PhotoCameraConfig_C.Type = source.Type;
		bP_PhotoCameraConfig_C.CommonConfig = source.CommonConfig;
		bP_PhotoCameraConfig_C.MoveConfig = source.MoveConfig;
		bP_PhotoCameraConfig_C.SelfieIkConfig = source.SelfieIkConfig;
		bP_PhotoCameraConfig_C.CompositionConfig = source.CompositionConfig;
		bP_PhotoCameraConfig_C.IsTemplate = source.IsTemplate;
		bP_PhotoCameraConfig_C.IsOpenDebugChangeConfigPreview = source.IsOpenDebugChangeConfigPreview;
		bP_PhotoCameraConfig_C.CharacterMoveSpeed = source.CharacterMoveSpeed;
		bP_PhotoCameraConfig_C.Tags = source.Tags;
		bP_PhotoCameraConfig_C.NeedLeaveSitDownBeforeEnter = source.NeedLeaveSitDownBeforeEnter;
		return bP_PhotoCameraConfig_C;
	}

	private EMorphType GetCurrentMorphType()
	{
		TsBaseCharacter? characterInternal = CharacterInternal;
		EMorphType? eMorphType;
		if (characterInternal == null)
		{
			eMorphType = null;
		}
		else
		{
			Entity? entityNoBlueprint = characterInternal.GetEntityNoBlueprint();
			eMorphType = ((entityNoBlueprint == null) ? ((EMorphType?)null) : entityNoBlueprint.GetComponent<CharacterMorphComponent>()?.GetMorphType());
		}
		EMorphType? eMorphType2 = eMorphType;
		return eMorphType2.GetValueOrDefault();
	}

	private EPhotoCameraBodyType GetCurrentBodyType()
	{
		Entity? obj = CharacterInternal?.GetEntityNoBlueprint();
		CreatureDataComponent creatureDataComponent = ((obj != null) ? obj.GetComponent<CreatureDataComponent>() : null);
		if (creatureDataComponent == null)
		{
			return EPhotoCameraBodyType.None;
		}
		return PhotoCameraUtil.GetBodyType(creatureDataComponent.GetRoleId(), GetCurrentMorphType());
	}

	private void ApplyBodyTypeDelta(BP_PhotoCameraConfig_C? target, BP_PhotoCameraConfig_C? deltaSource)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (target != null && deltaSource != null)
		{
			EPhotoCameraBodyType ePhotoCameraBodyType = (AppliedBodyType = GetCurrentBodyType());
			SPhotoCameraMorphDeltaConfig sPhotoCameraMorphDeltaConfig = default;
			if (ePhotoCameraBodyType != EPhotoCameraBodyType.None && deltaSource.BodyTypeDeltaConfig.TryGetValue(TEnumAsByte<EPhotoCameraBodyType>.op_Implicit(ePhotoCameraBodyType), ref sPhotoCameraMorphDeltaConfig) && !((UnrealScriptStructProxy)(object)sPhotoCameraMorphDeltaConfig == (UnrealScriptStructProxy)null))
			{
				ApplyCommonDelta(target.CommonConfig, sPhotoCameraMorphDeltaConfig, ePhotoCameraBodyType);
				ApplyMoveDelta(target.MoveConfig, sPhotoCameraMorphDeltaConfig);
			}
		}
	}

	private bool HasBodyTypeDelta(EPhotoCameraBodyType bodyType)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (bodyType == EPhotoCameraBodyType.None || SourceConfigInternal == null)
		{
			return false;
		}
		SPhotoCameraMorphDeltaConfig sPhotoCameraMorphDeltaConfig = default;
		if (SourceConfigInternal.BodyTypeDeltaConfig.TryGetValue(TEnumAsByte<EPhotoCameraBodyType>.op_Implicit(bodyType), ref sPhotoCameraMorphDeltaConfig))
		{
			return (UnrealScriptStructProxy)(object)sPhotoCameraMorphDeltaConfig != (UnrealScriptStructProxy)null;
		}
		return false;
	}

	private void RebuildConfigForCurrentBodyType()
	{
		EPhotoCameraBodyType currentBodyType = GetCurrentBodyType();
		if (SourceConfigInternal != null && currentBodyType != AppliedBodyType)
		{
			if (!HasBodyTypeDelta(AppliedBodyType) && !HasBodyTypeDelta(currentBodyType))
			{
				AppliedBodyType = currentBodyType;
				return;
			}
			CurrentConfigInternal = CloneConfig(SourceConfigInternal);
			ApplyBodyTypeDelta(CurrentConfigInternal, SourceConfigInternal);
			GetComponent<PhotoCameraLogicComponent>(EPhotoCameraComponent.Logic)?.RefreshFromCurrentConfig();
			ModeChangedCallback?.Invoke();
		}
	}

	private static void ApplyCommonDelta(SPhotoCameraCommonConfig common, SPhotoCameraMorphDeltaConfig delta, EPhotoCameraBodyType bodyType)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(delta.CenterLocationSocketNameOverride))
		{
			common.CenterLocationSocketName = delta.CenterLocationSocketNameOverride;
		}
		FVector initCenterOffset = common.InitCenterOffset;
		FVector initCenterOffsetDelta = delta.InitCenterOffsetDelta;
		common.InitCenterOffset = (ref initCenterOffset) + (ref initCenterOffsetDelta);
		initCenterOffset = common.InitPosition;
		initCenterOffsetDelta = delta.InitPositionDelta;
		common.InitPosition = (ref initCenterOffset) + (ref initCenterOffsetDelta);
		common.InitFocusDistance += delta.InitFocusDistanceDelta;
		common.InitAperture += delta.InitApertureDelta;
		initCenterOffset = common.InitRotation;
		initCenterOffsetDelta = delta.InitRotationDelta;
		FVector val = (ref initCenterOffset) + (ref initCenterOffsetDelta);
		common.InitRotation = new FVector(ClampInitAngle(val.X, common.PitchRange, "Pitch", bodyType), ClampInitYaw(val.Y, common.YawRange, bodyType), ClampInitAngle(val.Z, common.RollRange, "Roll", bodyType));
	}

	private static void ApplyMoveDelta(SPhotoCameraMoveConfig move, SPhotoCameraMorphDeltaConfig delta)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		FVector2D forwardAndBackDistanceRange = move.ForwardAndBackDistanceRange;
		FVector2D forwardAndBackDistanceRangeDelta = delta.ForwardAndBackDistanceRangeDelta;
		move.ForwardAndBackDistanceRange = (ref forwardAndBackDistanceRange) + (ref forwardAndBackDistanceRangeDelta);
		forwardAndBackDistanceRange = move.LeftAndRightDistanceRange;
		forwardAndBackDistanceRangeDelta = delta.LeftAndRightDistanceRangeDelta;
		move.LeftAndRightDistanceRange = (ref forwardAndBackDistanceRange) + (ref forwardAndBackDistanceRangeDelta);
		forwardAndBackDistanceRange = move.UpAndDownDistanceRange;
		forwardAndBackDistanceRangeDelta = delta.UpAndDownDistanceRangeDelta;
		move.UpAndDownDistanceRange = (ref forwardAndBackDistanceRange) + (ref forwardAndBackDistanceRangeDelta);
	}

	private static float ClampInitAngle(float value, FVector2D range, string axis, EPhotoCameraBodyType bodyType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		float num = MathUtils.Instance.Clamp(value, range.X, range.Y);
		if (!MathUtils.Instance.IsNearlyEqual((double)num, (double)value, (double?)null))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("BodyType", bodyType.ToString());
			buffer[1] = ("Axis", axis);
			buffer[2] = ("Value", value);
			buffer[3] = ("Min", range.X);
			buffer[4] = ("Max", range.Y);
			instance.Error((ELogModule)228, (ELogAuthor)72, "拍照体型增量:初始角度超出可旋转范围,已钳制", (ReadOnlySpan<(string, object)>)buffer);
		}
		return num;
	}

	private static float ClampInitYaw(float value, FVector2D range, EPhotoCameraBodyType bodyType)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (MathUtils.Instance.IsNearlyEqual((double)(range.Y - range.X), 360.0, (double?)null))
		{
			return value;
		}
		return ClampInitAngle(value, range, "Yaw", bodyType);
	}

	public void ResetToModeDefault()
	{
		if (!IsDestroyed && SourceConfigInternal != null)
		{
			ConfigLoadRequestId++;
			CurrentConfigInternal = CloneConfig(SourceConfigInternal);
			ApplyBodyTypeDelta(CurrentConfigInternal, SourceConfigInternal);
			GetComponent<PhotoCameraLogicComponent>(EPhotoCameraComponent.Logic)?.RefreshFromCurrentConfig();
			ModeChangedCallback?.Invoke();
		}
	}

	[AsyncStateMachine(typeof(_003CApplyTemplate_003Ed__88))]
	public UniTask<bool> ApplyTemplate(string daPath)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CApplyTemplate_003Ed__88 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.daPath = daPath;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CApplyTemplate_003Ed__88>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COverrideSpecifiedConfigFromTemplate_003Ed__89))]
	private UniTask<BP_PhotoCameraConfig_C?> OverrideSpecifiedConfigFromTemplate(string daPath, int? requestId = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003COverrideSpecifiedConfigFromTemplate_003Ed__89 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<BP_PhotoCameraConfig_C>.Create();
		obj._003C_003E4__this = this;
		obj.daPath = daPath;
		obj.requestId = requestId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COverrideSpecifiedConfigFromTemplate_003Ed__89>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ApplyDefaultTemplate(PhotoCameraLensState? lens)
	{
		if (!IsDestroyed && SourceConfigInternal != null)
		{
			ConfigLoadRequestId++;
			CurrentConfigInternal = CloneConfig(SourceConfigInternal);
			ApplyBodyTypeDelta(CurrentConfigInternal, SourceConfigInternal);
			PendingLensInternal = lens;
			GetComponent<PhotoCameraLogicComponent>(EPhotoCameraComponent.Logic)?.RefreshFromCurrentConfig();
			PendingLensInternal = null;
			ModeChangedCallback?.Invoke();
		}
	}

	public void ApplyDepthOfField(float? fStop = null, float? distance = null)
	{
		ACameraActor? cameraActorInternal = CameraActorInternal;
		object obj;
		if (cameraActorInternal == null)
		{
			obj = null;
		}
		else
		{
			UCameraComponent cameraComponent = cameraActorInternal.CameraComponent;
			obj = ((cameraComponent != null) ? cameraComponent.PostProcessSettings : null);
		}
		FPostProcessSettings val = (FPostProcessSettings)obj;
		if (!((UnrealScriptStructProxy)(object)val == (UnrealScriptStructProxy)null))
		{
			if (fStop.HasValue)
			{
				val.bOverride_DepthOfFieldFstop = true;
				val.DepthOfFieldFstop = fStop.Value;
			}
			if (distance.HasValue)
			{
				val.bOverride_DepthOfFieldFocalDistance = true;
				val.DepthOfFieldFocalDistance = distance.Value;
			}
		}
	}

	public void ClearDepthOfField()
	{
		ACameraActor? cameraActorInternal = CameraActorInternal;
		object obj;
		if (cameraActorInternal == null)
		{
			obj = null;
		}
		else
		{
			UCameraComponent cameraComponent = cameraActorInternal.CameraComponent;
			obj = ((cameraComponent != null) ? cameraComponent.PostProcessSettings : null);
		}
		FPostProcessSettings val = (FPostProcessSettings)obj;
		if (!((UnrealScriptStructProxy)(object)val == (UnrealScriptStructProxy)null))
		{
			val.bOverride_DepthOfFieldFstop = false;
			val.bOverride_DepthOfFieldFocalDistance = false;
		}
	}

	public void SetTiltRoll(float roll)
	{
		GetComponent<PhotoCameraLogicComponent>(EPhotoCameraComponent.Logic)?.SetTiltRoll(roll);
	}

	public void ResetTiltRoll()
	{
		GetComponent<PhotoCameraLogicComponent>(EPhotoCameraComponent.Logic)?.ResetTiltRoll();
	}

	private void CaptureInheritWorldLocation(BP_PhotoCameraConfig_C config, PhotoCameraType? prev)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		InheritedEntryPoseInternal = null;
		InheritedFromModeInternal = null;
		HasPendingInheritWorldLocation = false;
		if (config.CommonConfig.IsInheritPrevModeCamera)
		{
			InheritedFromModeInternal = prev;
			Vector inheritOffsetTmp = InheritOffsetTmp;
			FVector inheritCameraLocalOffset = config.CommonConfig.InheritCameraLocalOffset;
			inheritOffsetTmp.FromUeVector(ref inheritCameraLocalOffset);
			VirtualCamera.WorldRotation.Quaternion(InheritQuatTmp);
			InheritQuatTmp.RotateVector(InheritOffsetTmp, PendingInheritWorldLocationInternal);
			PendingInheritWorldLocationInternal.AdditionEqual(VirtualCamera.WorldLocation);
			HasPendingInheritWorldLocation = true;
		}
	}

	[AsyncStateMachine(typeof(_003CSwitchMode_003Ed__96))]
	public UniTask<bool> SwitchMode(PhotoCameraType target, string? templateDaPath = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSwitchMode_003Ed__96 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.target = target;
		obj.templateDaPath = templateDaPath;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSwitchMode_003Ed__96>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitLeaveSitDown_003Ed__97))]
	private UniTask WaitLeaveSitDown()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitLeaveSitDown_003Ed__97 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitLeaveSitDown_003Ed__97>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetModeChangedCallback(Action? callback)
	{
		ModeChangedCallback = callback;
	}

	public void NotifyTiltRollChanged(float roll)
	{
		OnTiltRollChanged?.Invoke(roll);
	}

	private bool NeedBlend(PhotoCameraType? prev, PhotoCameraType next)
	{
		if (prev == PhotoCameraType.Normal)
		{
			return next == PhotoCameraType.Drone;
		}
		return false;
	}

	private void DispatchModeChangeStart(PhotoCameraType? prev, PhotoCameraType target)
	{
		(Components.TryGetValue(EPhotoCameraComponent.Blend, out PhotoCameraComponentBase value) ? (value as PhotoCameraBlendComponent) : null)?.CaptureStart();
		EPhotoCameraComponent[] tickOrder = TickOrder;
		foreach (EPhotoCameraComponent key in tickOrder)
		{
			if (Components.TryGetValue(key, out PhotoCameraComponentBase value2))
			{
				value2.ModeChangeStart(prev, target);
			}
		}
	}

	private void DispatchModeChangeFinish(PhotoCameraType? prev, PhotoCameraType target)
	{
		EPhotoCameraComponent[] tickOrder = TickOrder;
		foreach (EPhotoCameraComponent key in tickOrder)
		{
			if (Components.TryGetValue(key, out PhotoCameraComponentBase value))
			{
				value.ModeChangeFinish(prev, target);
			}
		}
	}

	private void ApplyInputDistribute(PhotoCameraType target)
	{
		SetCharacterInvertMoveForward(target == PhotoCameraType.Selfie);
		SetCharacterInvertMoveRight(target == PhotoCameraType.Selfie);
		SetCharacterCameraDirection(target == PhotoCameraType.FirstPerson);
		InputDistributeModel.Instance.RefreshInputDistributeTag();
	}
}
