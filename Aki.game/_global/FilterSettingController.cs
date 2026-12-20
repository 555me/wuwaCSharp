using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.GameSettings;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.Menu;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

[Controller(0)]
public class FilterSettingController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003CTryOpenExternalPreparedAsync_003Eb__16_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FilterSettingController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FilterSettingController filterSettingController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = filterSettingController.OpenFilterSettingView().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CTryOpenExternalPreparedAsync_003Eb__16_0_003Ed>(ref val, ref this);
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
	private struct _003CCloseBlackScreen_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = LevelLoadingController.Instance.WaitCloseLoading(ELoadingReason.Photograph, "GraphicFilter", 0.5f);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseBlackScreen_003Ed__33>(ref val2, ref this);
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
				LevelLoadingController.Instance.CloseLoading(ELoadingReason.Common, "GraphicFilter");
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
	private struct _003CCloseViewAndReturnWorld_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FilterSettingController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FilterSettingController filterSettingController = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				EUiViewName mainViewName;
				switch (num)
				{
				default:
					val2 = filterSettingController.OpenBlackScreen();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseViewAndReturnWorld_003Ed__31>(ref val, ref this);
						return;
					}
					goto IL_0078;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0078;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e8;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00e8:
					val.GetResult();
					val2 = filterSettingController.CloseBlackScreen();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseViewAndReturnWorld_003Ed__31>(ref val, ref this);
						return;
					}
					break;
					IL_0078:
					val.GetResult();
					mainViewName = BattleUiControl.Instance.GetMainViewName();
					val2 = UiManager.Instance.NormalResetToViewAsync(mainViewName);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseViewAndReturnWorld_003Ed__31>(ref val, ref this);
						return;
					}
					goto IL_00e8;
				}
				val.GetResult();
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
	private struct _003COpenBlackScreen_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.Photograph, ELoadingPerform.CameraFade, "GraphicFilter", 0.5f);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenBlackScreen_003Ed__32>(ref val2, ref this);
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
	private struct _003COpenFilterSettingView_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FilterSettingController _003C_003E4__this;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FilterSettingController filterSettingController = _003C_003E4__this;
			bool hasValue;
			try
			{
				Awaiter<int?> val;
				if (num != 0)
				{
					val = UiManager.Instance.OpenViewAsync(EUiViewName.FilterSettingView, filterSettingController.ViewModel).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenFilterSettingView_003Ed__17>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				hasValue = val.GetResult().HasValue;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(hasValue);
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
	private struct _003CTryOpenExternalPreparedAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FilterSettingController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FilterSettingController CS_0024_003C_003E8__locals6 = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals6.ViewModel = CS_0024_003C_003E8__locals6.BuildFilterSettingViewModel();
					if (CS_0024_003C_003E8__locals6.ViewModel != null)
					{
						CS_0024_003C_003E8__locals6.CameraComponent = new FilterCameraComponent([AsyncStateMachine(typeof(_003C_003CTryOpenExternalPreparedAsync_003Eb__16_0_003Ed))] () =>
						{
							//IL_0002: Unknown result type (might be due to invalid IL or missing references)
							//IL_0007: Unknown result type (might be due to invalid IL or missing references)
							//IL_0031: Unknown result type (might be due to invalid IL or missing references)
							_003C_003CTryOpenExternalPreparedAsync_003Eb__16_0_003Ed obj = default;
							obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
							obj._003C_003E4__this = CS_0024_003C_003E8__locals6;
							obj._003C_003E1__state = -1;
							obj._003C_003Et__builder.Start<_003C_003CTryOpenExternalPreparedAsync_003Eb__16_0_003Ed>(ref obj);
							return obj._003C_003Et__builder.Task;
						}, EUiViewName.FilterSettingView);
					}
					val = (CS_0024_003C_003E8__locals6.CameraComponent?.TryOpenPhotograph() ?? UniTask.FromResult<bool>(false)).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTryOpenExternalPreparedAsync_003Ed__16>(ref val, ref this);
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

	public FilterCameraComponent? CameraComponent;

	private FilterSettingViewModel? ViewModel;

	private static FilterSettingController? _Instance;

	private float DeadZone => ConfigCommonParamById.GetFloatConfig("FilterSettingLeftStickDeadZone").GetValueOrDefault();

	private float MoveFactor => ConfigCommonParamById.GetFloatConfig("FilterSettingLeftStickMoveFactor") ?? 1f;

	public static FilterSettingController Instance => _Instance;

	public override bool Clear()
	{
		CameraComponent?.ClosePhotograph();
		return base.Clear();
	}

	protected override bool OnLeaveLevel()
	{
		CameraComponent?.ClosePhotograph();
		SwitchFilter(isOn: true);
		return true;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int>(EEventName.CharOnRoleDead, OnRoleDead);
		EventSystem.Instance.Add(EEventName.UiSceneLastStepInLoadScene, (Action)HandleUiSceneLastStepInLoadScene);
		EventSystem.Instance.Add(EEventName.UiSceneLastStepInExitScene, (Action)HandleUiSceneLastStepInExitScene);
		EventSystem.Instance.Add(EEventName.LogOut, (Action)HandleBackLoginView);
		EventSystem.Instance.Add(EEventName.OnExecuteAfterSetPlotMode, (Action)HandlePlotNetworkStart);
		EventSystem.Instance.Add<PlotResultInfo>(EEventName.PlotNetworkEnd, HandlePlotNetworkEnd);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.CharOnRoleDead, (Delegate)new Action<int>(OnRoleDead));
		EventSystem.Instance.Remove(EEventName.UiSceneLastStepInLoadScene, (Action)HandleUiSceneLastStepInLoadScene);
		EventSystem.Instance.Remove(EEventName.UiSceneLastStepInExitScene, (Action)HandleUiSceneLastStepInExitScene);
		EventSystem.Instance.Remove(EEventName.LogOut, (Action)HandleBackLoginView);
		EventSystem.Instance.Remove(EEventName.OnExecuteAfterSetPlotMode, (Action)HandlePlotNetworkStart);
		EventSystem.Instance.Remove(EEventName.PlotNetworkEnd, (Delegate)new Action<PlotResultInfo>(HandlePlotNetworkEnd));
		if (CameraComponent != null)
		{
			CameraComponent.RemoveEntityEvents();
		}
	}

	private void OnRoleDead(int charId)
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.FilterSettingView))
		{
			UiManager.Instance.CloseView(EUiViewName.FilterSettingView);
		}
	}

	private void HandlePlotNetworkStart()
	{
		if (PlotModel.Instance.IsInOverLevel(EPlotLevel.LevelC))
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Kuro.KuroEnableScreenFilter 0", (APlayerController)null);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Tonemapper.BrightnessAndTextureDisable 1", (APlayerController)null);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.BlueLightFilter.Disable 1", (APlayerController)null);
		}
	}

	private void HandlePlotNetworkEnd(PlotResultInfo plotResultInfo)
	{
		if (PlotModel.Instance.IsInOverLevel(EPlotLevel.LevelC))
		{
			SwitchFilter(isOn: true);
		}
	}

	private void HandleUiSceneLastStepInLoadScene()
	{
		DisableFilterTemporarily(isEnter: true);
	}

	private void HandleUiSceneLastStepInExitScene()
	{
		DisableFilterTemporarily(isEnter: false);
	}

	private void HandleBackLoginView()
	{
		SwitchFilter(isOn: false);
	}

	[AsyncStateMachine(typeof(_003CTryOpenExternalPreparedAsync_003Ed__16))]
	public UniTask<bool> TryOpenExternalPreparedAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTryOpenExternalPreparedAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryOpenExternalPreparedAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenFilterSettingView_003Ed__17))]
	private UniTask<bool> OpenFilterSettingView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenFilterSettingView_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenFilterSettingView_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public FilterSettingViewModel CreatePhotoFilterViewModel()
	{
		ViewModel = BuildFilterSettingViewModel();
		ViewModel.OnIndexChanged = (int filterId) =>
		{
			RefreshFilterSettingViewModel(filterId, ViewModel);
		};
		return ViewModel;
	}

	private FilterSettingViewModel BuildFilterSettingViewModel()
	{
		int filterSettingIdCache = MenuModel.Instance.FilterSettingIdCache;
		FilterSettingViewModel viewModel = new FilterSettingViewModel();
		viewModel.InitFilterIndex = MenuModel.Instance.GetFilterIndexByConfigId(filterSettingIdCache);
		RefreshFilterSettingViewModel(filterSettingIdCache, viewModel);
		viewModel.OnHideClick = () =>
		{
			viewModel.IsHideByClick = !viewModel.IsHideByClick;
		};
		viewModel.OnResetClick = () =>
		{
			bool flag = ResetFilterPoint(viewModel);
			bool flag2 = ResetFilterIntensity(viewModel);
			bool flag3 = ResetFilterSeniorParams(viewModel);
			if (flag | flag2 | flag3)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("GlobalFilterFeatureResetTips");
			}
		};
		viewModel.OnResetAllSeniorParamClick = () =>
		{
			ResetFilterSeniorParams(viewModel);
		};
		viewModel.OnResetPointClick = () =>
		{
			ResetFilterPoint(viewModel);
		};
		viewModel.OnResetSingleParamClick = (EFilterSettingValueIndex paramIndex) =>
		{
			int filterSettingIdCache2 = MenuModel.Instance.FilterSettingIdCache;
			Dictionary<int, float[]> filterSettingValuesCache = MenuModel.Instance.FilterSettingValuesCache;
			if (filterSettingValuesCache != null && filterSettingValuesCache.TryGetValue(filterSettingIdCache2, out var value) && value != null)
			{
				float intensityNormalized = (value[(int)paramIndex] = GetFilterDefaultValue(filterSettingIdCache2, paramIndex));
				if (paramIndex == EFilterSettingValueIndex.Intensity)
				{
					viewModel.IntensityNormalized = intensityNormalized;
				}
				SetFilterValueImp(viewModel, filterSettingIdCache2, value[0], value[1], value[2]);
				viewModel.IsFilterChanged = true;
			}
		};
		viewModel.OnConfirmClick = () =>
		{
			LocalStorage.SetGlobal(ELocalStorageGlobalKey.FilterSettingId, MenuModel.Instance.FilterSettingIdCache);
			LocalStorage.SetGlobal(ELocalStorageGlobalKey.FilterSettingValues, MenuModel.Instance.FilterSettingValuesCache);
			ScrollingTipsController.Instance.ShowTipsByTextId("GlobalFilterFeatureUseTips");
			viewModel.IsApplyClicked = true;
			MenuModel.Instance.IsEdited = true;
		};
		viewModel.OnCloseClick = () =>
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			if (viewModel.IsFilterChanged && !viewModel.IsApplyClicked)
			{
				ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.FilterSettingChangingConfirm)
				{
					FunctionMap = { 
					{
						2,
						(Action)(() =>
						{
							//IL_0006: Unknown result type (might be due to invalid IL or missing references)
							UniTaskExtensions.Forget(CloseViewAndReturnWorld());
						})
					} }
				};
				ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			}
			else
			{
				UniTaskExtensions.Forget(CloseViewAndReturnWorld());
			}
		};
		viewModel.OnPadChanged = () =>
		{
			if (!viewModel.PadLock)
			{
				int filterSettingIdCache2 = MenuModel.Instance.FilterSettingIdCache;
				Dictionary<int, float[]> filterSettingValuesCache = MenuModel.Instance.FilterSettingValuesCache;
				if (filterSettingValuesCache != null && filterSettingValuesCache.TryGetValue(filterSettingIdCache2, out var value) && value != null)
				{
					value[0] = viewModel.HorizontalNormalized;
					value[1] = viewModel.VerticalNormalized;
					SetFilterValueImp(viewModel, filterSettingIdCache2, value[0], value[1], value[2]);
					viewModel.IsHideByPad = true;
					viewModel.IsFilterChanged = true;
				}
			}
		};
		viewModel.OnPadChangeStop = () =>
		{
			if (!Info.Instance.IsInGamepad())
			{
				viewModel.IsHideByPad = false;
			}
		};
		viewModel.OnSliderChanged = () =>
		{
			int filterSettingIdCache2 = MenuModel.Instance.FilterSettingIdCache;
			Dictionary<int, float[]> filterSettingValuesCache = MenuModel.Instance.FilterSettingValuesCache;
			if (filterSettingValuesCache != null && filterSettingValuesCache.TryGetValue(filterSettingIdCache2, out var value) && value != null)
			{
				value[2] = viewModel.IntensityNormalized;
				SetFilterValueImp(viewModel, filterSettingIdCache2, value[0], value[1], value[2]);
				viewModel.IsFilterChanged = true;
			}
		};
		viewModel.OnSeniorSliderChanged = (EFilterSettingValueIndex param, float value) =>
		{
			int filterSettingIdCache2 = MenuModel.Instance.FilterSettingIdCache;
			Dictionary<int, float[]> filterSettingValuesCache = MenuModel.Instance.FilterSettingValuesCache;
			if (filterSettingValuesCache != null && filterSettingValuesCache.TryGetValue(filterSettingIdCache2, out var value2) && value2 != null)
			{
				value2[(int)param] = value;
				SetFilterAllValueImp(viewModel, filterSettingIdCache2, value2[0], value2[1], value2[2], value2[3], value2[4], value2[5], value2[6], value2[7], value2[8], value2[9], value2[10], value2[11], value2[12]);
				viewModel.IsFilterChanged = true;
			}
		};
		viewModel.OnViewBeforeCreate = () =>
		{
		};
		viewModel.OnViewBeforeStart = () =>
		{
		};
		viewModel.OnViewBeforeShow = (string tag) =>
		{
		};
		viewModel.OnViewAfterHide = (string tag) =>
		{
		};
		viewModel.OnViewDestroy = () =>
		{
			MenuModel.Instance.CleanFilterCache();
		};
		viewModel.OnDragBegin = () =>
		{
			CameraComponent?.OnDragBegin();
		};
		viewModel.OnDragEnded = () =>
		{
			CameraComponent?.OnDragEnded();
		};
		viewModel.OnDragMoved = (ULGUIPointerEventData? eventData) =>
		{
			CameraComponent?.OnDragMoved(eventData);
		};
		viewModel.OnInputUiMoveForward = (string axisName, float value) =>
		{
			if (!Info.Instance.IsInGamepad() || MathUtils.Instance.InRangeArray((double)value, new double[2]
			{
				0f - DeadZone,
				DeadZone
			}) || !viewModel.VerticalReal.HasValue || viewModel.IsHideByClick || viewModel.IsOtherViewOpen)
			{
				viewModel.IsLeftStickVerticalMoved = false;
				viewModel.IsHideByPad = viewModel.IsLeftStickHorizontalMoved;
			}
			else
			{
				viewModel.VerticalReal += value * MoveFactor;
				int filterSettingIdCache2 = MenuModel.Instance.FilterSettingIdCache;
				Dictionary<int, float[]> filterSettingValuesCache = MenuModel.Instance.FilterSettingValuesCache;
				if (filterSettingValuesCache != null && filterSettingValuesCache.TryGetValue(filterSettingIdCache2, out var value2) && value2 != null)
				{
					value2[1] = viewModel.VerticalNormalized;
					SetFilterValueImp(viewModel, filterSettingIdCache2, value2[0], value2[1], value2[2]);
					viewModel.IsFilterChanged = true;
				}
				viewModel.IsHideByPad = true;
				viewModel.IsLeftStickVerticalMoved = true;
			}
		};
		viewModel.OnInputUiMoveRight = (string axisName, float value) =>
		{
			if (!Info.Instance.IsInGamepad() || MathUtils.Instance.InRangeArray((double)value, new double[2]
			{
				0f - DeadZone,
				DeadZone
			}) || !viewModel.HorizontalReal.HasValue || viewModel.IsHideByClick || viewModel.IsOtherViewOpen)
			{
				viewModel.IsLeftStickHorizontalMoved = false;
				viewModel.IsHideByPad = viewModel.IsLeftStickVerticalMoved;
			}
			else
			{
				viewModel.HorizontalReal += value * MoveFactor;
				int filterSettingIdCache2 = MenuModel.Instance.FilterSettingIdCache;
				Dictionary<int, float[]> filterSettingValuesCache = MenuModel.Instance.FilterSettingValuesCache;
				if (filterSettingValuesCache != null && filterSettingValuesCache.TryGetValue(filterSettingIdCache2, out var value2) && value2 != null)
				{
					value2[0] = viewModel.HorizontalNormalized;
					SetFilterValueImp(viewModel, filterSettingIdCache2, value2[0], value2[1], value2[2]);
					viewModel.IsFilterChanged = true;
				}
				viewModel.IsHideByPad = true;
				viewModel.IsLeftStickHorizontalMoved = true;
			}
		};
		viewModel.OnInputUiLookUp = (string axisName, float value) =>
		{
			CameraComponent?.OnInputUiLookUp(axisName, value);
		};
		viewModel.OnInputUiTurn = (string axisName, float value) =>
		{
			CameraComponent?.OnInputUiTurn(axisName, value);
		};
		viewModel.OnIndexChanged = (int index) =>
		{
			int filterConfigIdByIndex = MenuModel.Instance.GetFilterConfigIdByIndex(index);
			RefreshFilterSettingViewModel(filterConfigIdByIndex, viewModel);
		};
		viewModel.OnLeftArrowClick = () =>
		{
			viewModel.IsFilterChanged = true;
		};
		viewModel.OnRightArrowClick = () =>
		{
			viewModel.IsFilterChanged = true;
		};
		return viewModel;
	}

	private bool ResetFilterPoint(FilterSettingViewModel viewModel)
	{
		int filterSettingIdCache = MenuModel.Instance.FilterSettingIdCache;
		Dictionary<int, float[]> filterSettingValuesCache = MenuModel.Instance.FilterSettingValuesCache;
		if (filterSettingValuesCache == null || !filterSettingValuesCache.TryGetValue(filterSettingIdCache, out var value) || value == null)
		{
			return false;
		}
		value[0] = GetFilterDefaultValue(filterSettingIdCache, EFilterSettingValueIndex.Horizontal);
		value[1] = GetFilterDefaultValue(filterSettingIdCache, EFilterSettingValueIndex.Vertical);
		viewModel.HorizontalNormalized = value[0];
		viewModel.VerticalNormalized = value[1];
		SetFilterValueImp(viewModel, filterSettingIdCache, value[0], value[1], value[2]);
		viewModel.IsFilterChanged = true;
		return true;
	}

	private bool ResetFilterIntensity(FilterSettingViewModel viewModel)
	{
		int filterSettingIdCache = MenuModel.Instance.FilterSettingIdCache;
		Dictionary<int, float[]> filterSettingValuesCache = MenuModel.Instance.FilterSettingValuesCache;
		if (filterSettingValuesCache == null || !filterSettingValuesCache.TryGetValue(filterSettingIdCache, out var value) || value == null)
		{
			return false;
		}
		value[2] = GetFilterDefaultValue(filterSettingIdCache, EFilterSettingValueIndex.Intensity);
		viewModel.IntensityNormalized = value[2];
		SetFilterValueImp(viewModel, filterSettingIdCache, value[0], value[1], value[2]);
		viewModel.IsFilterChanged = true;
		return true;
	}

	private bool ResetFilterSeniorParams(FilterSettingViewModel viewModel)
	{
		int filterSettingIdCache = MenuModel.Instance.FilterSettingIdCache;
		Dictionary<int, float[]> filterSettingValuesCache = MenuModel.Instance.FilterSettingValuesCache;
		if (filterSettingValuesCache == null || !filterSettingValuesCache.TryGetValue(filterSettingIdCache, out var value) || value == null)
		{
			return false;
		}
		for (int i = 0; i < value.Length; i++)
		{
			EFilterSettingValueIndex eFilterSettingValueIndex = (EFilterSettingValueIndex)i;
			if (eFilterSettingValueIndex > EFilterSettingValueIndex.Intensity)
			{
				value[i] = GetFilterDefaultValue(filterSettingIdCache, eFilterSettingValueIndex);
			}
		}
		viewModel.IsSeniorParamRefresh = true;
		SetFilterAllValueImp(viewModel, filterSettingIdCache, value[0], value[1], value[2], value[3], value[4], value[5], value[6], value[7], value[8], value[9], value[10], value[11], value[12]);
		viewModel.IsFilterChanged = true;
		return true;
	}

	public bool IsFilterParamChanged(EFilterSettingValueIndex typeIndex)
	{
		int filterSettingIdCache = MenuModel.Instance.FilterSettingIdCache;
		Dictionary<int, float[]> filterSettingValuesCache = MenuModel.Instance.FilterSettingValuesCache;
		if (filterSettingValuesCache == null || !filterSettingValuesCache.TryGetValue(filterSettingIdCache, out var value) || value == null || (int)typeIndex >= value.Length)
		{
			return false;
		}
		return !MathUtils.Instance.IsNearlyEqual((double)value[(int)typeIndex], (double)GetFilterDefaultValue(filterSettingIdCache, typeIndex), (double?)null);
	}

	public bool IsFilterPointChanged()
	{
		if (!IsFilterParamChanged(EFilterSettingValueIndex.Horizontal))
		{
			return IsFilterParamChanged(EFilterSettingValueIndex.Vertical);
		}
		return true;
	}

	public bool IsAnySeniorParamChanged()
	{
		int filterSettingIdCache = MenuModel.Instance.FilterSettingIdCache;
		Dictionary<int, float[]> filterSettingValuesCache = MenuModel.Instance.FilterSettingValuesCache;
		if (filterSettingValuesCache == null || !filterSettingValuesCache.TryGetValue(filterSettingIdCache, out var value) || value == null)
		{
			return false;
		}
		for (int i = 0; i < value.Length; i++)
		{
			EFilterSettingValueIndex eFilterSettingValueIndex = (EFilterSettingValueIndex)i;
			if (eFilterSettingValueIndex > EFilterSettingValueIndex.Intensity && IsFilterParamChanged(eFilterSettingValueIndex))
			{
				return true;
			}
		}
		return false;
	}

	private void RefreshFilterSettingViewModel(int filterId, FilterSettingViewModel viewModel)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		MenuModel.Instance.FilterSettingIdCache = filterId;
		Dictionary<int, float[]> filterSettingValuesCache = MenuModel.Instance.FilterSettingValuesCache;
		if (ConfigFilterSettingAll.GetConfigList(true) != null)
		{
			if (filterSettingValuesCache != null && filterSettingValuesCache.TryGetValue(filterId, out var value) && value != null)
			{
				viewModel.IntensityNormalized = value[2];
				viewModel.HorizontalNormalized = value[0];
				viewModel.VerticalNormalized = value[1];
				SetFilterValueImp(viewModel, filterId, value[0], value[1], value[2]);
			}
			Nullable config = ConfigFilterSettingById.GetConfig(filterId, true);
			object filterPadTexturePath;
			FilterSetting valueOrDefault;
			if (!config.HasValue)
			{
				filterPadTexturePath = null;
			}
			else
			{
				valueOrDefault = config.GetValueOrDefault();
				filterPadTexturePath = valueOrDefault.PadTexturePath;
			}
			viewModel.FilterPadTexturePath = (string?)filterPadTexturePath;
			object filterNameTextId;
			if (!config.HasValue)
			{
				filterNameTextId = null;
			}
			else
			{
				valueOrDefault = config.GetValueOrDefault();
				filterNameTextId = valueOrDefault.NameTextId;
			}
			viewModel.FilterNameTextId = (string?)filterNameTextId;
			viewModel.IsSliderActive = filterId != 1;
			viewModel.IsSeniorParamRefresh = true;
		}
	}

	public void ApplyFilterSetting()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		int global = LocalStorage.GetGlobal(ELocalStorageGlobalKey.FilterSettingId, 1);
		Dictionary<int, float[]> global2 = LocalStorage.GetGlobal<Dictionary<int, float[]>>(ELocalStorageGlobalKey.FilterSettingValues);
		if (global2 != null && global2.TryGetValue(global, out var value) && value != null)
		{
			UWorld? world = GlobalData.World;
			FilterSetting value2 = ConfigFilterSettingById.GetConfig(global, true).Value;
			UKuroGISystem.SetKuroAdvancedModeScreenFilter(world, value2.LogicIndex, value[0], value[1], value[2], (value.Length > 3) ? value[3] : 0f, (value.Length > 3) ? value[4] : 0f, (value.Length > 3) ? value[5] : 0f, (value.Length > 3) ? value[6] : 0f, (value.Length > 3) ? value[7] : 0f, (value.Length > 3) ? value[8] : 0f, (value.Length > 3) ? value[9] : 0f, (value.Length > 3) ? value[10] : 0f, (value.Length > 3) ? value[11] : 0f, (value.Length > 3) ? value[12] : 0f);
		}
		else
		{
			SetDefaultFilterSetting();
		}
	}

	public void SetDefaultFilterSetting()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		UWorld? world = GlobalData.World;
		FilterSetting value = ConfigFilterSettingById.GetConfig(1, true).Value;
		UKuroGISystem.SetKuroAdvancedModeScreenFilter(world, value.LogicIndex, 0.5f, 0.5f, 1f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f);
	}

	private void SetFilterValueImp(FilterSettingViewModel viewModel, int filterId, float horizontalNormalized, float verticalNormalized, float intensityNormalized)
	{
		Dictionary<int, float[]> filterSettingValuesCache = MenuModel.Instance.FilterSettingValuesCache;
		if (filterSettingValuesCache != null && filterSettingValuesCache.TryGetValue(filterId, out var value) && value != null)
		{
			SetFilterAllValueImp(viewModel, filterId, horizontalNormalized, verticalNormalized, intensityNormalized, value[3], value[4], value[5], value[6], value[7], value[8], value[9], value[10], value[11], value[12]);
		}
		else
		{
			Log.Instance.Error((ELogModule)250, (ELogAuthor)72, "未找到当前滤镜id相关的参数值", new ReadOnlySpan<(string, object)>(("filterId", (object)filterId)));
		}
	}

	private void SetFilterAllValueImp(FilterSettingViewModel viewModel, int filterId, float horizontalNormalized, float verticalNormalized, float intensityNormalized, float sharpenIntensity, float brightness, float contrast, float colorTemperature, float saturation, float bloom, float gamma, float shadowIntensity, float noiseIntensity, float halation)
	{
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray14<(string, object)> buffer = default;
		buffer[0] = ("filterId", filterId);
		buffer[1] = ("horizontalNormalized", horizontalNormalized);
		buffer[2] = ("verticalNormalized", verticalNormalized);
		buffer[3] = ("intensityNormalized", intensityNormalized);
		buffer[4] = ("sharpenIntensity", sharpenIntensity);
		buffer[5] = ("brightness", brightness);
		buffer[6] = ("contrast", contrast);
		buffer[7] = ("colorTemperature", colorTemperature);
		buffer[8] = ("saturation", saturation);
		buffer[9] = ("bloom", bloom);
		buffer[10] = ("gamma", gamma);
		buffer[11] = ("shadowIntensity", shadowIntensity);
		buffer[12] = ("noiseIntensity", noiseIntensity);
		buffer[13] = ("halation", halation);
		instance.Info((ELogModule)250, (ELogAuthor)72, "设置全局滤镜值", (ReadOnlySpan<(string, object)>)buffer);
		UWorld? world = GlobalData.World;
		FilterSetting value = ConfigFilterSettingById.GetConfig(filterId, true).Value;
		UKuroGISystem.SetKuroAdvancedModeScreenFilter(world, value.LogicIndex, horizontalNormalized, verticalNormalized, intensityNormalized, sharpenIntensity, brightness, contrast, colorTemperature, saturation, bloom, gamma, shadowIntensity, noiseIntensity, halation);
	}

	[AsyncStateMachine(typeof(_003CCloseViewAndReturnWorld_003Ed__31))]
	public UniTask CloseViewAndReturnWorld()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseViewAndReturnWorld_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseViewAndReturnWorld_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenBlackScreen_003Ed__32))]
	public UniTask OpenBlackScreen()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COpenBlackScreen_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenBlackScreen_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCloseBlackScreen_003Ed__33))]
	public UniTask CloseBlackScreen()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseBlackScreen_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseBlackScreen_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public float GetFilterDefaultValue(int filterId, EFilterSettingValueIndex typeIndex)
	{
		if (filterId == 1 && typeIndex == EFilterSettingValueIndex.Intensity)
		{
			return 1f;
		}
		if (typeIndex <= EFilterSettingValueIndex.Intensity)
		{
			return 0.5f;
		}
		return 0f;
	}

	private void DisableFilterTemporarily(bool isEnter)
	{
		if (isEnter)
		{
			UKuroSequencePerformanceManager.ExecuteCommandInPerformance("r.Kuro.KuroEnableScreenFilter 0");
			UKuroSequencePerformanceManager.ExecuteCommandInPerformance("r.BlueLightFilter.Disable 1");
			UKuroSequencePerformanceManager.ExecuteCommandInPerformance("r.Tonemapper.BrightnessAndTextureDisable 1");
		}
		else
		{
			UKuroSequencePerformanceManager.CloseKuroPerformanceMode();
		}
	}

	public bool IsFilterSettingChange()
	{
		int? global = LocalStorage.GetGlobal<int?>(ELocalStorageGlobalKey.FilterSettingId);
		if (!global.HasValue || global == 0)
		{
			return false;
		}
		if (global != 1)
		{
			return true;
		}
		Dictionary<int, float[]> global2 = LocalStorage.GetGlobal<Dictionary<int, float[]>>(ELocalStorageGlobalKey.FilterSettingValues);
		if (global2 == null)
		{
			return false;
		}
		if (!global2.TryGetValue(global.Value, out var value) || value == null)
		{
			return false;
		}
		EFilterSettingValueIndex[] filterSettingParams = MenuDefine.filterSettingParams;
		foreach (EFilterSettingValueIndex eFilterSettingValueIndex in filterSettingParams)
		{
			int num = (int)eFilterSettingValueIndex;
			if (num < value.Length && value[num] != 0f && value[num] != GetFilterDefaultValue(global.Value, eFilterSettingValueIndex))
			{
				return true;
			}
		}
		return false;
	}

	public void SwitchFilter(bool isOn)
	{
		if (isOn)
		{
			GameSettingsUtils.ApplyImageDisplayMode(GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.ImageDisplayMode));
		}
		else
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Kuro.KuroEnableScreenFilter 0", (APlayerController)null);
		}
	}

	public static FilterSettingController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new FilterSettingController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FilterSettingController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
