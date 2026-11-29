using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.HotPatchKuroSdk;
using CSharpScript.Launcher.InputDevice;
using CSharpScript.Launcher.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Launcher.PlayerInput;

public class HotPatchEventSystem : Singleton
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitRuntimeEventSystemActor_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UObject worldContext;

		public HotPatchEventSystem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Expected Obj, but got Unknown
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HotPatchEventSystem hotPatchEventSystem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					UObject worldContext = this.worldContext;
					HotPatchEventSystem hotPatchEventSystem2 = _003C_003E4__this;
					hotPatchEventSystem.WorldContext = worldContext;
					FTransform spawnTransform = new FTransform();
					UniTaskCompletionSource tcs = new UniTaskCompletionSource();
					LauncherResourceLib.Instance.LoadAsync<UBlueprintGeneratedClass>("/Game/Aki/UI/Module/HotFix/HotFixLGUIEventSystemActor.HotFixLGUIEventSystemActor_C", (Action<UBlueprintGeneratedClass?, string>)((UBlueprintGeneratedClass? prefabAsset, string _) =>
					{
						//IL_0009: Unknown result type (might be due to invalid IL or missing references)
						//IL_002a: Unknown result type (might be due to invalid IL or missing references)
						//IL_002f: Unknown result type (might be due to invalid IL or missing references)
						//IL_003e: Unknown result type (might be due to invalid IL or missing references)
						//IL_0044: Unknown result type (might be due to invalid IL or missing references)
						//IL_004c: Unknown result type (might be due to invalid IL or missing references)
						//IL_0051: Unknown result type (might be due to invalid IL or missing references)
						//IL_0060: Unknown result type (might be due to invalid IL or missing references)
						//IL_0066: Unknown result type (might be due to invalid IL or missing references)
						AActor val2 = UGameplayStatics.BeginSpawningActorFromClass(worldContext, TSubclassOf<AActor>.op_Implicit((UClass)(object)prefabAsset), ref spawnTransform, false, (AActor)null);
						UGameplayStatics.FinishSpawningActor(val2, ref spawnTransform);
						val2.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUI_StandaloneInputModule.StaticClass()), false, ref spawnTransform, false, default(FName));
						val2.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUI_TouchInputModule.StaticClass()), false, ref spawnTransform, false, default(FName));
						hotPatchEventSystem2.EventSystem = (ALGUIEventSystemActor?)(object)((val2 is ALGUIEventSystemActor) ? val2 : null);
						tcs.TrySetResult();
					}), 0, "Launch.Ui");
					UniTask task = tcs.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRuntimeEventSystemActor_003Ed__19>(ref val, ref this);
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
				hotPatchEventSystem.InitStandaloneInputModule();
				UActorComponent componentByClass = ((AActor)hotPatchEventSystem.EventSystem).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUI_TouchInputModule.StaticClass()));
				hotPatchEventSystem.TouchInputModule = (ULGUI_TouchInputModule?)(object)((componentByClass is ULGUI_TouchInputModule) ? componentByClass : null);
				hotPatchEventSystem.InputType = hotPatchEventSystem.EventSystem.EventSystem.defaultInputType;
				hotPatchEventSystem.InitCurrentInputModule();
				hotPatchEventSystem.RegisterInput();
				CSharpScript.Launcher.InputDevice.InputDevice.Instance.RegisterInputChangeDelegate(hotPatchEventSystem.InputChangeDelegate);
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

	private const int GAMEPAD_ID = 999;

	private ALGUIEventSystemActor? EventSystem;

	private UObject? WorldContext;

	private ULGUI_PointerInputModule? CurrentInputModule;

	private ULGUI_StandaloneInputModule? StandaloneInputModule;

	private ULGUI_TouchInputModule? TouchInputModule;

	private FLGUIDelegateHandleWrapper? HandleWrapper;

	private ELGUIPointerInputType InputType = (ELGUIPointerInputType)2;

	private static HotPatchEventSystem? _instance;

	public static HotPatchEventSystem Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new HotPatchEventSystem();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	private void InitStandaloneInputModule()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = ((AActor)EventSystem).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUI_StandaloneInputModule.StaticClass()));
		StandaloneInputModule = (ULGUI_StandaloneInputModule?)(object)((componentByClass is ULGUI_StandaloneInputModule) ? componentByClass : null);
		FLGUIPointerInputChange_DynamicDelegate val = DelegateUtils.ToManualReleaseDelegate<FLGUIPointerInputChange_DynamicDelegate>((Delegate)new Action<ELGUIPointerInputType>(ChangeController));
		HandleWrapper = ((ULGUI_PointerInputModule)StandaloneInputModule).RegisterInputChangeEvent(ref val);
	}

	private void DestroyStandaloneInputModule()
	{
		((ULGUI_PointerInputModule)StandaloneInputModule).UnregisterInputChangeEvent(HandleWrapper);
		DelegateUtils.ReleaseManualReleaseDelegate(new Action<ELGUIPointerInputType>(ChangeController));
		HandleWrapper = null;
	}

	private void InitCurrentInputModule()
	{
		if (CSharpScript.Launcher.InputDevice.InputDevice.Instance.IsInTouch())
		{
			CurrentInputModule = (ULGUI_PointerInputModule?)(object)TouchInputModule;
		}
		else
		{
			CurrentInputModule = (ULGUI_PointerInputModule?)(object)StandaloneInputModule;
			SetWindowCursorStyle();
		}
		((UActorComponent)CurrentInputModule).Activate(false);
	}

	private void SetWindowCursorStyle()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		FVector2D val = new FVector2D(0f, 0f);
		UObject? worldContext = WorldContext;
		FName val2;
		FName val3;
		FName val4;
		if (UKuroStaticLibrary.IsEditor(worldContext))
		{
			val2 = new FName("Aki/UI/Module/Cursor/SourceResource/CursorNor");
			val3 = new FName("Aki/UI/Module/Cursor/SourceResource/CursorHi");
			val4 = new FName("Aki/UI/Module/Cursor/SourceResource/CursorPre");
		}
		else
		{
			val2 = new FName("Aki/Cursor/CursorNor");
			val3 = new FName("Aki/Cursor/CursorHi");
			val4 = new FName("Aki/Cursor/CursorPre");
		}
		UWidgetBlueprintLibrary.SetHardwareCursor(worldContext, (EMouseCursor)1, val2, val);
		UWidgetBlueprintLibrary.SetHardwareCursor(worldContext, (EMouseCursor)16, val3, val);
		UWidgetBlueprintLibrary.SetHardwareCursor(worldContext, (EMouseCursor)15, val4, val);
	}

	private void RegisterInput()
	{
		HotPatchInputManager.Instance.RegisterInputAction("UI左键点击", OnPressActionCallback);
		HotPatchInputManager.Instance.RegisterOnTouchAction(OnTouchActionCallback);
		HotPatchInputManager.Instance.RegisterOnTouchMovedAction(OnTouchMovedActionCallback);
	}

	private void UnRegisterInput()
	{
		HotPatchInputManager.Instance.UnRegisterInputAction("UI左键点击", OnPressActionCallback);
		HotPatchInputManager.Instance.UnRegisterOnTouchAction();
		HotPatchInputManager.Instance.UnRegisterOnTouchMovedAction();
	}

	private void OnPressActionCallback(bool bPress, string type)
	{
		StandaloneInputModule.InputTrigger(bPress, (EMouseButtonType)0);
	}

	private void OnTouchActionCallback(bool inTouchPress, int inTouchId, FVector inTouchPointPosition)
	{
		TouchInputModule.InputTouchTrigger(inTouchPress, inTouchId, ref inTouchPointPosition);
	}

	private void OnTouchMovedActionCallback(int inTouchId, FVector inTouchPointPosition)
	{
		TouchInputModule.InputTouchMoved(inTouchId, ref inTouchPointPosition);
	}

	private void InputChangeDelegate(EInputControllerType _, EInputControllerType __)
	{
		if (CSharpScript.Launcher.InputDevice.InputDevice.Instance.IsInTouch())
		{
			CurrentInputModule = (ULGUI_PointerInputModule?)(object)TouchInputModule;
		}
		else
		{
			CurrentInputModule = (ULGUI_PointerInputModule?)(object)StandaloneInputModule;
		}
		((UActorComponent)CurrentInputModule).Activate(false);
	}

	private void ChangeController(ELGUIPointerInputType type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		if ((int)type == 0)
		{
			InputType = (ELGUIPointerInputType)0;
			CSharpScript.Launcher.InputDevice.InputDevice.Instance.SwitchInputControllerTypeByMouseMove();
		}
	}

	[AsyncStateMachine(typeof(_003CInitRuntimeEventSystemActor_003Ed__19))]
	public UniTask InitRuntimeEventSystemActor(UObject worldContext)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRuntimeEventSystemActor_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.worldContext = worldContext;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRuntimeEventSystemActor_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool SimulationPointerDownUp(UUIItem uiItem, bool isPress)
	{
		if (LauncherSdk.Get().GetSdkFocusState())
		{
			return false;
		}
		if ((object)CurrentInputModule == StandaloneInputModule)
		{
			ULGUI_StandaloneInputModule? standaloneInputModule = StandaloneInputModule;
			bool flag = isPress;
			Nullable val = null;
			return standaloneInputModule.SimulationPointerDownUp(999, uiItem, flag, ref val);
		}
		return false;
	}

	public void SwitchToNavigationInputType()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentInputModule != null && (int)InputType != 1)
		{
			InputType = (ELGUIPointerInputType)1;
			CurrentInputModule.SwitchToNavigationInputType();
		}
	}

	public void Destroy()
	{
		CSharpScript.Launcher.InputDevice.InputDevice.Instance.UnRegisterInputChangeDelegate(InputChangeDelegate);
		DestroyStandaloneInputModule();
		UnRegisterInput();
		if (EventSystem != null)
		{
			EventSystem.PreDestroy();
			ULGUIBPLibrary.DestroyActorWithHierarchy((AActor)(object)EventSystem, true);
			UKismetSystemLibrary.CollectGarbage();
			EventSystem = null;
		}
		CurrentInputModule = null;
		TouchInputModule = null;
		WorldContext = null;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		HotPatchEventSystem? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static HotPatchEventSystem()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}

	public HotPatchEventSystem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}
}
