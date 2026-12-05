using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.HotPatch;
using CSharpScript.Launcher.InputDevice;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Launcher.PlayerInput;

public class HotPatchInputManager : Singleton
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HotPatchInputManager _003C_003E4__this;

		public UObject worldContext;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HotPatchInputManager hotPatchInputManager = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					hotPatchInputManager.WorldContext = worldContext;
					hotPatchInputManager.PlayerController = UGameplayStatics.GetPlayerController(worldContext, 0);
					hotPatchInputManager.RegisterAllInputSetting();
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						hotPatchInputManager.InitHotPatchPanelConfigType(),
						hotPatchInputManager.InitActionHandle(),
						hotPatchInputManager.LoadGamepadTexture()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__30>(ref val2, ref this);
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
				CSharpScript.Launcher.InputDevice.InputDevice.Instance.RegisterInputChangeDelegate(hotPatchInputManager.InputChangeDelegate);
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
	private struct _003CInitActionHandle_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HotPatchInputManager _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Expected Obj, but got Unknown
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HotPatchInputManager hotPatchInputManager = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					HotPatchInputManager hotPatchInputManager2 = _003C_003E4__this;
					UniTaskCompletionSource tcs = new UniTaskCompletionSource();
					LauncherResourceLib.Instance.LoadAsync<UBlueprintGeneratedClass>("/Game/Aki/HotPatch/TsHotFixActionHandle.TsHotFixActionHandle_C", (Action<UBlueprintGeneratedClass?, string>)((UBlueprintGeneratedClass? asset, string path) =>
					{
						if (asset != null)
						{
							hotPatchInputManager2.TypeCache[path] = (UObject)(object)asset;
						}
						else
						{
							LauncherLog.Instance.Error("预加载HotPatchInputManager类型失败", default(ReadOnlySpan<(string, object)>));
						}
						tcs.TrySetResult();
					}), 0, "Launch.Ui");
					UniTask task = tcs.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitActionHandle_003Ed__13>(ref val, ref this);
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
				hotPatchInputManager.RegisterPcAndGamepadInput();
				hotPatchInputManager.RegisterMobileInput();
				hotPatchInputManager.RegsiterAnyKeyInput();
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
	private struct _003CInitHotPatchPanelConfigType_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HotPatchInputManager _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Expected Obj, but got Unknown
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					HotPatchInputManager hotPatchInputManager = _003C_003E4__this;
					UniTaskCompletionSource tcs = new UniTaskCompletionSource();
					LauncherResourceLib.Instance.LoadAsync<UBlueprintGeneratedClass>("/Game/Aki/TypeScript/Launcher/PlayerInput/TsHotPatchPanelConfig.TsHotPatchPanelConfig_C", (Action<UBlueprintGeneratedClass?, string>)((UBlueprintGeneratedClass? asset, string path) =>
					{
						if (asset != null)
						{
							hotPatchInputManager.TypeCache[path] = (UObject)(object)asset;
						}
						else
						{
							LauncherLog.Instance.Error("预加载HotPatchInputManager类型失败", default(ReadOnlySpan<(string, object)>));
						}
						tcs.TrySetResult();
					}), 0, "Launch.Ui");
					UniTask task = tcs.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitHotPatchPanelConfigType_003Ed__43>(ref val, ref this);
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
	private struct _003CLoadGamepadTexture_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HotPatchInputManager _003C_003E4__this;

		private Awaiter<UTexture[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HotPatchInputManager hotPatchInputManager = _003C_003E4__this;
			try
			{
				Awaiter<UTexture[]> val;
				if (num != 0)
				{
					List<UniTask<UTexture>> list = new List<UniTask<UTexture>>();
					if (CSharpScript.Launcher.Platform.Platform.Instance.IsPs5Platform())
					{
						Dictionary<EGamepadKey, IKeyPath>.Enumerator enumerator = HotPatchInputDefine.Instance.gamepadKeyPathMap.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								KeyValuePair<EGamepadKey, IKeyPath> current = enumerator.Current;
								list.Add(hotPatchInputManager.LoadPsTextureAsync(current.Key, current.Value.Ps));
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
					else
					{
						Dictionary<EGamepadKey, IKeyPath>.Enumerator enumerator = HotPatchInputDefine.Instance.gamepadKeyPathMap.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								KeyValuePair<EGamepadKey, IKeyPath> current2 = enumerator.Current;
								if (current2.Value.XBox != null)
								{
									list.Add(hotPatchInputManager.LoadXboxTextureAsync(current2.Key, current2.Value.XBox));
								}
								list.Add(hotPatchInputManager.LoadPsTextureAsync(current2.Key, current2.Value.Ps));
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
					val = UniTask.WhenAll<UTexture>((IEnumerable<UniTask<UTexture>>)list).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UTexture[]>, _003CLoadGamepadTexture_003Ed__49>(ref val, ref this);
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

	private UObject? WorldContext;

	private APlayerController? PlayerController;

	private readonly Dictionary<string, HashSet<TInputAction>> InputActionMap = new Dictionary<string, HashSet<TInputAction>>();

	private readonly Dictionary<string, HashSet<TInputAxis>> InputAxisMap = new Dictionary<string, HashSet<TInputAxis>>();

	private readonly Dictionary<string, TsHotFixActionHandle_C> ActionHandleMap = new Dictionary<string, TsHotFixActionHandle_C>();

	private readonly Dictionary<string, TsHotFixActionHandle_C> AxisHandleMap = new Dictionary<string, TsHotFixActionHandle_C>();

	private TsHotFixActionHandle_C? TouchHandle;

	private TsHotFixActionHandle_C? AnyKeyHandle;

	private TTouchAction? TouchAction;

	private TTouchMovedAction? TouchMovedAction;

	private readonly List<FInputActionKeyMapping> InputActionKeyMappings = new List<FInputActionKeyMapping>();

	private readonly List<FInputAxisKeyMapping> InputAxisKeyMappings = new List<FInputAxisKeyMapping>();

	private Action? WaitingAnyKeyPressCallBack;

	private readonly List<TsHotPatchPanelConfig> PanelConfigList = new List<TsHotPatchPanelConfig>();

	private TsHotPatchPanelConfig CurrentPanelConfig;

	private readonly Dictionary<string, UObject> TypeCache = new Dictionary<string, UObject>();

	private readonly Dictionary<EGamepadKey, UTexture> XboxKeyAndTextureMap = new Dictionary<EGamepadKey, UTexture>();

	private readonly Dictionary<EGamepadKey, UTexture> PsKeyAndTextureMap = new Dictionary<EGamepadKey, UTexture>();

	private static HotPatchInputManager? _instance;

	public static HotPatchInputManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new HotPatchInputManager();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	[AsyncStateMachine(typeof(_003CInitActionHandle_003Ed__13))]
	private UniTask InitActionHandle()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitActionHandle_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitActionHandle_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RegisterInputActionSettings(string actionName, string keyName)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		//IL_002e: Expected Obj, but got Unknown
		UInputSettings inputSettings = UInputSettings.GetInputSettings();
		FInputActionKeyMapping item = new FInputActionKeyMapping
		{
			ActionName = FName.op_Implicit(actionName),
			Key = new FKey
			{
				KeyName = FName.op_Implicit(keyName)
			}
		};
		inputSettings.AddActionMapping(ref item, true);
		InputActionKeyMappings.Add(item);
	}

	private void RegisterInputAxisSettings(string axisName, (string, int) keyScale)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		//IL_0040: Expected Obj, but got Unknown
		UInputSettings inputSettings = UInputSettings.GetInputSettings();
		FInputAxisKeyMapping item = new FInputAxisKeyMapping
		{
			AxisName = FName.op_Implicit(axisName),
			Scale = keyScale.Item2,
			Key = new FKey
			{
				KeyName = FName.op_Implicit(keyScale.Item1)
			}
		};
		inputSettings.AddAxisMapping(ref item, true);
		InputAxisKeyMappings.Add(item);
	}

	private void RegisterAllInputSetting()
	{
		foreach (KeyValuePair<string, EMouseKey> item in HotPatchInputDefine.Instance.pcInputMap)
		{
			RegisterInputActionSettings(item.Key, item.Value.ToString());
		}
		foreach (KeyValuePair<string, EGamepadKey> item2 in HotPatchInputDefine.Instance.gamepadActionInputMap)
		{
			RegisterInputActionSettings(item2.Key, item2.Value.ToString());
		}
		foreach (KeyValuePair<string, (string, int)> item3 in HotPatchInputDefine.Instance.gamepadAxisInputMap)
		{
			RegisterInputAxisSettings(item3.Key, item3.Value);
		}
	}

	private void UnRegisterAllInputSetting()
	{
		UInputSettings inputSettings = UInputSettings.GetInputSettings();
		for (int i = 0; i < InputActionKeyMappings.Count; i++)
		{
			FInputActionKeyMapping val = InputActionKeyMappings[i];
			if (inputSettings != null)
			{
				inputSettings.RemoveActionMapping(ref val, true);
			}
		}
		for (int j = 0; j < InputAxisKeyMappings.Count; j++)
		{
			FInputAxisKeyMapping val2 = InputAxisKeyMappings[j];
			if (inputSettings != null)
			{
				inputSettings.RemoveAxisMapping(ref val2, true);
			}
		}
	}

	private void NewActionHandle(string actionName)
	{
		TsHotFixActionHandle_C tsHotFixActionHandle_C = new TsHotFixActionHandle_C((UnrealUObject)(object)WorldContext, null, (EObjectFlags)0);
		tsHotFixActionHandle_C.OnPressActionCallback.Add(InputActionCallback);
		tsHotFixActionHandle_C.AddPressBinding(actionName, PlayerController);
		tsHotFixActionHandle_C.AddReleaseBinding(actionName, PlayerController);
		ActionHandleMap[actionName] = tsHotFixActionHandle_C;
	}

	private void NewAxisHandle(string axisName)
	{
		TsHotFixActionHandle_C tsHotFixActionHandle_C = new TsHotFixActionHandle_C((UnrealUObject)(object)WorldContext, null, (EObjectFlags)0);
		tsHotFixActionHandle_C.OnAxisCallback.Add(InputAxisCallback);
		tsHotFixActionHandle_C.AddAxisBinding(axisName, PlayerController);
		AxisHandleMap[axisName] = tsHotFixActionHandle_C;
	}

	private void RegisterPcAndGamepadInput()
	{
		foreach (KeyValuePair<string, EMouseKey> item in HotPatchInputDefine.Instance.pcInputMap)
		{
			NewActionHandle(item.Key);
		}
		foreach (KeyValuePair<string, EGamepadKey> item2 in HotPatchInputDefine.Instance.gamepadActionInputMap)
		{
			NewActionHandle(item2.Key);
		}
		foreach (KeyValuePair<string, (string, int)> item3 in HotPatchInputDefine.Instance.gamepadAxisInputMap)
		{
			NewAxisHandle(item3.Key);
		}
	}

	private void RegisterMobileInput()
	{
		TsHotFixActionHandle_C tsHotFixActionHandle_C = new TsHotFixActionHandle_C((UnrealUObject)(object)WorldContext, null, (EObjectFlags)0);
		tsHotFixActionHandle_C.OnTouchActionCallback.Add(OnTouchActionCallback);
		tsHotFixActionHandle_C.OnTouchMovedActionCallback.Add(OnTouchMovedActionCallback);
		tsHotFixActionHandle_C.AddTouchPressBinding(PlayerController);
		tsHotFixActionHandle_C.AddTouchReleaseBinding(PlayerController);
		tsHotFixActionHandle_C.AddTouchMoveBinding(PlayerController);
		TouchHandle = tsHotFixActionHandle_C;
	}

	private void RegsiterAnyKeyInput()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected Obj, but got Unknown
		//IL_0051: Expected Obj, but got Unknown
		TsHotFixActionHandle_C tsHotFixActionHandle_C = new TsHotFixActionHandle_C((UnrealUObject)(object)WorldContext, null, (EObjectFlags)0);
		tsHotFixActionHandle_C.OnAnyKeyPressCallback.Add(OnAnyKeyPress);
		tsHotFixActionHandle_C.AddAnyKeyPress(PlayerController, new FInputChord
		{
			Key = new FKey
			{
				KeyName = FName.op_Implicit("AnyKey")
			}
		});
		AnyKeyHandle = tsHotFixActionHandle_C;
	}

	private void InputActionCallback(bool isPress, string actionName, FKey key)
	{
		if (!InputActionMap.TryGetValue(actionName, out HashSet<TInputAction> value))
		{
			return;
		}
		foreach (TInputAction item in value)
		{
			item(isPress, actionName);
		}
	}

	private void InputAxisCallback(float value, string axisName)
	{
		if (!InputAxisMap.TryGetValue(axisName, out HashSet<TInputAxis> value2))
		{
			return;
		}
		foreach (TInputAxis item in value2)
		{
			item(value, axisName);
		}
	}

	private void OnTouchActionCallback(bool isPress, TEnumAsByte<ETouchIndex> touchIndex, FVector position)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		TouchAction?.Invoke(isPress, TEnumAsByte<ETouchIndex>.op_Implicit(touchIndex), position);
	}

	private void OnTouchMovedActionCallback(TEnumAsByte<ETouchIndex> touchIndex, FVector position)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		TouchMovedAction?.Invoke(TEnumAsByte<ETouchIndex>.op_Implicit(touchIndex), position);
	}

	private void InputChangeDelegate(EInputControllerType _, EInputControllerType __)
	{
		CurrentPanelConfig.RefreshTexture();
		PlayerController.bShowMouseCursor = CSharpScript.Launcher.InputDevice.InputDevice.Instance.IsInKeyBoard();
	}

	private void OnAnyKeyPress(FKey key)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (CSharpScript.Launcher.Platform.Platform.Instance.IsMobilePlatform())
		{
			string text = ((object)key.KeyName/*cast due to constrained. prefix*/).ToString();
			if (text != null && (text.Contains("Android") || text.Contains("OpenHarmony")))
			{
				return;
			}
		}
		if (UKismetInputLibrary.Key_IsGamepadKey(ref key))
		{
			HotPatchEventSystem.Instance.SwitchToNavigationInputType();
		}
		CSharpScript.Launcher.InputDevice.InputDevice.Instance.SwitchInputControllerTypeByKey(key);
		WaitingAnyKeyPressCallBack?.Invoke();
	}

	public UniTask WaitAnyKeyPress()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		UniTaskCompletionSource tcs = new UniTaskCompletionSource();
		WaitingAnyKeyPressCallBack = () =>
		{
			WaitingAnyKeyPressCallBack = null;
			tcs.TrySetResult();
		};
		return tcs.Task;
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__30))]
	public UniTask Init(UObject worldContext)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.worldContext = worldContext;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RegisterInputAction(string actionName, TInputAction inputActionFunc)
	{
		if (!InputActionMap.TryGetValue(actionName, out HashSet<TInputAction> value))
		{
			value = new HashSet<TInputAction>();
			InputActionMap[actionName] = value;
		}
		value.Add(inputActionFunc);
	}

	public void UnRegisterInputAction(string actionName, TInputAction inputActionFunc)
	{
		if (InputActionMap.TryGetValue(actionName, out HashSet<TInputAction> value) && value.Remove(inputActionFunc) && value.Count == 0)
		{
			InputActionMap.Remove(actionName);
		}
	}

	public void RegisterInputAxis(string axisName, TInputAxis inputAxisFunc)
	{
		if (!InputAxisMap.TryGetValue(axisName, out HashSet<TInputAxis> value))
		{
			value = new HashSet<TInputAxis>();
			InputAxisMap[axisName] = value;
		}
		value.Add(inputAxisFunc);
	}

	public void UnRegisterInputAxis(string axisName, TInputAxis inputAxisFunc)
	{
		if (InputAxisMap.TryGetValue(axisName, out HashSet<TInputAxis> value) && value.Remove(inputAxisFunc) && value.Count == 0)
		{
			InputAxisMap.Remove(axisName);
		}
	}

	public void RegisterOnTouchAction(TTouchAction touchAction)
	{
		TouchAction = touchAction;
	}

	public void UnRegisterOnTouchAction()
	{
		TouchAction = null;
	}

	public void RegisterOnTouchMovedAction(TTouchMovedAction touchMovedAction)
	{
		TouchMovedAction = touchMovedAction;
	}

	public void UnRegisterOnTouchMovedAction()
	{
		TouchMovedAction = null;
	}

	public void Destroy()
	{
		CSharpScript.Launcher.InputDevice.InputDevice.Instance.UnRegisterInputChangeDelegate(InputChangeDelegate);
		UnRegisterAllInputSetting();
		ClearTypeCache();
		ClearTexture();
		foreach (TsHotFixActionHandle_C value in ActionHandleMap.Values)
		{
			value.ClearActionBinding(PlayerController);
			((FMulticastScriptDelegate)value.OnPressActionCallback).Clear();
		}
		ActionHandleMap.Clear();
		foreach (TsHotFixActionHandle_C value2 in AxisHandleMap.Values)
		{
			value2.ClearAxisBinding(PlayerController);
			((FMulticastScriptDelegate)value2.OnAxisCallback).Clear();
		}
		AxisHandleMap.Clear();
		if (TouchHandle != null)
		{
			((FMulticastScriptDelegate)TouchHandle.OnTouchActionCallback).Clear();
			((FMulticastScriptDelegate)TouchHandle.OnTouchMovedActionCallback).Clear();
			TouchHandle = null;
		}
		if (AnyKeyHandle != null)
		{
			AnyKeyHandle.ClearKeyBinding(PlayerController);
			AnyKeyHandle = null;
		}
		WorldContext = null;
		PlayerController = null;
	}

	[AsyncStateMachine(typeof(_003CInitHotPatchPanelConfigType_003Ed__43))]
	private UniTask InitHotPatchPanelConfigType()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitHotPatchPanelConfigType_003Ed__43 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitHotPatchPanelConfigType_003Ed__43>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ClearTypeCache()
	{
		TypeCache.Clear();
	}

	public void InsertPanelConfig(TsHotPatchPanelConfig panelConfig)
	{
		CurrentPanelConfig?.HideTexture();
		CurrentPanelConfig?.UnRegisterActionAndAxis();
		PanelConfigList.Add(panelConfig);
		CurrentPanelConfig = panelConfig;
		panelConfig.RefreshTexture();
		panelConfig.RegisterActionAndAxis();
	}

	public void RemovePanelConfig(TsHotPatchPanelConfig panelConfig)
	{
		panelConfig.HideTexture();
		panelConfig.UnRegisterActionAndAxis();
		int num = PanelConfigList.IndexOf(panelConfig);
		int count = PanelConfigList.Count;
		PanelConfigList.RemoveAt(num);
		if (num == count - 1 && PanelConfigList.Count > 0)
		{
			int count2 = PanelConfigList.Count;
			CurrentPanelConfig = PanelConfigList[count2 - 1];
			CurrentPanelConfig?.RefreshTexture();
			CurrentPanelConfig?.RegisterActionAndAxis();
		}
	}

	[AsyncStateMachine(typeof(_003CLoadGamepadTexture_003Ed__49))]
	private UniTask LoadGamepadTexture()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadGamepadTexture_003Ed__49 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadGamepadTexture_003Ed__49>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private UniTask<UTexture> LoadXboxTextureAsync(EGamepadKey key, string path)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		UniTaskCompletionSource<UTexture> tcs = new UniTaskCompletionSource<UTexture>();
		LauncherResourceLib.Instance.LoadAsync<UTexture>(path, (Action<UTexture?, string>)((UTexture? asset, string _) =>
		{
			tcs.TrySetResult(asset);
			if (asset != null)
			{
				XboxKeyAndTextureMap[key] = asset;
			}
		}), 0, "Launch.Ui");
		return tcs.Task;
	}

	private UniTask<UTexture> LoadPsTextureAsync(EGamepadKey key, string path)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		UniTaskCompletionSource<UTexture> tcs = new UniTaskCompletionSource<UTexture>();
		LauncherResourceLib.Instance.LoadAsync<UTexture>(path, (Action<UTexture?, string>)((UTexture? asset, string _) =>
		{
			tcs.TrySetResult(asset);
			if (asset != null)
			{
				PsKeyAndTextureMap[key] = asset;
			}
		}), 0, "Launch.Ui");
		return tcs.Task;
	}

	private void ClearTexture()
	{
		XboxKeyAndTextureMap.Clear();
		PsKeyAndTextureMap.Clear();
	}

	public UTexture? GetTextureByActionName(string actionName)
	{
		if (!HotPatchInputDefine.Instance.gamepadActionInputMap.TryGetValue(actionName, out var value))
		{
			return null;
		}
		if (CSharpScript.Launcher.InputDevice.InputDevice.Instance.IsPsGamepad())
		{
			if (PsKeyAndTextureMap.TryGetValue(value, out UTexture value2))
			{
				return value2;
			}
			return null;
		}
		if (XboxKeyAndTextureMap.TryGetValue(value, out UTexture value3))
		{
			return value3;
		}
		return null;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		HotPatchInputManager? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static HotPatchInputManager()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}
}
