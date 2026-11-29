using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Camera;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventSeparateCamera(int id) : LevelEventBase(id)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteInternal_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LevelEventSeparateCamera _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LevelEventSeparateCamera levelEventSeparateCamera = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = levelEventSeparateCamera.WaitForResource();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteInternal_003Ed__7>(ref val2, ref this);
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
				levelEventSeparateCamera.ApplySeparateCamera();
				levelEventSeparateCamera.FinishExecute(value: true);
				Log.Instance.Info((ELogModule)10, (ELogAuthor)58, "[分屏相机][关卡事件]行为结束", default(ReadOnlySpan<(string, object)>));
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
	private struct _003CLoadCurveFloat_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UCurveFloat> _003C_003Et__builder;

		public string path;

		private Awaiter<UCurveFloat> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UCurveFloat result;
			try
			{
				Awaiter<UCurveFloat> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0085;
				}
				if (!StringUtils.IsNothing(path))
				{
					val = new LoadAsyncPromise<UCurveFloat>(path, (EResourceLoadPriority)100).Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CLoadCurveFloat_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_0085;
				}
				result = null;
				goto end_IL_0007;
				IL_0085:
				UCurveFloat result2 = val.GetResult();
				if (result2 == null)
				{
					Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "[分屏镜头]曲线资源加载失败", new ReadOnlySpan<(string, object)>(("Path", (object)path)));
					result = null;
				}
				else
				{
					result = result2;
				}
				end_IL_0007:;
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
	private struct _003CWaitForResource_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LevelEventSeparateCamera _003C_003E4__this;

		private Awaiter<UCurveFloat[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Invalid comparison between Unknown and I4
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Invalid comparison between Unknown and I4
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LevelEventSeparateCamera levelEventSeparateCamera = _003C_003E4__this;
			try
			{
				Awaiter<UCurveFloat[]> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0159;
				}
				List<UniTask<UCurveFloat>> list = new List<UniTask<UCurveFloat>>();
				ESubScreenOperationType type = levelEventSeparateCamera.Params.Config.Type;
				if ((int)type != 1)
				{
					if ((int)type == 2)
					{
						ISubScreenModeConfig config = levelEventSeparateCamera.Params.Config;
						List<ISetSubScreenData>.Enumerator enumerator = ((ISubScreenModeExit)((config is ISubScreenModeExit) ? config : null)).ExitConfigs.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								ISetSubScreenData current = enumerator.Current;
								list.Add(levelEventSeparateCamera.LoadCurveFloat(current.Transition.TransitionCurve));
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
					}
				}
				else
				{
					ISubScreenModeConfig config2 = levelEventSeparateCamera.Params.Config;
					List<ISetSubScreenData>.Enumerator enumerator = ((ISubScreenModeAdjust)((config2 is ISubScreenModeAdjust) ? config2 : null)).AdjustConfigs.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							ISetSubScreenData current2 = enumerator.Current;
							list.Add(levelEventSeparateCamera.LoadCurveFloat(current2.Transition.TransitionCurve));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
				}
				if (list.Count > 0)
				{
					val = UniTask.WhenAll<UCurveFloat>((IEnumerable<UniTask<UCurveFloat>>)list).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat[]>, _003CWaitForResource_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_0159;
				}
				goto end_IL_000e;
				IL_0159:
				UCurveFloat[] result = val.GetResult();
				levelEventSeparateCamera.LoadedCurveFloatArray.Clear();
				levelEventSeparateCamera.LoadedCurveFloatArray.AddRange(result);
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

	public SetSubScreenMode? Params;

	public CameraModelInstance? CameraModel;

	private readonly List<UCurveFloat?> LoadedCurveFloatArray = new List<UCurveFloat>();

	private readonly Vector2D ViewLocation = Vector2D.Create();

	private readonly Vector2D ViewSize = Vector2D.Create();

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		SetSubScreenMode val = (SetSubScreenMode)(object)((inParams is SetSubScreenMode) ? inParams : null);
		if (val == null)
		{
			FinishExecute(value: false);
			return;
		}
		Params = val;
		Log.Instance.Info((ELogModule)10, (ELogAuthor)58, "[分屏相机][关卡事件]行为开始", default(ReadOnlySpan<(string, object)>));
		UniTaskExtensions.Forget(ExecuteInternal());
	}

	[AsyncStateMachine(typeof(_003CExecuteInternal_003Ed__7))]
	private UniTask ExecuteInternal()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteInternal_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteInternal_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitForResource_003Ed__8))]
	private UniTask WaitForResource()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitForResource_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitForResource_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ApplySeparateCamera()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected I4, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		ESubScreenOperationType type = Params.Config.Type;
		switch ((int)type)
		{
		case 0:
		{
			Log.Instance.Info((ELogModule)10, (ELogAuthor)58, "[分屏相机][关卡事件]初始化分屏", default(ReadOnlySpan<(string, object)>));
			ISubScreenModeConfig config3 = Params.Config;
			{
				foreach (ISubScreenInitData initConfig in ((ISubScreenModeInit)((config3 is ISubScreenModeInit) ? config3 : null)).InitConfigs)
				{
					Log.Instance.Info((ELogModule)10, (ELogAuthor)58, "[分屏相机][关卡事件]初始化分屏", new ReadOnlySpan<(string, object)>(("cameraName", (object)initConfig.SubScreenKey)));
					if ((int)initConfig.Type == 0)
					{
						ISubScreenPresetInitData val = (ISubScreenPresetInitData)(object)((initConfig is ISubScreenPresetInitData) ? initConfig : null);
						GetInitViewLocation(val.AnchorType, ViewLocation);
						GetInitViewSize(val.AnchorType, ViewSize);
					}
					else
					{
						ISubScreenCustomInitData val2 = (ISubScreenCustomInitData)(object)((initConfig is ISubScreenCustomInitData) ? initConfig : null);
						ViewLocation.X = val2.InitConfig.Anchor.X.GetValueOrDefault();
						ViewLocation.Y = val2.InitConfig.Anchor.Y.GetValueOrDefault();
						ViewSize.X = val2.InitConfig.Size.X.GetValueOrDefault();
						ViewSize.Y = val2.InitConfig.Size.Y.GetValueOrDefault();
					}
					string subScreenKey = initConfig.SubScreenKey;
					CameraModel = CameraController.Instance.InitSeparateCamera(subScreenKey, ViewLocation, ViewSize, enableScissorOffset: false, enableLog: true);
				}
				break;
			}
		}
		case 1:
		{
			Log.Instance.Info((ELogModule)10, (ELogAuthor)58, "[分屏相机][关卡事件]调整分屏", default(ReadOnlySpan<(string, object)>));
			ISubScreenModeConfig config2 = Params.Config;
			{
				foreach (ISetSubScreenData adjustConfig in ((ISubScreenModeAdjust)((config2 is ISubScreenModeAdjust) ? config2 : null)).AdjustConfigs)
				{
					string text3;
					if ((int)adjustConfig.TargetScreen.Type != 0)
					{
						IScreenType targetScreen2 = adjustConfig.TargetScreen;
						text3 = ((ISubScreen)((targetScreen2 is ISubScreen) ? targetScreen2 : null)).SubScreenKey;
					}
					else
					{
						text3 = "MainCamera";
					}
					string text4 = text3;
					Log.Instance.Info((ELogModule)10, (ELogAuthor)58, "[分屏相机][关卡事件]调整分屏", new ReadOnlySpan<(string, object)>(("cameraName", (object)text4)));
					ViewLocation.X = adjustConfig.TargetSubScreenConfig.Anchor.X.GetValueOrDefault();
					ViewLocation.Y = adjustConfig.TargetSubScreenConfig.Anchor.Y.GetValueOrDefault();
					ViewSize.X = adjustConfig.TargetSubScreenConfig.Size.X.GetValueOrDefault();
					ViewSize.Y = adjustConfig.TargetSubScreenConfig.Size.Y.GetValueOrDefault();
					float transitionDuration2 = adjustConfig.Transition.TransitionDuration;
					bool valueOrDefault2 = adjustConfig.TargetSubScreenConfig.IsSeamlessScreen == true;
					CameraModel = CameraController.Instance.GetSeparateCameraModel(text4);
					CameraController.Instance.FadeSeparateCamera(text4, transitionDuration2, ViewLocation, ViewSize, valueOrDefault2, GetLoadedCurveFloat(adjustConfig.Transition.TransitionCurve), () =>
					{
					}, enableLog: true);
				}
				break;
			}
		}
		case 2:
		{
			Log.Instance.Info((ELogModule)10, (ELogAuthor)58, "[分屏相机][关卡事件]离开分屏", default(ReadOnlySpan<(string, object)>));
			ISubScreenModeConfig config = Params.Config;
			{
				foreach (ISetSubScreenData exitConfig in ((ISubScreenModeExit)((config is ISubScreenModeExit) ? config : null)).ExitConfigs)
				{
					string text;
					if ((int)exitConfig.TargetScreen.Type != 0)
					{
						IScreenType targetScreen = exitConfig.TargetScreen;
						text = ((ISubScreen)((targetScreen is ISubScreen) ? targetScreen : null)).SubScreenKey;
					}
					else
					{
						text = "MainCamera";
					}
					string text2 = text;
					Log.Instance.Info((ELogModule)10, (ELogAuthor)58, "[分屏相机][关卡事件]离开分屏", new ReadOnlySpan<(string, object)>(("cameraName", (object)text2)));
					ViewLocation.X = exitConfig.TargetSubScreenConfig.Anchor.X.GetValueOrDefault();
					ViewLocation.Y = exitConfig.TargetSubScreenConfig.Anchor.Y.GetValueOrDefault();
					ViewSize.X = exitConfig.TargetSubScreenConfig.Size.X.GetValueOrDefault();
					ViewSize.Y = exitConfig.TargetSubScreenConfig.Size.Y.GetValueOrDefault();
					float transitionDuration = exitConfig.Transition.TransitionDuration;
					bool valueOrDefault = exitConfig.TargetSubScreenConfig.IsSeamlessScreen == true;
					CameraModel = CameraController.Instance.GetSeparateCameraModel(text2);
					CameraController.Instance.DestroySeparateCameraModel(text2, transitionDuration, ViewLocation, ViewSize, valueOrDefault, GetLoadedCurveFloat(exitConfig.Transition.TransitionCurve), () =>
					{
					});
				}
				break;
			}
		}
		}
	}

	[AsyncStateMachine(typeof(_003CLoadCurveFloat_003Ed__10))]
	private UniTask<UCurveFloat?> LoadCurveFloat(string path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadCurveFloat_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<UCurveFloat>.Create();
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadCurveFloat_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private UCurveFloat? GetLoadedCurveFloat(string path)
	{
		if (LoadedCurveFloatArray.Count <= 0)
		{
			return null;
		}
		foreach (UCurveFloat item in LoadedCurveFloatArray)
		{
			if (item != null && path.EndsWith(((UnrealUObject)item).GetName()))
			{
				return item;
			}
		}
		return null;
	}

	private Vector2D GetInitViewLocation(ESubScreenInitPreset presetAnchor, Vector2D outVector2D)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected I4, but got Unknown
		switch ((int)presetAnchor)
		{
		case 0:
			outVector2D.Set(0.0, 0.0);
			break;
		case 1:
			outVector2D.Set(1.0, 0.0);
			break;
		case 2:
			outVector2D.Set(0.0, 0.0);
			break;
		case 3:
			outVector2D.Set(0.0, 1.0);
			break;
		default:
			outVector2D.Set(0.0, 0.0);
			break;
		}
		return outVector2D;
	}

	private Vector2D GetInitViewSize(ESubScreenInitPreset presetAnchor, Vector2D outVector2D)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected I4, but got Unknown
		switch ((int)presetAnchor)
		{
		case 0:
			outVector2D.Set(0.0, 1.0);
			break;
		case 1:
			outVector2D.Set(0.0, 1.0);
			break;
		case 2:
			outVector2D.Set(1.0, 0.0);
			break;
		case 3:
			outVector2D.Set(1.0, 0.0);
			break;
		default:
			outVector2D.Set(0.0, 0.0);
			break;
		}
		return outVector2D;
	}

	protected override void OnReset()
	{
		LoadedCurveFloatArray.Clear();
	}
}
